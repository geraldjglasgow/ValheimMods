using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A tow cleat in the world, on every peer. The boat it has in tow and the rope's length are in its own ZDO
    /// (<see cref="BoatKey"/>, <see cref="LengthKey"/>), written by its owner, whom E asks (<see cref="MakeCall"/> with the
    /// boat the asking game found, <see cref="FreeCall"/>). From them each body is pulled on the game that owns it: the boat
    /// by its bow on the boat's owner (<see cref="Tow"/>, in the boat's own physics step), the towing ship back by the
    /// boat's weight on the ship's owner; every screen draws the rope. The cleat's owner casts the boat off when the rope
    /// is stretched too far, or when the boat has been gone from its game for a while. The game numbers its objects afresh
    /// when a world is loaded, so a tow ends with the session; an empty boat then lies where it was, as any does.
    /// </summary>
    public sealed class KwTowCleat : MonoBehaviour, Hoverable, Interactable
    {
        public const string BoatKey = "bs_tow_boat", LengthKey = "bs_tow_length", MakeCall = "BS_Tow_Make", FreeCall = "BS_Tow_Free";
        private static readonly System.Collections.Generic.KeyValuePair<int, int> BoatHash = ZDO.GetHashZDOID(BoatKey);
        private static readonly int LengthHash = LengthKey.GetStableHashCode();
        private const float Gone = 10f, LookEvery = 0.25f, Reach = 3f;

        private readonly Vector3[] points = new Vector3[KwTrawlLines.Points];
        private ZNetView? view;
        private Ship? boat;
        private ZDOID named = ZDOID.None;
        private LineRenderer? rope;
        private float looked, seen, length = KwTowPull.Longest;
        private bool broken;

        public KwAboardShip Aboard { get; private set; } = null!;

        /// <summary>Whether a boat is made fast to it.</summary>
        public bool Towing => view != null && view.IsValid() && !view.GetZDO().GetZDOID(BoatHash).IsNone();

        private void Awake()
        {
            (view, Aboard) = (GetComponent<ZNetView>(), new KwAboardShip(this));
            if (view == null || view.GetZDO() == null)
            {
                enabled = false;
                return;
            }
            view.Register<ZDOID>(MakeCall, (_, which) => Guard.Run("Broadside tow", () => Make(which)));
            view.Register(FreeCall, _ => Guard.Run("Broadside tow", () => CastOff(null)));
        }

        private void OnDestroy() => KwTowBoats.Free(boat, this);

        // A throw is reported once and stops this cleat, rather than once a step.
        private void FixedUpdate()
        {
            if (broken)
                return;
            broken = true;
            Guard.Run("Broadside tow cleat", static c => c.Step(), this);
            broken = false;
        }

        private void LateUpdate()
        {
            if (broken || !KwShipBody.Drawn || boat == null && rope == null)
                return;
            broken = true;
            Guard.Run("Broadside tow rope", static c => c.Draw(), this);
            broken = false;
        }

        private void Step()
        {
            Aboard.Look();
            if (!view!.IsValid())
                return;
            Find(view.GetZDO().GetZDOID(BoatHash));
            if (named.IsNone())
                return;
            if (view.IsOwner() && !Holds() || boat == null || !Aboard.Mine)
                return;
            // the ship's owner: held back by the boat, at the height of its weight so the rope neither trims nor heels it
            (Vector3 way, float pull) = Pull(boat);
            Vector3 at = transform.position;
            at.y = Aboard.Game!.m_body.worldCenterOfMass.y;
            if (pull > 0f)
                Aboard.Game.m_body.AddForceAtPosition(way * (-pull * boat.m_body.mass), at, ForceMode.Force);
        }

        // The boat its ZDO names, looked for a few times a second while this game does not have it.
        private void Find(ZDOID now)
        {
            if (now != named)
            {
                KwTowBoats.Free(boat, this);
                (named, boat, seen, looked) = (now, null, Time.time, 0f);
                length = view!.GetZDO().GetFloat(LengthHash, KwTowPull.Longest);
            }
            if (named.IsNone() || boat != null || Time.time < looked)
                return;
            KwTowBoats.Free(boat, this);
            looked = Time.time + LookEvery;
            GameObject? found = ZNetScene.instance != null ? ZNetScene.instance.FindInstance(named) : null;
            boat = found != null ? found.GetComponent<Ship>() : null;
            if (boat != null)
                KwTowBoats.Take(boat, this);
        }

        // On the cleat's owner: whether the boat is still in tow; else it is cast off.
        private bool Holds()
        {
            if (boat != null)
                seen = Time.time;
            if (Time.time - seen > Gone || Aboard.On == null && Time.time - seen > 1f)
                return CastOff(null);
            return boat == null || Stretch(boat) <= KwTowPull.Break || CastOff("The tow rope has parted");
        }

        private float Stretch(Ship of) => Vector3.Distance(transform.position, KwTowBoats.Bow(of)) - length;

        // The level way from the boat's bow to the cleat, and how fast the rope speeds the boat along it.
        private (Vector3 Way, float Pull) Pull(Ship of)
        {
            Vector3 bow = KwTowBoats.Bow(of), run = transform.position - bow;
            Vector3 way = new Vector3(run.x, 0f, run.z).normalized;
            Rigidbody? tower = Aboard.Game != null ? Aboard.Game.m_body : null;
            Vector3 apart = (tower != null ? tower.GetPointVelocity(transform.position) : Vector3.zero) - of.m_body.GetPointVelocity(bow);
            return (way, KwTowPull.Speedup(run.magnitude - length, Vector3.Dot(apart, way)));
        }

        /// <summary>On the boat's owner, after its physics step: its way kept while nobody is aboard, and the rope's pull at its bow.</summary>
        public void Tow(Ship towed, Vector3 before, float dt)
        {
            Rigidbody body = towed.m_body;
            Vector3 ahead = towed.transform.forward, level = new Vector3(ahead.x, 0f, ahead.z).normalized;
            if (towed.m_players.Count == 0)
            {
                Vector3 way = KwTowPull.Way(before, level, dt), spin = body.angularVelocity;
                body.linearVelocity = new Vector3(way.x, body.linearVelocity.y, way.z);
                body.angularVelocity = new Vector3(spin.x, spin.y * KwTowPull.Swung(dt), spin.z);
            }
            (Vector3 toward, float pull) = Pull(towed);
            if (pull <= 0f)
                return;
            Vector3 at = KwTowBoats.Bow(towed);
            at.y = body.worldCenterOfMass.y;
            body.AddForceAtPosition(toward * (pull * body.mass), at, ForceMode.Force);
        }

        // On the cleat's owner: a boat made fast, unless one is already.
        private void Make(ZDOID which)
        {
            if (view == null || !view.IsOwner() || Towing || ZNetScene.instance == null)
                return;
            GameObject? found = ZNetScene.instance.FindInstance(which);
            if (found == null || !found.TryGetComponent(out Ship ship))
                return;
            length = Mathf.Clamp(Vector3.Distance(transform.position, KwTowBoats.Bow(ship)) + 0.5f, KwTowPull.Shortest, KwTowPull.Longest);
            view.GetZDO().Set(LengthHash, length);
            view.GetZDO().Set(BoatHash, which);
        }

        // On the cleat's owner: nothing in tow any more; those aboard told why. Always false: it no longer holds.
        private bool CastOff(string? words)
        {
            if (view == null || !view.IsValid() || !view.IsOwner())
                return false;
            view.GetZDO().Set(BoatHash, ZDOID.None);
            Player? me = Player.m_localPlayer;
            if (words != null && Aboard.Carries(me))
                me!.Message(MessageHud.MessageType.Center, words);
            return false;
        }

        // The rope from the bitts to the boat's bow, hanging as it slackens; none with nothing in tow.
        private void Draw()
        {
            if (boat == null)
            {
                rope!.positionCount = 0;
                return;
            }
            rope ??= KwCargoModel.Line(transform, "bs_tow_rope", ZNetScene.instance);
            if (rope == null)
                return;
            float slack = Mathf.Max(0f, -Stretch(boat));
            KwTrawlLines.Sagged(rope, points, transform.TransformPoint(new Vector3(0f, KwTowCleats.Height, 0f)), KwTowBoats.Bow(boat), Mathf.Min(1.2f, 0.15f + 0.5f * slack));
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || user != Player.m_localPlayer || view == null || !view.IsValid() || Vector3.Distance(user.transform.position, transform.position) > Reach)
                return false;
            if (Towing)
            {
                view.InvokeRPC(FreeCall);
                return true;
            }
            Ship? near = Aboard.Game != null ? KwTowBoats.Nearest(this, Aboard.Game) : null;
            if (near == null)
            {
                user.Message(MessageHud.MessageType.Center, "No small boat lies near enough to take in tow");
                return false;
            }
            view.InvokeRPC(MakeCall, near.m_nview.GetZDO().m_uid);
            return true;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText() =>
            Localization.instance.Localize($"{KwTowCleats.Label}\n{KwAboardWords.Use}{(Towing ? "Cast off the boat in tow" : "Take a small boat in tow")}");

        public string GetHoverName() => KwTowCleats.Label;

        public float GetHoverOffset() => 0f;
    }
}
