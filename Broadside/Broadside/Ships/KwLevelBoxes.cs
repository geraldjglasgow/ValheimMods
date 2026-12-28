using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship's level boxes (its decks, hold floors, roofs and keels, <see cref="KwShipColliders"/>) gathered in the
    /// ship's frame before any is made, so the ones that run on into each other are one box (2026-12-25: the physics
    /// engine's work on a ship's body grows with the square of its boxes, and a straight ship's deck was a slab a part, more
    /// round each hatch). Two are joined when they touch along one way and reach alike the other two: as high to the
    /// millimetre, and as wide within <see cref="Wide"/> (the narrower kept, so no deck stands out past the hull; a tapering
    /// deck's strips are as wide as their narrower end already). One wholly inside another is left out. A box of a part
    /// turned any way but along or across the ship is kept as it is. Sea edits never change these parts. Pure.
    /// </summary>
    public sealed class KwLevelBoxes
    {
        private const float Wide = 0.02f, High = 0.001f, Touch = 0.01f, Square = 0.99999f;
        private readonly List<KwLevelBox> level = new List<KwLevelBox>();

        /// <summary>The boxes turned some other way: each its middle, size and turn.</summary>
        public List<(Vector3 Centre, Vector3 Size, Quaternion Turn)> Turned { get; } = new List<(Vector3 Centre, Vector3 Size, Quaternion Turn)>();

        /// <summary>A piece's box: its middle (kit axes) and its size in the piece's own Unity axes (across, up, along).</summary>
        public void Add(KwBpPiece piece, Vector3 kit, Vector3 size)
        {
            Vector3 centre = piece.Position + piece.Rotation * KwMesh.ToUnity(kit), along = piece.Rotation * Vector3.forward, up = piece.Rotation * Vector3.up;
            if (up.y < Square || Mathf.Abs(along.z) < Square)
            {
                Turned.Add((centre, size, piece.Rotation));
                return;
            }
            level.Add(new KwLevelBox(centre - size / 2f, centre + size / 2f));
        }

        /// <summary>The level boxes joined: each its middle and size in the ship's frame.</summary>
        public List<(Vector3 Centre, Vector3 Size)> Joined()
        {
            List<KwLevelBox> boxes = new List<KwLevelBox>(level);
            while (Pass(boxes, 2) | Pass(boxes, 0))
            {
            }
            boxes.RemoveAll(b => boxes.Exists(o => o != b && b.Inside(o, High)));
            return boxes.ConvertAll(b => ((b.Lo + b.Hi) / 2f, b.Hi - b.Lo));
        }

        // Every pair that runs on into each other one way (2 along the ship, 0 across it) made one; whether any was.
        private static bool Pass(List<KwLevelBox> boxes, int way)
        {
            bool any = false;
            for (int i = 0; i < boxes.Count; i++)
            {
                for (int k = i + 1; k < boxes.Count; k++)
                {
                    KwLevelBox? one = Join(boxes[i], boxes[k], way);
                    if (one == null)
                        continue;
                    boxes[i] = one;
                    boxes.RemoveAt(k);
                    (any, k) = (true, i);
                }
            }
            return any;
        }

        // Two that touch along a way and reach alike the others, as one: as wide as the narrower, never more than Wide less
        // than the widest it was made from.
        private static KwLevelBox? Join(KwLevelBox a, KwLevelBox b, int way)
        {
            if (!a.Same(b, 1, High) || a.Hi[way] < b.Lo[way] - Touch || b.Hi[way] < a.Lo[way] - Touch)
                return null;
            int side = 2 - way;
            KwLevelBox one = new KwLevelBox(Vector3.Max(a.Lo, b.Lo), Vector3.Min(a.Hi, b.Hi))
            {
                Least = Mathf.Min(a.Least, b.Least), Most = Mathf.Max(a.Most, b.Most),
            };
            if (way == 2 ? one.Lo.x - one.Least > Wide || one.Most - one.Hi.x > Wide : !a.Same(b, side, High))
                return null;
            one.Reach(way, Mathf.Min(a.Lo[way], b.Lo[way]), Mathf.Max(a.Hi[way], b.Hi[way]));
            return one;
        }
    }

    /// <summary>One of <see cref="KwLevelBoxes"/>: its corners in the ship's frame, and how far across the ship the widest box it was made from reached.</summary>
    public sealed class KwLevelBox
    {
        public KwLevelBox(Vector3 lo, Vector3 hi) => (Lo, Hi, Least, Most) = (lo, hi, lo.x, hi.x);

        public Vector3 Lo { get; private set; }
        public Vector3 Hi { get; private set; }
        public float Least { get; set; }
        public float Most { get; set; }

        /// <summary>From here to there along one axis (across the ship, the widest it has been too).</summary>
        public void Reach(int axis, float from, float to)
        {
            Vector3 lo = Lo, hi = Hi;
            (lo[axis], hi[axis]) = (from, to);
            (Lo, Hi) = (lo, hi);
            if (axis == 0)
                (Least, Most) = (Mathf.Min(Least, from), Mathf.Max(Most, to));
        }

        public bool Same(KwLevelBox other, int axis, float within) =>
            Mathf.Abs(Lo[axis] - other.Lo[axis]) <= within && Mathf.Abs(Hi[axis] - other.Hi[axis]) <= within;

        /// <summary>Whether it lies wholly in another (to so much).</summary>
        public bool Inside(KwLevelBox other, float within)
        {
            for (int axis = 0; axis < 3; axis++)
            {
                if (Lo[axis] < other.Lo[axis] - within || Hi[axis] > other.Hi[axis] + within)
                    return false;
            }
            return true;
        }
    }
}