using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// A hung bridge's shape, made from its <see cref="BridgeSpec"/> in the game on every peer: uneven planks (some grey
    /// with age, some with a corner gone) between two foot ropes, two hand ropes on hangers, and what is walked on: smooth
    /// overlapping boxes under the planks' tops, so no foot catches on a plank or falls between two. The hand ropes have no
    /// colliders: a player can jump off over them. The boxes let the rain through.
    /// </summary>
    public static class BridgeShape
    {
        /// <summary>The planks' tops over the posts' feet, and half their width.</summary>
        public const float Deck = 0.12f, HalfWide = 0.79f;

        private const float Thick = 0.07f, Pitch = 0.32f, FirstPlank = 0.17f, FootSide = 0.7f, FootRadius = 0.045f, HandSide = 0.94f, HandRadius = 0.042f;
        private const float HangerApart = 1.25f, HangerRadius = 0.026f, BoxLong = 1f, BoxThick = 0.16f;
        private static readonly Swatch OldPlank = new Swatch(Look.Of("woodwall", "woodwall_worn"), Rect.MinMaxRect(0f, 0f, 1f, 1f), false, 2f, 0.5f, true);

        /// <summary>The bridge; without its look only what is walked on (a dedicated server).</summary>
        public static Shape Of(BridgeSpec spec, bool look)
        {
            Shape s = new Shape(BridgePrefab.Name, Frame.Identity, new System.Random(spec.Seed));
            Walkway(s, spec);
            if (!look)
                return s;
            foreach (Frame at in PlankPlaces(spec, out float deep))
                Plank(s, at, deep / Mathf.Max(0.5f, at.Z.z), spec.Width(at.Origin.z / spec.Run + 0.5f));
            foreach (float side in new[] { -1f, 1f })
            {
                Ropes.Lay(s, Line(spec, t => spec.At(t, side * FootSide, Deck - 0.02f)), FootRadius);
                Ropes.Lay(s, Line(spec, t => Hand(spec, t, side)), HandRadius);
                Hangers(s, spec, side);
            }
            return s;
        }

        /// <summary>Where each plank lies (the middle of its top) and how deep its place is.</summary>
        public static List<Frame> PlankPlaces(BridgeSpec spec, out float deep)
        {
            float room = spec.Run - 2f * FirstPlank;
            int count = Mathf.Max(3, Mathf.RoundToInt(room / Pitch));
            deep = room / count;
            List<Frame> places = new List<Frame>(count);
            for (int i = 0; i < count; i++)
                places.Add(spec.FrameAt((FirstPlank + deep * (i + 0.5f)) / spec.Run).Move(0f, Deck, 0f));
            return places;
        }

        /// <summary>A hand rope's height: tied high on the posts, lower and pulled in by its hangers between them.</summary>
        public static Vector3 Hand(BridgeSpec spec, float along, float side)
        {
            float out_ = 2f * along - 1f;
            return spec.At(along, side * (HandSide - 0.05f * (1f - out_ * out_)), Mathf.Lerp(1.05f, BridgePostShape.HandHeight, out_ * out_));
        }

        private static void Plank(Shape s, Frame top, float deep, float narrow)
        {
            Vector3 size = new Vector3(2f * HalfWide * narrow + s.Vary(-0.1f, 0.02f), Thick + s.Vary(-0.008f, 0.008f), deep * s.Vary(0.8f, 0.92f));
            Vector3 half = size * 0.5f;
            Solid plank = Solid.Box(size).Cut(new Vector3(0f, half.y - 0.014f, half.z), new Vector3(0f, 1f, 1f))
                .Cut(new Vector3(0f, half.y - 0.014f, -half.z), new Vector3(0f, 1f, -1f));
            if (s.Random.Next(6) == 0)
            {
                float x = s.Random.Next(2) * 2f - 1f, z = s.Random.Next(2) * 2f - 1f;
                plank.Cut(new Vector3(x * (half.x - s.Vary(0.05f, 0.14f)), 0f, z * half.z), new Vector3(x, 0f, z * s.Vary(0.5f, 1.2f)));
            }
            Frame at = top.Move(s.Vary(-0.03f, 0.03f), s.Vary(-0.012f, 0.004f) - half.y, 0f).TurnY(s.Vary(-2.2f, 2.2f)).TurnZ(s.Vary(-0.8f, 0.8f));
            s.Add(plank, at, s.Random.Next(5) == 0 ? OldPlank : Swatches.Plank, 0);
        }

        private static List<Vector3> Line(BridgeSpec spec, System.Func<float, Vector3> at)
        {
            int steps = Mathf.Max(6, Mathf.CeilToInt(spec.Length / 0.8f));
            List<Vector3> line = new List<Vector3>(steps + 1);
            for (int i = 0; i <= steps; i++)
                line.Add(at((float)i / steps));
            return line;
        }

        private static void Hangers(Shape s, BridgeSpec spec, float side)
        {
            int count = Mathf.Max(2, Mathf.RoundToInt(spec.Run / HangerApart));
            for (int i = 1; i < count; i++)
            {
                float along = (i + s.Vary(-0.08f, 0.08f)) / count;
                Vector3 foot = spec.At(along, side * FootSide, Deck - 0.02f), hand = Hand(spec, along + s.Vary(-0.04f, 0.04f) / count, side);
                Ropes.Lay(s, new[] { foot, hand }, HangerRadius, 4);
                Ropes.Knot(s, hand, spec.At(along + 0.01f, 0f, 0f) - spec.At(along, 0f, 0f), HandRadius + 0.022f);
            }
        }

        // One strip of boxes; two side by side between turned posts, so their square ends follow the slant and leave no gap.
        private static void Walkway(Shape s, BridgeSpec spec)
        {
            if (Mathf.Max(Mathf.Abs(spec.TurnA), Mathf.Abs(spec.TurnB)) < 6f)
            {
                Strip(s, spec, 0f, HalfWide);
                return;
            }
            Strip(s, spec, HalfWide * -0.5f, HalfWide * 0.5f);
            Strip(s, spec, HalfWide * 0.5f, HalfWide * 0.5f);
        }

        // Boxes end to end along the curve, a little over each other; it bends so little between two that no edge is felt.
        private static void Strip(Shape s, BridgeSpec spec, float side, float half)
        {
            int count = Mathf.Max(3, Mathf.CeilToInt(spec.Run / BoxLong));
            for (int i = 0; i < count; i++)
            {
                float middle = (i + 0.5f) / count;
                Vector3 a = spec.At((float)i / count, side, Deck), b = spec.At((i + 1f) / count, side, Deck);
                Frame f = spec.FrameAt(middle);
                Vector3 z = (b - a).normalized, y = Vector3.Cross(z, f.X).normalized;
                Frame at = new Frame((a + b) * 0.5f, Vector3.Cross(y, z), y, z).Move(0f, BoxThick * -0.5f, 0f);
                float wide = 2f * half * spec.Width(middle) * Vector3.Dot(at.X, f.X) + 0.06f;
                s.Collider(at, new Vector3(wide, BoxThick, Vector3.Distance(a, b) + 0.04f), true);
            }
        }
    }
}
