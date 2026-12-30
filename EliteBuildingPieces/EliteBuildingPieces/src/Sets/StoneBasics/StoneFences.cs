using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The balustrade and the fence gate, both 2 m long on the game's stone fence's frame (the pivot at the middle of the foot,
    /// snap points at both ends). The gate is a game Door with two metal leaves between low stone posts.
    /// </summary>
    public static class StoneFences
    {
        /// <summary>The balustrade's height, its rail's and its foot's.</summary>
        public const float High = 1f, RailHigh = 0.13f, FootHigh = 0.16f;

        private const float Pier = 0.13f;

        /// <summary>Four balusters between a foot and a rail; half a pier at each end, so two in a row share a whole one.</summary>
        public static void Balustrade(Shape s, Mason m)
        {
            Blocks(s, m);
            foreach (float x in Places())
                Baluster(s, m, Frame.At(x, 0f, 0f));
            s.Collider(Frame.At(0f, High * 0.5f, 0f), new Vector3(2f, High, 0.38f), true);
            Ends(s);
        }

        /// <summary>The foot, the rail and the half piers, 2 m along x.</summary>
        public static void Blocks(Shape s, Mason m)
        {
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-1f, 0f, -0.18f), new Vector3(1f, FootHigh, 0.18f));
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-1f, High - RailHigh, -0.19f), new Vector3(1f, High, 0.19f));
            foreach (float side in new[] { -1f, 1f })
            {
                float a = side, b = side * (1f - Pier);
                Ashlar.Block(s, m, Frame.Identity, new Vector3(Mathf.Min(a, b), FootHigh, -0.145f), new Vector3(Mathf.Max(a, b), High - RailHigh, 0.145f));
            }
        }

        /// <summary>Where the four balusters stand along x.</summary>
        public static IEnumerable<float> Places()
        {
            const int balusters = 4;
            float gap = 2f * (1f - Pier) / balusters;
            for (int i = 0; i < balusters; i++)
                yield return -1f + Pier + gap * (i + 0.5f);
        }

        private static void Ends(Shape s)
        {
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, High, 0f);
                s.Snap("bottom", x, 0f, 0f);
            }
        }

        /// <summary>
        /// One baluster standing on this place. Marble's is turned; grausten's is a square post set cornerwise, as the game's
        /// small grausten pillar.
        /// </summary>
        public static void Baluster(Shape s, Mason m, Frame at)
        {
            const float bottom = FootHigh - 0.01f, top = High - RailHigh + 0.01f;
            if (Ashlar.Thin(m))
            {
                Frame post = Frame.At(0f, (bottom + top) * 0.5f, 0f).TurnY(45f).In(at);
                s.Box(post, new Vector3(0.15f, top - bottom, 0.15f), m.Face, 1, 0.02f);
                foreach (float y in new[] { bottom + 0.06f, top - 0.06f })
                    s.Box(Frame.At(0f, y, 0f).In(at), new Vector3(0.24f, 0.12f, 0.24f), m.Face, 0, 0.025f);
                return;
            }
            Vector2[] profile =
            {
                new Vector2(0.11f, bottom), new Vector2(0.11f, bottom + 0.07f), new Vector2(0.065f, bottom + 0.12f), new Vector2(0.115f, bottom + 0.27f),
                new Vector2(0.055f, bottom + 0.54f), new Vector2(0.09f, bottom + 0.62f), new Vector2(0.09f, top),
            };
            s.Lathe(at, profile, m.Face, 8);
        }

        private const float Post = 0.36f, PostHigh = 1.2f, Opening = 1f - Post, Bar = 0.055f;

        /// <summary>Two low posts and two leaves of the stone's own metal, which swing away from the player who opens them.</summary>
        public static void Gate(Shape s, Mason m)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                GatePost(s, m, side * (1f - Post * 0.5f));
                s.Collider(Frame.At(side * (1f - Post * 0.5f), PostHigh * 0.5f, 0f), new Vector3(Post, PostHigh, Post));
            }
            Leaf(s.Node(Swing.Left, Frame.At(-Opening, 0f, 0f)), m, 1f);
            Leaf(s.Node(Swing.Right, Frame.At(Opening, 0f, 0f)), m, -1f);
            Ends(s);
        }

        // Plain stone's is the game's own pillar, small.
        private static void GatePost(Shape s, Mason m, float x)
        {
            const float half = Post * 0.5f, in_ = 0.03f, cap = PostHigh - 0.16f;
            if (!m.Sawn)
            {
                s.Borrow("stone_pillar", "new/stone_hgih", Frame.At(x, PostHigh * 0.75f, 0f), new Vector3(Post * 0.92f, PostHigh * 0.5f, Post * 0.92f));
                return;
            }
            Frame post = Frame.At(x, 0f, 0f);
            Ashlar.Block(s, m, post, new Vector3(-half, 0f, -half), new Vector3(half, 0.2f, half));
            Ashlar.Block(s, m, post, new Vector3(-half + in_, 0.19f, -half + in_), new Vector3(half - in_, cap + 0.01f, half - in_));
            Saw[] falls = new Saw[4];
            for (int i = 0; i < 4; i++)
                falls[i] = new Saw(0f, PostHigh, new Vector3((i - 1) % 2 * 0.1f, half, (i - 2) % 2 * 0.1f));
            Ashlar.Block(s, m, post, new Vector3(-half, cap, -half), new Vector3(half, PostHigh, half), falls);
        }

        // One leaf from its hinge at the origin toward the middle (+1: to +x): a frame, a middle rail and three pointed pales.
        private static void Leaf(Shape leaf, Mason m, float way)
        {
            const float wide = Opening - 0.012f, bottom = 0.1f, top = 0.9f;
            foreach (float x in new[] { Bar * 0.5f, wide - Bar * 0.5f })
                leaf.Beam(new Vector3(way * x, bottom, 0f), new Vector3(way * x, top + 0.04f, 0f), Bar, Bar, m.Iron, 0f);
            foreach (float y in new[] { bottom + 0.05f, 0.46f, top - 0.05f })
                leaf.Beam(new Vector3(way * 0.02f, y, 0f), new Vector3(way * (wide - 0.02f), y, 0f), Bar, Bar * 0.7f, m.Iron, 0f);
            const int pales = 3;
            for (int i = 1; i <= pales; i++)
                Pale(leaf, m, way * wide * i / (pales + 1), bottom + 0.02f, i == 2 ? 1.12f : 1.05f);
            foreach (float y in new[] { bottom + 0.05f, top - 0.05f })
                leaf.Box(Frame.At(way * -0.02f, y, 0f), new Vector3(0.09f, 0.09f, 0.09f), m.Iron);
            leaf.Collider(Frame.At(way * wide * 0.5f, (bottom + top) * 0.5f, 0f), new Vector3(wide, top - bottom + 0.1f, 0.08f), true);
        }

        private static void Pale(Shape leaf, Mason m, float x, float bottom, float top)
        {
            const float thick = 0.045f;
            float high = top - bottom;
            Solid pale = Solid.Box(new Vector3(thick, high, thick));
            foreach (Vector3 way in new[] { new Vector3(1f, 0f, 0f), new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f) })
                pale.Cut(new Vector3(way.x * 0.004f, high * 0.5f, way.z * 0.004f), new Vector3(way.x, 0.25f, way.z));
            leaf.Add(pale, Frame.At(x, (bottom + top) * 0.5f, 0f), m.Iron);
        }
    }
}
