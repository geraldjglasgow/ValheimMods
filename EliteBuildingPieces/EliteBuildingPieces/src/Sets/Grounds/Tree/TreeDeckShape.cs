using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The tree platform: a round deck of planks about a trunk, laid on beams that run to it and braces that come down to it, and a
    /// gap in the deck from its edge inward for a ladder (its snap points take the game's ladder and every one of ours). The
    /// trunk goes through the middle, whatever its size: beams and braces end inside it, and the rope that holds
    /// them (<see cref="Collar"/>) is drawn as wide as the trunk is. Two sizes: an oak's trunk is 4 m through, a birch's not
    /// one. Its origin is the deck's top at the trunk's middle.
    /// </summary>
    public sealed class TreeDeckShape
    {
        /// <summary>The rope round the trunk, and its radius as made; <see cref="TreeDeck"/> stretches it to the trunk.</summary>
        public const string Collar = "collar";
        public const float CollarRadius = 0.36f;

        private const float Plank = 0.08f, Beam = 0.17f, BraceLow = -1.75f, Edge = 0.075f;

        private readonly Shape s;
        private readonly float reach, gap, wide, gapHalf;
        private readonly int sides, beams;

        // The deck to the middle of its sides, where the ladder's gap begins, a board's width; three boards make the gap.
        private TreeDeckShape(Shape s, float reach, float gap, float wide, int sides, int beams)
        {
            (this.s, this.reach, this.gap, this.wide, this.sides, this.beams) = (s, reach, gap, wide, sides, beams);
            gapHalf = wide * 1.5f;
        }

        /// <summary>For trunks up to 2.5 m through.</summary>
        public static void Small(Shape s) => new TreeDeckShape(s, 2.8f, 1.35f, 0.4f, 12, 8).Lay();

        /// <summary>For oaks: trunks up to 4.8 m through.</summary>
        public static void Large(Shape s) => new TreeDeckShape(s, 4.3f, 2.55f, 0.43f, 16, 10).Lay();

        private void Lay()
        {
            int rows = Mathf.FloorToInt(reach / wide + 0.45f);
            for (int i = -rows; i <= rows; i++)
                Row(i * wide, i >= -1 && i <= 1);
            Rim();
            Bearers();
            Edging();
            Shape rope = s.Node(Collar, Frame.At(0f, BraceLow + 0.12f, 0f));
            for (int i = 0; i < 4; i++)
                Turn(rope, 0.075f * i - 0.11f);
            Solid();
            Snaps();
        }

        // One row of boards along z, sawn to the deck's outline; the gap is where the middle ones end sooner.
        private void Row(float x, bool open)
        {
            float from = -reach - 0.1f, to = open ? gap : reach + 0.1f, joint = s.Vary(-0.9f, 0.5f);
            foreach ((float a, float b) in new[] { (from, joint), (joint, to) })
            {
                Vector3 size = new Vector3(wide - 0.004f, Plank, b - a - 0.004f), middle = new Vector3(x, -Plank * 0.5f + s.Vary(-0.006f, 0f), (a + b) * 0.5f);
                Solid board = Kit.Solid.Box(size);
                foreach (float side in new[] { -1f, 1f })
                    board.Cut(new Vector3(side * (size.x * 0.5f - 0.011f), Plank * 0.5f, 0f), new Vector3(side, 1f, 0f));
                for (int i = 0; i < sides; i++)
                {
                    Vector3 out_ = Way(i + 0.5f);
                    board.Cut(out_ * reach - middle, out_);
                }
                if (board.Sides.Count > 0)
                    s.Add(board, Frame.At(middle), Swatches.Plank, 2);
            }
        }

        // The way to a corner of the deck (whole numbers) or the middle of a side (halves).
        private Vector3 Way(float side) => StoneRing.At(360f / sides * side, 1f, 0f);

        // Timbers under the deck's edge from corner to corner.
        private void Rim()
        {
            float corner = (reach - 0.1f) / Mathf.Cos(Mathf.PI / sides);
            for (int i = 0; i < sides; i++)
            {
                Vector3 a = Way(i) * corner, b = Way(i + 1) * corner, down = Vector3.up * (-Plank - Edge);
                if (Clip(ref a, ref b))
                    s.Beam(a + down, b + down, 0.13f, Edge * 2f, Swatches.Plank, 0.018f, new Vector3(0f, 1f, 0f));
            }
        }

        // The part of an edge that is not across the ladder's gap; false for none.
        private bool Clip(ref Vector3 a, ref Vector3 b)
        {
            float side = gapHalf + 0.06f;
            if (a.z < 0f || (Mathf.Abs(a.x) >= side && Mathf.Abs(b.x) >= side && a.x * b.x > 0f))
                return true;
            if (Mathf.Abs(a.x) < side && Mathf.Abs(b.x) < side)
                return false;
            bool first = Mathf.Abs(a.x) < side;
            (Vector3 inner, Vector3 outer) = first ? (a, b) : (b, a);
            inner = Vector3.Lerp(outer, inner, (Mathf.Abs(outer.x) - side) / (Mathf.Abs(outer.x) - inner.x * Mathf.Sign(outer.x)));
            (a, b) = first ? (inner, outer) : (outer, inner);
            return true;
        }

        // Beams from the trunk to the edge with a brace under each, the first and the last clear of the gap.
        private void Bearers()
        {
            const float first = 27f;
            for (int i = 0; i < beams; i++)
            {
                Vector3 way = StoneRing.At(first + (360f - 2f * first) / (beams - 1) * i, 1f, 0f);
                float y = -Plank - Beam * 0.5f + 0.004f;
                s.Beam(way * 0.06f + Vector3.up * y, way * (reach - 0.17f) + Vector3.up * y, 0.14f, Beam, Swatches.Plank, 0.02f, new Vector3(0f, 1f, 0f));
                Vector3 low = way * 0.04f + Vector3.up * BraceLow, high = way * (reach - 0.75f) + Vector3.up * (y - 0.06f);
                s.Beam(low, high, 0.12f, 0.13f, Swatches.Plank, 0.018f, Vector3.Cross(high - low, Vector3.Cross(way, Vector3.up)).normalized);
                s.Collider(Frame.Between(low, high, way), new Vector3(0.12f, Vector3.Distance(low, high), 0.12f), true);
            }
        }

        // Timbers round the ladder's gap.
        private void Edging()
        {
            float y = -Plank - Edge, out_ = reach * 0.985f - 0.1f;
            foreach (float x in new[] { -gapHalf - 0.06f, gapHalf + 0.06f })
                s.Beam(new Vector3(x, y, gap - 0.12f), new Vector3(x, y, out_), 0.12f, Edge * 2f, Swatches.Plank, 0.018f);
            s.Beam(new Vector3(-gapHalf - 0.1f, y, gap - 0.07f), new Vector3(gapHalf + 0.1f, y, gap - 0.07f), Edge * 2f, 0.12f, Swatches.Plank, 0.018f);
        }

        private static void Turn(Shape rope, float y)
        {
            List<Vector3> path = new List<Vector3>();
            for (int i = 0; i < 12; i++)
                path.Add(StoneRing.At(30f * i, CollarRadius, y + 0.008f * Mathf.Sin(i)));
            Ropes.Lay(rope, path, 0.042f, 5, true);
        }

        // The deck as strips along its boards: one behind the gap, four on each side of it, as long as the round deck is there.
        private void Solid()
        {
            const float y = Plank * -0.5f - 0.02f, thick = Plank + 0.04f;
            s.Collider(Frame.At(0f, y, (gap - reach) * 0.5f), new Vector3(gapHalf * 2f, thick, gap + reach));
            float inner = gapHalf;
            foreach (float share in new[] { 0.48f, 0.7f, 0.87f, 0.98f })
            {
                float outer = share * reach, middle = (inner + outer) * 0.5f, half = Mathf.Sqrt(reach * reach - Mathf.Pow(inner * 0.4f + outer * 0.6f, 2f));
                foreach (float side in new[] { -1f, 1f })
                    s.Collider(Frame.At(side * middle, y, 0f), new Vector3(outer - inner, thick, half * 2f));
                inner = outer;
            }
        }

        private void Snaps()
        {
            s.Snap("top", 0.5f, 0f, gap);
            s.Snap("top", -0.5f, 0f, gap);
            for (int i = 1; i < 4; i++)
            {
                Vector3 edge = StoneRing.At(90f * i, reach, 0f);
                s.Snap("edge", edge.x, 0f, edge.z);
            }
            s.Snap("center", 0f, 0f, 0f);
        }
    }
}
