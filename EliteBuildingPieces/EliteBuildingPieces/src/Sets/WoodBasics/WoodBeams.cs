using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// Poles, beams and rafters of finewood and Yggdrasil wood on the wood ones' sizes, pivots and snap points, and the crossed
    /// rafters under a roof's ridge. Rafters are sawn upright at both ends: they run on up a longer slope, and two meet in a
    /// plane at the ridge.
    /// </summary>
    public static class WoodBeams
    {
        private const float Thick = 0.4f, High = 0.44f, Past = 0.15f;

        /// <summary>2 m upright, its middle at the origin.</summary>
        public static void Pole(Shape s, Timber t)
        {
            Straight(s, t, new Vector3(0f, 1f, 0f));
            s.Collider(Frame.At(0f, 0f, 0f), new Vector3(Thick, 2f, Thick), true);
            s.Snap("top", 0f, 1f, 0f);
            s.Snap("bottom", 0f, -1f, 0f);
        }

        /// <summary>2 m along x, its middle at the origin.</summary>
        public static void Beam(Shape s, Timber t)
        {
            Straight(s, t, new Vector3(1f, 0f, 0f));
            s.Collider(Frame.At(0f, 0f, 0f), new Vector3(2f, Thick, Thick), true);
            s.Snap("edge", -1f, 0f, 0f);
            s.Snap("edge", 1f, 0f, 0f);
        }

        private static void Straight(Shape s, Timber t, Vector3 way)
        {
            if (t.Tier == Tier.Yggdrasil)
                Dvergr.Pole(s, t, way * -1f, way);
            else
                Joints.Stopped(s, t, way * -1f, way, Thick, Thick, 0f);
        }

        /// <summary>A rafter that rises this much over 2 m, its foot at this height.</summary>
        public static Action<Shape, Timber> Rafter(float rise, float foot) => (s, t) =>
        {
            Vector3 low = new Vector3(-1f, foot, 0f), high = new Vector3(1f, foot + rise, 0f);
            // A steep one's foot would reach far below the floor it stands on.
            Saw[] saws = { new Saw(-1f, 0f, new Vector3(-1f, 0f, 0f)), new Saw(1f, 0f, new Vector3(1f, 0f, 0f)), new Saw(0f, foot - 0.3f, new Vector3(0f, -1f, 0f)) };
            float past = High * 0.25f * rise + 0.05f;
            if (t.Tier == Tier.Yggdrasil)
            {
                Frame at = Frame.Between(low, high, new Vector3(0f, 0f, 1f));
                Joinery.Squared(s, Frame.Identity, at, new Vector3(High, Vector3.Distance(low, high) + past * 2f, High), t.Board, 1, 0.035f, saws);
                Dvergr.Collar(s, at, High, High);
            }
            else
            {
                Joints.Stopped(s, t, low, high, High, Thick, past, saws);
            }
            s.Collider(Frame.Between(low, high, new Vector3(0f, 0f, 1f)), new Vector3(High, Vector3.Distance(low, high), Thick));
            s.Snap("bottom", low.x, low.y, 0f);
            s.Snap("top", high.x, high.y, 0f);
        };

        /// <summary>Two rafters that cross between the four corners of a 2 m wide space this high, a little past them.</summary>
        public static Action<Shape, Timber> Cross(float rise) => (s, t) =>
        {
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 low = new Vector3(-side, 0f, 0f), high = new Vector3(side, rise, 0f), past = (high - low).normalized * Past;
                Crossed(s, t, low - past, high + past, side < 0f);
                s.Collider(Frame.Between(low - past, high + past, new Vector3(0f, 0f, 1f)), new Vector3(High, Vector3.Distance(low, high) + Past * 2f, Thick), true);
            }
            foreach (float face in new[] { -1f, 1f })
                Boss(s, t, Frame.At(0f, rise * 0.5f, 0f), face);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, 0f, 0f);
                s.Snap("top", x, rise, 0f);
            }
            s.Snap("center", 0f, rise * 0.5f, 0f);
        };

        // One of the two; the second is a hair thinner, so no two faces lie in one plane where they are halved together.
        private static void Crossed(Shape s, Timber t, Vector3 a, Vector3 b, bool second)
        {
            float hair = second ? 0.012f : 0f;
            if (t.Round)
                Logs.Between(s, a, b, second ? 0.9f : 0.92f);
            else if (t.Tier == Tier.Darkwood)
                Carved(s, a, b, second);
            else if (t.Tier == Tier.Finewood)
                Joints.Stopped(s, t, a, b, High - hair, Thick - hair, 0f);
            else
                Woodwork.Squared(s, t, a, b, High - hair, Thick - hair, t.Board);
        }

        // The game's carved darkwood beam, as many times as it takes to fill the length.
        private static void Carved(Shape s, Vector3 a, Vector3 b, bool second)
        {
            const float beam = 2f, middle = 0.2565f;
            Vector3 way = (b - a).normalized;
            float length = Vector3.Distance(a, b);
            int count = Mathf.RoundToInt(length / (beam * 1.2f));
            Vector3 up = new Vector3(-way.y, way.x, 0f);
            for (int i = 0; i < count; i++)
            {
                Vector3 at = a + way * (length * (i + 0.5f) / count) - up * middle;
                s.Borrow("darkwood_beam", "New/default", new Frame(at, way, up, new Vector3(0f, 0f, 1f)), new Vector3(length / count / beam, 1f, second ? 0.97f : 1f), Looks.DarkWood);
            }
        }

        // What pins the two together: a peg, or the dvergr's studded plate.
        private static void Boss(Shape s, Timber t, Frame middle, float face)
        {
            if (t.Tier == Tier.Yggdrasil)
            {
                const float plate = 0.3f;
                Frame at = (face < 0f ? middle : middle.TurnY(180f)).Move(0f, 0f, -Thick * 0.5f);
                s.Box(at.TurnZ(45f), new Vector3(plate, plate, 0.07f), Dvergr.Metal);
                s.Lathe(at.Move(0f, 0f, -0.034f).TurnX(-90f), new[] { new Vector2(0.09f, -0.005f), new Vector2(0f, 0.07f) }, Dvergr.Metal, 4);
            }
            else if (t.Tier == Tier.Finewood)
            {
                s.Box(Frame.At(0f, middle.Origin.y, face * Thick * 0.5f), new Vector3(0.1f, 0.1f, 0.06f), t.Board, 1, 0.012f);
            }
        }
    }
}
