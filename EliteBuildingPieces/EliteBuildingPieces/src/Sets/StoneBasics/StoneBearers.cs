using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The stones that carry: a lintel over an opening (a flat arch round a keystone), a buttress against a wall and the walkway
    /// behind a battlement on its corbels. What stands out of a wall is drawn in a side view (<see cref="side"/>): its x runs
    /// from the outside (-) to the wall (0), which is behind the piece (+z) for the player who places it.
    /// </summary>
    public static class StoneBearers
    {
        private static readonly Frame side = Frame.Identity.TurnY(-90f);

        // Where a piece that leans on a wall ends: the wall's snap points are on its face, or in the middle of a thin one.
        private static float Wall(Mason m) => Ashlar.Thin(m) ? -0.17f : 0f;

        // ---- Lintel ----

        /// <summary>2 m long and 1 m high like the wall's block, its middle at the origin; it holds between two walls.</summary>
        public static void Lintel(Shape s, Mason m)
        {
            const float key = 0.2f, spread = 0.1f, proud = 0.07f;
            float[] cuts = m.Sawn ? new[] { -0.62f, -key, key, 0.62f } : new[] { -key, key };
            for (int i = 0; i <= cuts.Length; i++)
            {
                bool middle = i == cuts.Length / 2;
                float left = i == 0 ? -1f : cuts[i - 1], right = i == cuts.Length ? 1f : cuts[i], out_ = middle ? proud : 0f;
                Voussoir(s, m, left, right, spread / key, out_);
            }
            s.Collider(Frame.Identity, new Vector3(2f, 1f, 1f));
            foreach (float x in new[] { 1f, -1f })
            {
                CastleStone.Snaps(s, "top", x, 0.5f);
                CastleStone.Snaps(s, "bottom", x, -0.5f);
            }
        }

        // One stone of the flat arch: its joints lean outward the more the further from the middle they are.
        private static void Voussoir(Shape s, Mason m, float left, float right, float lean, float proud)
        {
            Vector3 low = new Vector3(-1f, left * lean, 0f).normalized, high = new Vector3(1f, -right * lean, 0f).normalized;
            float wide = lean * 0.5f + 0.02f, from = Mathf.Max(-1f, left - Mathf.Abs(left) * wide), to = Mathf.Min(1f, right + Mathf.Abs(right) * wide);
            bool first = left <= -1f, last = right >= 1f;
            if (m.Sawn)
            {
                Saw[] a = first ? new Saw[0] : Ashlar.Joint(m, left, low, 0.5f + proud), b = last ? new Saw[0] : Ashlar.Joint(m, right, high, 0.5f + proud);
                Ashlar.Block(s, m, Frame.Identity, new Vector3(from, -0.5f - proud * 0.6f, -0.5f - proud), new Vector3(to, 0.5f, 0.5f + proud), a.Concat(b).ToArray());
                return;
            }
            Hewn stone = proud > 0f ? m.Block().Scale(0.86f, 1f + proud * 0.6f, 1f + proud * 2f).Move(0f, proud * -0.3f, 0f) : m.Long();
            if (!first)
                stone.Cut(new Vector3(left, 0f, 0f), low, m.Face);
            if (!last)
                stone.Cut(new Vector3(right, 0f, 0f), high, m.Face);
            stone.Lay(s);
        }

        // ---- Buttress ----

        /// <summary>2 m high against the wall behind it, 1 m deep at its foot, in two steps that each shed the rain.</summary>
        public static void Buttress(Shape s, Mason m)
        {
            const float step = -0.6f, first = 0.8f, second = 1.55f;
            float wall = Wall(m), half = Ashlar.Thin(m) ? 0.32f : 0.5f, top = 1.95f + wall * 0.667f;
            Saw low = new Saw(-1f, first - 0.04f, new Vector3(-1f, 1f, 0f)), high = new Saw(step, second - 0.04f, new Vector3(-0.667f, 1f, 0f));
            if (m.Sawn)
            {
                Ashlar.Block(s, m, side, new Vector3(-1.05f, 0f, -half - 0.05f), new Vector3(wall, 0.18f, half + 0.05f));
                Ashlar.Courses(s, m, side, new Vector3(-1f, 0.18f, -half), new Vector3(wall, 1.2f, half), low);
                Ashlar.Courses(s, m, side, new Vector3(step, 1.2f, -half), new Vector3(wall, 2f, half), high);
            }
            else
            {
                m.Block().Scale(1f, 1.25f, 1f).Move(-0.5f, 0.6f, 0f).Cut(low.At, low.Off).Lay(s, side);
                m.Block().Scale(-0.62f, 1f, 0.96f).Move(-0.3f, 1.5f, 0f).Cut(high.At, high.Off).Lay(s, side);
            }
            Band band = new Band(0.1f, 0.2f, 0.05f);
            Coping.Lay(s, m, side, new Vector2(-1.06f, first - 0.06f), new Vector2(step + 0.04f, first + 0.44f), half * 2f, band, -band.High);
            Coping.Lay(s, m, side, new Vector2(step - 0.06f, second - 0.04f), new Vector2(wall, top), half * 2f, band, -band.High);
            ButtressBoxes(s, wall, half);
        }

        private static void ButtressBoxes(Shape s, float wall, float half)
        {
            Box(s, new Vector3(-1f, 0f, -half), new Vector3(wall, 0.85f, half));
            Box(s, new Vector3(-0.8f, 0.85f, -half), new Vector3(wall, 1.1f, half));
            Box(s, new Vector3(-0.6f, 1.1f, -half), new Vector3(wall, 1.62f, half));
            Box(s, new Vector3(-0.35f, 1.62f, -half), new Vector3(wall, 1.92f, half));
            foreach (float y in new[] { 0f, 2f })
            {
                string place = y > 0f ? "top" : "bottom";
                s.Snap(place, 0f, y, 0f);
                s.Snap(place, 0.5f, y, 0f);
                s.Snap(place, -0.5f, y, 0f);
            }
            s.Snap("bottom", 0.5f, 0f, -1f);
            s.Snap("bottom", -0.5f, 0f, -1f);
        }

        // ---- Walkway ----

        private const float Deck = 0.3f, Reach = 2f, CorbelAt = 0.62f;

        /// <summary>
        /// A deck 2 m by 2 m level with the top of the wall behind it (the origin: the wall's top edge), on two corbels. Its
        /// other edge takes floors and stairs.
        /// </summary>
        public static void Walkway(Shape s, Mason m)
        {
            if (m.Sawn)
                SawnDeck(s, m);
            else
                m.Paving().Between(0, -1f, 1f, m.PavingSide).Between(2, -3f, 0f, m.PavingSide).Between(1, 0.5f - Deck, 2f, m.Face).Move(0f, -0.5f, 0f).Lay(s);
            foreach (float at in new[] { CorbelAt, -CorbelAt })
                Corbel(s, m, at);
            Box(s, new Vector3(-Reach, -Deck, -1f), new Vector3(Wall(m), 0f, 1f));
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("mid", x, 0f, 0f);
                s.Snap("end", x, 0f, -Reach);
            }
        }

        private static void SawnDeck(Shape s, Mason m)
        {
            const float slab = 0.18f, inside = 0.07f;
            foreach (float x in new[] { -1f, 0f })
            {
                Ashlar.Tile(s, m, Frame.Identity, new Vector3(x, -slab, -Reach), new Vector3(x + 1f, 0f, -1f));
                Ashlar.Tile(s, m, Frame.Identity, new Vector3(x, -slab, -1f), new Vector3(x + 1f, 0f, Wall(m)));
            }
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-1f, -Deck, -Reach + inside), new Vector3(1f, -slab, Wall(m)));
        }

        // Plain stone's is one block hewn to a bracket; sawn ones are three stones, each further out than the one below.
        private static void Corbel(Shape s, Mason m, float at)
        {
            float half = Ashlar.Thin(m) ? 0.14f : 0.19f, wall = Wall(m);
            if (m.Sawn)
            {
                const float high = 0.28f, nose = 0.13f;
                for (int i = 0; i < 3; i++)
                {
                    float out_ = -1.72f + i * 0.56f, top = 0.01f - Deck - i * high;
                    Ashlar.Block(s, m, side, new Vector3(out_, top - high, at - half), new Vector3(wall, top, at + half),
                        new Saw(out_, top - high + nose, new Vector3(-1f, -1f, 0f)));
                }
            }
            else
            {
                m.Long().Scale(0.9f, 0.92f, half * 2f).Move(-0.86f, -0.72f, at).Cut(new Vector3(-1.72f, -0.62f, 0f), new Vector3(-0.62f, -1.2f, 0f), m.Face).Lay(s, side);
            }
            Box(s, new Vector3(-1.65f, -0.6f, at - half), new Vector3(wall, -Deck, at + half));
            Box(s, new Vector3(-1.05f, -0.86f, at - half), new Vector3(wall, -0.6f, at + half));
            Box(s, new Vector3(-0.55f, -1.12f, at - half), new Vector3(wall, -0.86f, at + half));
        }

        // A collider between two corners of the side view.
        private static void Box(Shape s, Vector3 min, Vector3 max) => s.Collider(Frame.At((min + max) * 0.5f).In(side), max - min);
    }
}
