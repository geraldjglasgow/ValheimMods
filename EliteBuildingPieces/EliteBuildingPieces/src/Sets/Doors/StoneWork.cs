using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The masonry round a door or a window: uprights in courses, a lintel, a plain moulding round the opening in the smooth
    /// stones. Rough stone is cut from the game's blocks, never squeezed thin, so its lumps stay as big as in the walls
    /// beside it; the side toward the next wall is cut flat.
    /// </summary>
    public static class StoneWork
    {
        /// <summary>The stones of one side, from the opening out to the piece's end (half), so wide.</summary>
        public static void Upright(Shape s, Mason m, float side, float half, float wide, float bottom, float top, float deep)
        {
            int courses = Mathf.Max(1, Mathf.RoundToInt(top - bottom));
            float high = (top - bottom) / courses;
            for (int i = 0; i < courses; i++)
            {
                float y = bottom + high * (i + 0.5f);
                if (m.Sawn)
                    m.Sized(new Vector3(wide, high, deep)).Lay(s, Frame.At(side * (half - wide * 0.5f), y, 0f));
                else
                    // The blocks lap a little: with their cut sides in one plane the two would flicker there.
                    m.Block().Between(0, -2f, wide - 0.5f - 0.005f * (i % 2), m.Face).Scale(1f, high, deep).Lay(s, Frame.At(side * (half + 0.5f - wide), y, 0f).TurnY(side > 0f ? 0f : 180f));
            }
        }

        /// <summary>
        /// The stones over the opening. A high one is a flat arch: a wedge in its middle holds the two beside it, standing out
        /// a little.
        /// </summary>
        public static void Lintel(Shape s, Mason m, float half, float bottom, float top, float deep, bool keyed)
        {
            if (!keyed)
            {
                Stone(m, half * 2f, top - bottom, deep).Lay(s, Frame.At(0f, (bottom + top) * 0.5f, 0f));
                return;
            }
            foreach (float side in new[] { 1f, -1f })
                Stone(m, half, top - bottom, deep).Lay(s, Frame.At(side * half * 0.5f, (bottom + top) * 0.5f, 0f).TurnY(side > 0f ? 0f : 180f));
            float high = top - bottom + 0.06f, thick = deep + 0.14f;
            m.Sized(new Vector3(1f, 1f, 1f)).Map(p => new Vector3(p.x * (0.4f + p.y * 0.18f), p.y * high, p.z * thick)).Lay(s, Frame.At(0f, (bottom + top) * 0.5f - 0.028f, 0f));
        }

        // One stone, so long and so high, its middle at the origin.
        private static Hewn Stone(Mason m, float length, float high, float deep)
        {
            if (m.Sawn)
                return m.Sized(new Vector3(length, high, deep));
            Hewn stone = length > 1.4f ? m.Long() : m.Block();
            return stone.Between(1, 0.5f - high, 2f, m.Face).Move(0f, high * 0.5f - 0.5f, 0f);
        }

        /// <summary>A flat worn slab: a threshold, a window's sill. Too thin for the rough blocks, so a plain cut face.</summary>
        public static void Slab(Shape s, Mason m, Frame at, Vector3 size)
        {
            if (m.Sawn)
                Hewn.Sawn(size, m.Face, 0.016f).Lay(s, at);
            else
                s.Box(at, size, m.Face, 0, 0.016f);
        }

        /// <summary>A moulding round three sides of the opening, on both faces of the wall.</summary>
        public static void Trim(Shape s, Mason m, float inside, float bottom, float top, float deep)
        {
            const float wide = 0.13f, proud = 0.045f;
            foreach (float face in new[] { 1f, -1f })
            {
                float z = face * deep * 0.5f;
                foreach (float side in new[] { 1f, -1f })
                    Hewn.Sawn(new Vector3(wide, top - bottom, proud * 2f), m.Face, 0.02f).Lay(s, Frame.At(side * (inside + wide * 0.5f - 0.012f), (bottom + top) * 0.5f, z));
                Hewn.Sawn(new Vector3((inside + wide) * 2f + 0.05f, wide, proud * 2f + 0.02f), m.Face, 0.02f).Lay(s, Frame.At(0f, top + wide * 0.5f - 0.02f, z));
            }
        }

        /// <summary>Snap points as the tier's walls have them: on both faces of a thick wall, in the middle of a thin one.</summary>
        public static void Snaps(Shape s, Mason m, DoorPlan plan)
        {
            if (m.Tier == Tier.Grausten)
                plan.Snaps(s, 0f);
            else
                plan.Snaps(s, 0.5f, -0.5f);
        }
    }
}
