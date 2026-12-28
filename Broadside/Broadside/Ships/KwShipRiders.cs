using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship's riders: the hammer pieces built on it after it was launched (<see cref="KwShipRider"/>, each its
    /// own networked piece; the ship itself stays what its blueprint makes it). On every peer the ship keeps its riders as
    /// its children, so they follow it exactly, frame by frame, however it moves (interpolated or synced), and their
    /// colliders are part of its body: a player standing on one is carried as on the deck, and the hull's buoyancy never
    /// sees them, since the body's mass, centre of mass and turning (<see cref="KwShipHydro"/>, <see cref="KwShipCargo"/>)
    /// are put back as they were each time one comes or goes. A rider finds its ship by the ship's own id
    /// (<see cref="IdKey"/>, a random number the ship's owner writes once into its ZDO), since the game numbers its ZDOs
    /// afresh each time the world loads. Before the game lets go of the ship (unloaded, removed, broken, sunk) its riders
    /// are let go first (<see cref="KwShipRiderScene"/>), so they are never destroyed with it as its children.
    /// One loop here steps them all (none has an Update of its own): each frame every rider's ZDO revision is compared, so a
    /// cannon hauled about the deck is followed at once, and each has its upkeep once a second, a few of them a frame in turn
    /// (<see cref="Round"/>). With no rider aboard and its id written it does nothing at all.
    /// </summary>
    public sealed class KwShipRiders : MonoBehaviour
    {
        public const string IdKey = "kw_ship_uid";
        public static readonly int IdHash = IdKey.GetStableHashCode();
        private const float Again = 2f, Keep = 1f;

        private static readonly List<KwShipRiders> loaded = new List<KwShipRiders>();
        private static readonly HashSet<long> gone = new HashSet<long>();
        private static readonly List<Collider> under = new List<Collider>(), off = new List<Collider>();
        private readonly List<KwShipRider> riders = new List<KwShipRider>();
        private ZNetView? view;
        private Rigidbody? body;
        private float looked = -99f, due;
        private int next;
        private bool parting;

        /// <summary>Every launched ship this peer has in its scene now.</summary>
        public static IReadOnlyList<KwShipRiders> Loaded => loaded;

        /// <summary>The pieces riding this ship now, on this peer.</summary>
        public IReadOnlyList<KwShipRider> Riders => riders;

        /// <summary>The ship's ZDO; null once the game has let go of it (unloaded or destroyed, the object not yet gone).</summary>
        public ZDO? Zdo => view != null ? view.GetZDO() : null;

        /// <summary>The ship's own id (0 until its owner has written one).</summary>
        public long Id => Zdo?.GetLong(IdHash, 0L) ?? 0L;

        /// <summary>Whether a ship of this id was destroyed this session (its ZDO gone, not just unloaded).</summary>
        public static bool Gone(long id) => id != 0L && gone.Contains(id);

        /// <summary>The ship as the physics has it now (the pose a ray hits): its body's, else its transform's.</summary>
        public (Vector3 At, Quaternion Turn) Pose => body != null ? (body.position, body.rotation) : (transform.position, transform.rotation);

        /// <summary>
        /// A point and a normal a ray hit on the ship's colliders, where they are drawn: the body is interpolated (the
        /// game's ships' setting), so between physics steps the ship, its riders and the player aboard are drawn up to a
        /// step behind the colliders; a ghost standing where it is drawn on the deck is placed there.
        /// </summary>
        public (Vector3 At, Vector3 Way) Shown(Vector3 at, Vector3 way)
        {
            (Vector3 bodyAt, Quaternion bodyTurn) = Pose;
            Vector3 point = KwShipRiderPose.Carry(bodyAt, bodyTurn, transform.position, transform.rotation, at);
            return (point, KwShipRiderPose.CarryWay(bodyTurn, transform.rotation, way));
        }

        private void Awake()
        {
            (view, body) = (GetComponent<ZNetView>(), GetComponent<Rigidbody>());
            if (Zdo == null)
            {
                enabled = false;
                return;
            }
            loaded.Add(this);
            KwShipRiderPark.Look();
            WearNTear? wear = GetComponent<WearNTear>();
            if (wear != null)
                wear.m_onDestroyed += () => KwShipBody.Step("Broadside ship riders wrecked", () => KwShipRiderBreak.Wreck(this));
        }

        private void OnDestroy() => loaded.Remove(this);

        private void Update()
        {
            bool known = Id != 0L || Name();
            long began = KwPerfClock.Begin();
            for (int i = 0; i < riders.Count; i++)
                riders[i].Frame();
            Round(Time.deltaTime);
            KwPerfClock.End(KwPerfClock.Riders, began);
            enabled = riders.Count > 0 || !known;
        }

        // The owner gives the ship its id once; a ship launched before riders came, or whose owner is not yet known, is
        // looked at again every Again seconds until it has one.
        private bool Name()
        {
            if (Time.time - looked < Again)
                return false;
            looked = Time.time;
            ZDO? zdo = Zdo;
            if (zdo != null && zdo.IsOwner() && zdo.GetLong(IdHash, 0L) == 0L)
                zdo.Set(IdHash, NewId());
            return Id != 0L;
        }

        // The riders' upkeep in turn, each once in Keep seconds however many there are (one may leave as it is looked at).
        private void Round(float dt)
        {
            for (due = Mathf.Min(due + riders.Count * dt / Keep, riders.Count); due >= 1f && riders.Count > 0; due -= 1f)
            {
                next = next < riders.Count ? next : 0;
                riders[next++].Look();
            }
        }

        private static long NewId()
        {
            long id = System.BitConverter.ToInt64(System.Guid.NewGuid().ToByteArray(), 0);
            return id != 0L ? id : 1L;
        }

        /// <summary>The loaded ship of this id, or null.</summary>
        public static KwShipRiders? Find(long id)
        {
            if (id == 0L)
                return null;
            foreach (KwShipRiders ship in loaded)
            {
                if (ship != null && ship.Zdo != null && ship.Id == id)
                    return ship;
            }
            return null;
        }

        /// <summary>
        /// Pieces made this ship's children, each at its pose in the ship's frame, the body's mass as it was: all that came
        /// together at once, their solid colliders switched off while they are moved and on again once all stand in place, so
        /// each joins the ship's body once (and not at its old place first).
        /// </summary>
        public void Take(List<KwShipRider> coming)
        {
            KwBodyMass kept = KwBodyMass.Of(body);
            off.Clear();
            try
            {
                foreach (KwShipRider rider in coming)
                    KwShipBody.Step("Broadside ship rider", () => Stand(rider));
            }
            finally
            {
                off.ForEach(solid => solid.enabled = true);
                off.Clear();
                kept.Put(body);
            }
            foreach (KwShipRider rider in coming)
                Settle(rider);
            enabled = true;
        }

        // One that stands aboard told so; one that could not be taken (its throw logged, the others aboard) waits again.
        private void Settle(KwShipRider rider)
        {
            if (riders.Contains(rider))
                KwShipBody.Step("Broadside ship rider", () => rider.Boarded(this));
            else
                KwShipRiderPark.Retry(rider);
        }

        private void Stand(KwShipRider rider)
        {
            Unsolid(rider);
            rider.transform.SetParent(transform, false);
            rider.transform.SetLocalPositionAndRotation(rider.Local, rider.Turn);
            KwShipRiderTriggers.Own(rider.gameObject);
            KwDecoAboard.Boarded(rider.gameObject);
            if (!riders.Contains(rider))
                riders.Add(rider);
        }

        // A piece's solid colliders that are on, switched off for now.
        private static void Unsolid(KwShipRider rider)
        {
            rider.GetComponentsInChildren(false, under);
            foreach (Collider collider in under)
            {
                if (!collider.enabled || collider.isTrigger)
                    continue;
                collider.enabled = false;
                off.Add(collider);
            }
            under.Clear();
        }

        /// <summary>A piece let go where it is in the world, the body's mass as it was (put back once for all when all go, <see cref="LetGo"/>).</summary>
        public void Drop(KwShipRider rider)
        {
            riders.Remove(rider);
            if (rider == null || rider.transform.parent != transform)
                return;
            if (TryGetComponent(out KwShipFar far))
                far.Let(rider.transform);
            KwBodyMass kept = parting ? default : KwBodyMass.Of(body);
            rider.transform.SetParent(null, true);
            kept.Put(body);
            KwDecoAboard.Left(rider.gameObject);
        }

        /// <summary>A rider gone (destroyed, or no longer a rider), off the list.</summary>
        public void Forget(KwShipRider rider) => riders.Remove(rider);

        /// <summary>
        /// Every rider let go where it is, before the game destroys this ship's object: when its ZDO is destroyed too
        /// (<paramref name="destroyed"/>), the ship is remembered as gone, and each rider's owner makes it an ordinary piece.
        /// </summary>
        public void LetGo(bool destroyed)
        {
            long id = destroyed ? Id : 0L;
            if (id != 0L)
                gone.Add(id);
            KwBodyMass kept = KwBodyMass.Of(body);
            parting = true;
            try
            {
                foreach (KwShipRider rider in riders.ToArray())
                {
                    if (rider != null)
                        rider.Leave(destroyed);
                }
            }
            finally
            {
                parting = false;
                kept.Put(body);
                riders.Clear();
            }
        }

        /// <summary>A ship of this id destroyed elsewhere (its ZDO gone, this peer had no object for it).</summary>
        public static void Destroyed(long id)
        {
            if (id != 0L)
                gone.Add(id);
        }
    }
}
