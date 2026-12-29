using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using PatchGuard;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// A hung bridge in the world. The player who hangs it places it through the game (<see cref="BridgeHanging"/>) and
    /// writes its shape into its ZDO in the same moment (<see cref="OnPlaced"/>); every other peer, and every later load,
    /// builds the same from that text (<see cref="BridgeSpec"/>, <see cref="BridgeShape"/>), whether the posts are loaded
    /// there or not. It hangs from its two posts: a post that is broken or taken down takes it along
    /// (<see cref="BridgePost"/>), and as a net under that its owner looks now and then whether both still stand, giving a
    /// world that is still loading plenty of time. Taken down or broken, it gives back all it cost, on the bank.
    /// </summary>
    public sealed class RopeBridge : MonoBehaviour, IPlaced
    {
        private const float LookEvery = 5f, Patience = 40f, SameSpot = 0.2f, MeshesLast = 8f;
        private static readonly List<RopeBridge> loaded = new List<RopeBridge>();

        private ZNetView view;
        private float alone;

        /// <summary>The shape of the bridge being placed on this game right now; null at any other time.</summary>
        public static BridgeSpec Hanging { get; set; }

        /// <summary>No screen: a dedicated server, which needs what is walked on and no look.</summary>
        public static bool Headless => SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null;

        /// <summary>Its shape, once built.</summary>
        public BridgeSpec Spec { get; private set; }

        /// <summary>Where its two posts stand.</summary>
        public Vector3 EndA => transform.TransformPoint(Spec.A);
        public Vector3 EndB => transform.TransformPoint(Spec.B);

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            if (view != null && view.IsValid())
                loaded.Add(this);
        }

        private void Start()
        {
            if (view == null || !view.IsValid())
                return;
            Look();
            InvokeRepeating(nameof(Look), LookEvery * UnityEngine.Random.Range(0.5f, 1f), LookEvery);
        }

        /// <summary>Just placed on this game: its shape saved, and built before anything else looks at it.</summary>
        public void OnPlaced()
        {
            BridgeSpec spec = Hanging;
            if (spec == null || view == null || !view.IsValid())
                return;
            view.GetZDO().Set(BridgeSpec.Key, spec.ToString());
            view.GetZDO().Set(BridgeSpec.YawKey, transform.eulerAngles.y);
            Guard.Run("Rope bridge", Build, spec);
        }

        private void Look()
        {
            if (!view.IsValid())
                return;
            // A saved world rounds a piece's turn to half a degree: over 15 m the ends would miss their posts.
            if (Spec == null && view.GetZDO().GetFloat(BridgeSpec.YawKey, out float yaw))
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            string saved = view.GetZDO().GetString(BridgeSpec.Key);
            if (Spec == null && BridgeSpec.TryParse(saved, out BridgeSpec spec))
                Guard.Run("Rope bridge", Build, spec);
            if (!view.IsOwner())
                return;
            if (Spec != null)
                Hold();
            else if (saved.Length == 0)
                Clear();
        }

        // Made without a shape (copied by some tool): nothing to see or touch, so its owner clears it away after a while.
        private void Clear()
        {
            alone += LookEvery;
            if (alone >= Patience)
                ZNetScene.instance.Destroy(gameObject);
        }

        // On its owner: down it comes when a post has been gone for a long while, or when two players hung one here at once.
        private void Hold()
        {
            alone = Lost(EndA) || Lost(EndB) || Doubled() ? alone + LookEvery : 0f;
            if (alone >= Patience)
                Drop();
        }

        // No post there although everything around the spot is loaded.
        private static bool Lost(Vector3 end) => BridgePost.At(end) == null && ZNetScene.instance.IsAreaReady(end);

        private bool Doubled()
        {
            foreach (RopeBridge other in loaded)
            {
                if (other != this && other.Spec != null && other.view.IsValid() && other.Joins(EndA, EndB)
                    && other.view.GetZDO().m_uid.CompareTo(view.GetZDO().m_uid) < 0)
                    return true;
            }
            return false;
        }

        private bool Joins(Vector3 a, Vector3 b) => (Same(EndA, a) && Same(EndB, b)) || (Same(EndA, b) && Same(EndB, a));

        /// <summary>Whether two places are one post's.</summary>
        public static bool Same(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < SameSpot * SameSpot;

        /// <summary>Takes the bridge down (its owner does), its cost given back.</summary>
        public void Drop() => GetComponent<WearNTear>().Remove();

        /// <summary>Takes down every bridge tied to a post here.</summary>
        public static void DropFrom(Vector3 post)
        {
            for (int i = loaded.Count - 1; i >= 0; i--)
            {
                RopeBridge bridge = loaded[i];
                if (bridge.Spec != null && bridge.view.IsValid() && (Same(bridge.EndA, post) || Same(bridge.EndB, post)))
                    bridge.Drop();
            }
        }

        /// <summary>Whether a bridge already leaves a post here on the side the way points to: a post holds one on each side.</summary>
        public static bool Leaves(Vector3 post, Vector3 way)
        {
            foreach (RopeBridge bridge in loaded)
            {
                if (bridge.Spec == null)
                    continue;
                Vector3 a = bridge.EndA, b = bridge.EndB, other = Same(a, post) ? b : Same(b, post) ? a : post;
                if ((other.x - post.x) * way.x + (other.z - post.z) * way.z > 0.1f)
                    return true;
            }
            return false;
        }

        /// <summary>Whether the local player may change it: the wards round both its ends count, not only one round its middle.</summary>
        public bool Allowed() => Spec == null || (PrivateArea.CheckAccess(EndA) && PrivateArea.CheckAccess(EndB));

        /// <summary>Where its material comes back: on the bank behind the post nearest to a player, not in the river under it.</summary>
        public Vector3 Bank()
        {
            if (Spec == null)
                return transform.position;
            Player player = Player.GetClosestPlayer(transform.position, 80f);
            Vector3 near = player != null ? player.transform.position : EndA;
            bool a = (EndA - near).sqrMagnitude <= (EndB - near).sqrMagnitude;
            return (a ? EndA : EndB) + transform.forward * (a ? -1f : 1f);
        }

        private void Build(BridgeSpec spec)
        {
            Spec = spec;
            PieceModel.Wear(gameObject, BridgeShape.Of(spec, !Headless), BridgePrefab.Materials, Array.Empty<string>());
            GetComponent<Piece>().m_resources = BridgeCost.Of(spec.Length);
            if (Headless)
                return;
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_fragmentRoots = new[] { BridgeFall.Prepare(transform, spec) };
            wear.UpdateVisual(false);
            gameObject.AddComponent<BridgeSway>();
        }

        // The meshes are this bridge's own; the planks it fell into wear one for a few seconds more.
        private void OnDestroy()
        {
            loaded.Remove(this);
            if (Spec == null)
                return;
            foreach (MeshFilter part in GetComponentsInChildren<MeshFilter>(true))
                Destroy(part.sharedMesh, MeshesLast);
        }
    }
}
