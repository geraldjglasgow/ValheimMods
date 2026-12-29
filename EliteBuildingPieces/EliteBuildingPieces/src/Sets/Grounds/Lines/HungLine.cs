using System.Collections.Generic;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// What hangs between two posts (<see cref="FerryRaft"/>, <see cref="ZipLine"/>), by the rope bridge's rules. The player who
    /// hangs it places it through the game and writes its two ends into its ZDO in the same moment; every other peer and every
    /// later load makes it from that, whether the posts are loaded there or not. A post that goes takes it along, and as a net
    /// under that its owner looks now and then whether both still stand, giving a world that is still loading plenty of time.
    /// Its own place in the world (its ZDO's) stays the middle between the posts.
    /// </summary>
    public abstract class HungLine : MonoBehaviour, IPlaced
    {
        private const string KeyA = "ebp_line_a", KeyB = "ebp_line_b";
        private const float LookEvery = 5f, Patience = 40f, Astray = 1f;
        private static readonly List<HungLine> loaded = new List<HungLine>();

        private float alone;

        /// <summary>The line being placed on this game right now; null at any other time.</summary>
        public static LinePlan Hanging { get; set; }

        protected ZNetView View { get; private set; }

        /// <summary>The feet of its two posts, once it is made.</summary>
        public Vector3 A { get; private set; }
        public Vector3 B { get; private set; }
        public bool Made { get; private set; }

        protected bool Here => View != null && View.IsValid();

        /// <summary>Makes it: its ends are known, its ZDO is there.</summary>
        protected abstract void Make(ZDO zdo);

        /// <summary>Whether it is used from the post at a place: a zip line only from its upper one.</summary>
        protected virtual bool Leaves(Vector3 post) => true;

        /// <summary>What its post says under its name, and what the use key does there.</summary>
        public abstract string PostText(Vector3 post);
        public abstract bool UseFrom(Vector3 post, Player player);

        protected virtual void Awake()
        {
            View = GetComponent<ZNetView>();
            if (Here)
                loaded.Add(this);
        }

        protected void Start()
        {
            if (!Here)
                return;
            Look();
            InvokeRepeating(nameof(Look), LookEvery * Random.Range(0.5f, 1f), LookEvery);
        }

        protected virtual void OnDestroy() => loaded.Remove(this);

        /// <summary>Just placed on this game: its ends saved, and made before anything else looks at it.</summary>
        public void OnPlaced()
        {
            if (Hanging == null || !Here)
                return;
            ZDO zdo = View.GetZDO();
            zdo.Set(KeyA, Hanging.From);
            zdo.Set(KeyB, Hanging.To);
            Hanging.Save(zdo);
            TryMake();
        }

        private void TryMake()
        {
            ZDO zdo = View.GetZDO();
            // One whose ends lie elsewhere was copied by some tool: it is none.
            if (Made || !zdo.GetVec3(KeyA, out Vector3 a) || !zdo.GetVec3(KeyB, out Vector3 b) || ((a + b) * 0.5f - zdo.GetPosition()).magnitude > Astray)
                return;
            (A, B, Made) = (a, b, true);
            PatchGuard.Guard.Run("Hung line", Make, zdo);
        }

        protected void Look()
        {
            if (!Here)
                return;
            TryMake();
            if (!View.IsOwner())
                return;
            // Down it comes when a post has been gone for a long while, or when two players hung one here at once.
            alone = !Made || Lost(A) || Lost(B) || Doubled() ? alone + LookEvery : 0f;
            if (alone < Patience)
                return;
            if (Made)
                Drop();
            else
                ZNetScene.instance.Destroy(gameObject);
        }

        // No post there although everything around the spot is loaded.
        private static bool Lost(Vector3 end) => !LinePost.At(end) && ZNetScene.instance.IsAreaReady(end);

        private bool Doubled()
        {
            foreach (HungLine other in loaded)
            {
                if (other != this && other.Made && other.Here && other.GetType() == GetType() && other.Joins(A, B)
                    && other.View.GetZDO().m_uid.CompareTo(View.GetZDO().m_uid) < 0)
                    return true;
            }
            return false;
        }

        private bool Joins(Vector3 a, Vector3 b) => (Same(A, a) && Same(B, b)) || (Same(A, b) && Same(B, a));

        protected static bool Same(Vector3 a, Vector3 b) => RopeBridge.Same(a, b);

        /// <summary>Takes it down (its owner does), its cost given back.</summary>
        public void Drop() => GetComponent<WearNTear>().Remove();

        /// <summary>Takes down everything tied to a post here.</summary>
        public static void DropFrom(Vector3 post)
        {
            for (int i = loaded.Count - 1; i >= 0; i--)
            {
                HungLine line = loaded[i];
                if (line.Made && line.Here && (Same(line.A, post) || Same(line.B, post)))
                    line.Drop();
            }
        }

        /// <summary>The line used from the post at a place; null for none.</summary>
        public static HungLine From(Vector3 post)
        {
            foreach (HungLine line in loaded)
            {
                if (line.Made && line.Here && (Same(line.A, post) || Same(line.B, post)) && line.Leaves(post))
                    return line;
            }
            return null;
        }

        /// <summary>Whether a line is tied to the post at a place, whichever end of it.</summary>
        public static bool Reaches(Vector3 post) => loaded.Exists(line => line.Made && line.Here && (Same(line.A, post) || Same(line.B, post)));

        /// <summary>Whether the local player may change it: the wards round both its ends count.</summary>
        public bool Allowed() => !Made || (PrivateArea.CheckAccess(A) && PrivateArea.CheckAccess(B));

        /// <summary>Where its material comes back: at the post nearest to a player, not in the river or the gorge under it.</summary>
        public Vector3 Bank()
        {
            if (!Made)
                return transform.position;
            Player player = Player.GetClosestPlayer(transform.position, 120f);
            Vector3 near = player != null ? player.transform.position : A;
            bool a = (A - near).sqrMagnitude <= (B - near).sqrMagnitude;
            Vector3 back = a ? A - B : B - A;
            return (a ? A : B) + new Vector3(back.x, 0f, back.z).normalized * 0.8f + Vector3.up * 0.3f;
        }
    }
}
