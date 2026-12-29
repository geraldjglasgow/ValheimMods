using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The metre-sized pieces: grausten's quarter wall, the single floor tile and the steep stair, which stands on the game's
    /// grausten one's snap points and is climbed as it is (its jump triggers are kept).
    /// </summary>
    public static class StoneSmall
    {
        /// <summary>The steep stair's children that lift a climbing player from step to step.</summary>
        public static readonly string[] JumpTriggers = { "jump_trigger", "jump_trigger (1)", "jump_trigger (2)" };

        /// <summary>1 m by 1 m on the grausten walls' frame: the pivot at the middle of its foot.</summary>
        public static void Wall(Shape s, Mason m)
        {
            float half = Ashlar.Deep(m) * 0.5f;
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-0.5f, 0f, -half), new Vector3(0.5f, 0.5f, half));
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-0.5f, 0.5f, -half), new Vector3(0f, 1f, half));
            Ashlar.Block(s, m, Frame.Identity, new Vector3(0f, 0.5f, -half), new Vector3(0.5f, 1f, half));
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(1f, 1f, Ashlar.BoxDeep(m)));
            foreach (float x in new[] { 0.5f, -0.5f })
            {
                Ashlar.Snaps(s, m, "top", x, 1f);
                Ashlar.Snaps(s, m, "bottom", x, 0f);
            }
        }

        /// <summary>1 m by 1 m and 1 m thick like the game's stone floors, its middle at the origin.</summary>
        public static void Floor(Shape s, Mason m)
        {
            if (m.Sawn)
                Framed(s, m);
            else
                Hewn.From("stone_floor_2x2", "new/high", Looks.StoneFloor).Map(p => new Vector3(Drawn(p.x), p.y, Drawn(p.z))).Lay(s);
            s.Collider(Frame.Identity, new Vector3(1f, 1f, 1f));
            foreach (float y in new[] { 0.5f, -0.5f })
            {
                foreach ((float x, float z) in new[] { (0.5f, 0.5f), (0.5f, -0.5f), (-0.5f, 0.5f), (-0.5f, -0.5f) })
                    s.Snap(y > 0f ? "top" : "bottom", x, y, z);
            }
        }

        // The 2 m floor drawn in to 1 m: its rounded rim stays as wide as it is.
        private static float Drawn(float x) => Mathf.Abs(x) > 0.85f ? x - Mathf.Sign(x) * 0.5f : x * (0.35f / 0.85f);

        // A square tile in a border of four, on its block.
        private static void Framed(Shape s, Mason m)
        {
            const float bed = 0.36f, half = 0.5f, tile = 0.3f;
            Ashlar.Block(s, m, Frame.Identity, new Vector3(-half, -half, -half), new Vector3(half, bed, half));
            Ashlar.Tile(s, m, Frame.Identity, new Vector3(-tile, bed, -tile), new Vector3(tile, half, tile));
            for (int i = 0; i < 4; i++)
                Ashlar.Tile(s, m, Frame.Identity.TurnY(90f * i), new Vector3(-half, bed, tile), new Vector3(tile, half, half));
        }

        /// <summary>Three high steps, 1 m wide, up 2 m toward -z.</summary>
        public static void SteepStair(Shape s, Mason m)
        {
            const float deep = 0.655f, high = 0.9f;
            float[] tops = { 0.67f, 1.35f, 2f };
            for (int i = 0; i < tops.Length; i++)
            {
                float z = 0.66f - deep * i;
                Step(s, m, i, new Vector3(-0.5f, tops[i] - high, z - deep), new Vector3(0.5f, tops[i], z));
                s.Collider(Frame.At(0f, tops[i] - high * 0.5f, z - deep * 0.5f), new Vector3(1f, high, deep));
            }
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                s.Snap("bottom", x, 0f, 0.75f);
                s.Snap("top", x, 2f, -1.25f);
            }
        }

        // A block that runs in under the step above, no two equally wide; sawn ones carry a tread that stands out a little.
        private static void Step(Shape s, Mason m, int step, Vector3 min, Vector3 max)
        {
            const float under = 0.1f, tread = 0.14f, out_ = 0.045f;
            float in_ = 0.02f + 0.006f * step;
            if (m.Sawn)
            {
                Ashlar.Block(s, m, Frame.Identity, new Vector3(min.x + in_, min.y, min.z - under), new Vector3(max.x - in_, max.y - tread + 0.02f, max.z));
                Ashlar.Tile(s, m, Frame.Identity, new Vector3(min.x - 0.01f, max.y - tread, min.z), new Vector3(max.x + 0.01f, max.y, max.z + out_));
                return;
            }
            float wide = (max.x - min.x) * (step == 1 ? -1f : 1f), high = max.y - min.y, deep = max.z - min.z + under;
            // Its top keeps a third of the block's lumps, for feet; the middle one is mirrored, or all three would look alike.
            m.Block().Map(p => new Vector3(p.x * wide, p.y > 0.5f ? 0.5f * high + (p.y - 0.5f) * 0.35f : p.y * high, p.z * deep))
                .Move(0f, (min.y + max.y) * 0.5f, max.z - deep * 0.5f).Lay(s);
        }
    }
}
