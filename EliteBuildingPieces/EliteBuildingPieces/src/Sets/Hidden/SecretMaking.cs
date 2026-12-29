using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// Makes a shaped piece into a hidden door: in the shape its colliders, on the prefab the leaf that carries the
    /// whole look (new and worn, so it weathers with what it hides among) and moves by <see cref="SecretLeaf"/>.
    /// </summary>
    public static class SecretMaking
    {
        private const string LeafName = "ebp_leaf", Collider = "collider";
        private const float Edge = 0.02f;

        /// <summary>
        /// The leaf's collider, and four thin ones round the opening that never move: they hold the piece up and what
        /// stands on it while the door is open. The leaf's comes first; <see cref="Hang"/> takes it from there.
        /// </summary>
        public static void Colliders(Shape s, Frame middle, float deep)
        {
            const float half = 1f - Edge * 0.5f;
            s.Collider(middle, new Vector3(2f, 2f, deep));
            foreach (float side in new[] { -1f, 1f })
            {
                s.Collider(middle.Move(side * half, 0f, 0f), new Vector3(Edge, 2f, deep));
                s.Collider(middle.Move(0f, side * half, 0f), new Vector3(2f - Edge * 2f, Edge, deep));
            }
        }

        /// <summary>
        /// Everything one sees goes on the leaf. It is not a moving part of the shape (<see cref="Shape.Node"/>): the kit
        /// would draw that without its worn look and give it a body for good.
        /// </summary>
        public static SecretLeaf Hang(GameObject piece)
        {
            Transform root = piece.transform;
            Transform leaf = new GameObject(LeafName) { layer = piece.layer }.transform;
            Transform solid = root.Find(Collider), fresh = root.Find(PieceModel.NewName), worn = root.Find(PieceModel.WornName);
            leaf.SetParent(root, false);
            foreach (Transform part in new[] { solid, fresh, worn })
                part.SetParent(leaf, false);
            SecretLeaf moving = piece.AddComponent<SecretLeaf>();
            moving.m_leaf = leaf;
            return moving;
        }

        /// <summary>The bookcase swings like any door, a little slower: it is heavy.</summary>
        public static void Bookcase(GameObject piece)
        {
            SecretLeaf leaf = Hang(piece);
            (leaf.m_seconds, leaf.m_front, leaf.m_rear) = (1.6f, BookcaseShape.Front, BookcaseShape.Rear);
            leaf.m_disguise = Translations.Lang.Token("ebp_hidden_bookcase");
        }

        /// <summary>
        /// The stone grinds back clear of the wall's rough face, then aside behind it, for as long as the sound lasts. The
        /// copied wall has no Door: it gets the game's own component here, its animator and sounds from <see cref="LentParts"/>.
        /// </summary>
        public static void Stone(GameObject piece)
        {
            SecretLeaf leaf = Hang(piece);
            (leaf.m_slides, leaf.m_seconds, leaf.m_deep, leaf.m_wide) = (true, 2.6f, 1.2f, 1.98f);
            leaf.m_disguise = "$piece_stonewall2x1";
            piece.AddComponent<Animator>().cullingMode = AnimatorCullingMode.AlwaysAnimate;
            piece.AddComponent<Door>().m_name = piece.GetComponent<Piece>().m_name;
        }
    }
}