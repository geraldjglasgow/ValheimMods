using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A tree platform in the world, held by its tree alone and by nothing it touches. Where the tree stands and how thick it is are
    /// saved when it is built. While the tree is there nothing happens; when it is felled the platform's owner takes the platform
    /// down within a second. Felled is told from not loaded by the tree's own ZDO: the game removes that on every peer when a
    /// tree falls, and keeps it when a tree is only out of sight. A tree never seen since the world was loaded (felled while
    /// nobody had the platform loaded) is given a minute with everything round it loaded before the platform gives up.
    /// </summary>
    public sealed class TreeDeck : MonoBehaviour, IPlaced
    {
        /// <summary>The trunks it fits, by their radius: set on the prefab.</summary>
        public float m_thinnest = 0.14f, m_thickest = 1.25f;

        private static readonly int FootKey = "ebp_tree".GetStableHashCode(), WideKey = "ebp_tree_wide".GetStableHashCode();

        // The sphere that touches the bark of any trunk from its middle; how far the saved place and the measured one may differ.
        private const float LookEvery = 1f, Patience = 60f, Bark = 2.7f, Same = 0.35f, Off = 0.6f;

        private ZNetView view;
        private TreeBase tree;
        private ZDOID id = ZDOID.None;
        private float alone;

        /// <summary>What the copy of the game's floor gets: its tree instead of the game's support, more reach to build it.</summary>
        public static void Dress(GameObject piece, float thinnest, float thickest)
        {
            TreeDeck deck = piece.AddComponent<TreeDeck>();
            (deck.m_thinnest, deck.m_thickest) = (thinnest, thickest);
            Piece own = piece.GetComponent<Piece>();
            (own.m_clipEverything, own.m_extraPlacementDistance) = (true, 4);
            WearNTear wear = piece.GetComponent<WearNTear>();
            // It asks nobody for support and gives all it has to what is built on it.
            (wear.m_noSupportWear, wear.m_supports, wear.m_noRoofWear) = (false, true, false);
        }

        private bool Here => view != null && view.IsValid();

        private void Awake() => view = GetComponent<ZNetView>();

        private void Start()
        {
            if (!Here)
                return;
            Fit(view.GetZDO().GetFloat(WideKey, TreeDeckShape.CollarRadius));
            Look();
            InvokeRepeating(nameof(Look), LookEvery * Random.Range(0.5f, 1f), LookEvery);
        }

        /// <summary>Built on this game: its tree found and saved.</summary>
        public void OnPlaced()
        {
            if (!Here)
                return;
            float nearest = Off, wide = 0f;
            foreach (TreeBase one in Trunk.Touching(transform.position, Bark))
            {
                if (!Trunk.Round(one, transform.position, out Vector3 middle, out float radius) || (middle - transform.position).magnitude > nearest)
                    continue;
                (tree, nearest, wide) = (one, (middle - transform.position).magnitude, radius);
            }
            if (tree == null)
                return;
            id = tree.m_nview.GetZDO().m_uid;
            view.GetZDO().Set(FootKey, tree.transform.position);
            view.GetZDO().Set(WideKey, wide);
        }

        /// <summary>Draws the rope as wide as the trunk.</summary>
        public void Fit(float radius)
        {
            Transform rope = transform.Find(TreeDeckShape.Collar);
            float wide = Mathf.Clamp(radius + 0.04f, 0.2f, 2.6f) / TreeDeckShape.CollarRadius;
            if (rope != null)
                rope.localScale = new Vector3(wide, 1f, wide);
        }

        private void Look()
        {
            if (!Here || tree != null)
                return;
            // Its tree was here: gone for good, or only not drawn at the moment.
            if (id != ZDOID.None && ZDOMan.instance.GetZDO(id) == null)
            {
                Fall();
                return;
            }
            tree = Find();
            if (tree != null)
            {
                (id, alone) = (tree.m_nview.GetZDO().m_uid, 0f);
                return;
            }
            alone = id == ZDOID.None && view.IsOwner() && ZNetScene.instance.IsAreaReady(transform.position) ? alone + LookEvery : 0f;
            if (alone >= Patience)
                Fall();
        }

        // The tree whose foot is where the saved one's was.
        private TreeBase Find()
        {
            if (!view.GetZDO().GetVec3(FootKey, out Vector3 foot))
                return null;
            foreach (TreeBase one in Trunk.Touching(transform.position, Bark))
            {
                if ((one.transform.position - foot).sqrMagnitude < Same * Same)
                    return one;
            }
            return null;
        }

        private void Fall()
        {
            if (view.IsOwner())
                GetComponent<WearNTear>().Remove();
        }
    }
}
