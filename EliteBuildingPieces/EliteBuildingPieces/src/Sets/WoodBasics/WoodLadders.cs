using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The game's ladder in the other woods: its steps stand where the wood ladder's do and its jump triggers are kept, so
    /// it is climbed the same way, 2 m up toward -z. Two strings, four steps housed in them.
    /// </summary>
    public static class WoodLadders
    {
        /// <summary>The wood ladder's children that lift a climber from step to step.</summary>
        public static readonly string[] Triggers = { "jump_trigger", "jump_trigger (1)", "jump_trigger (2)" };

        private const float Out = 0.44f;

        public static void Ladder(Shape s, Timber t)
        {
            foreach (float side in new[] { -1f, 1f })
                String(s, t, side);
            Step(s, t, 0.05f, 0.85f, 0.3f);
            Step(s, t, 0.71f, 0.342f, 0.6f);
            Step(s, t, 1.37f, -0.32f, 0.6f);
            Step(s, t, 2.05f, -0.85f, 0.3f);
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                s.Snap("bottom", x, 0f, 1f);
                s.Snap("top", x, 2f, -1f);
            }
        }

        private static void String(Shape s, Timber t, float side)
        {
            bool stout = t.Tier == Tier.Timberwood || t.Tier == Tier.Yggdrasil;
            float wide = stout ? 0.14f : 0.11f, deep = stout ? 0.24f : 0.22f;
            Vector3 low = new Vector3(side * Out, -0.02f, 0.98f), high = new Vector3(side * Out, 1.98f, -0.98f), up = new Vector3(0f, 1f, 1f).normalized;
            Woodwork.Post(s, t, low, high, wide, deep, up);
            Frame at = Frame.Between(low, high, up);
            float length = Vector3.Distance(low, high);
            if (t.Tier == Tier.Yggdrasil)
            {
                foreach (float share in new[] { -0.36f, 0.12f })
                    s.Box(at.Move(0f, length * share, 0f), new Vector3(wide + 0.05f, 0.13f, deep + 0.05f), Dvergr.Metal, 0, 0.012f);
            }
            // As thin as the wood ladder's, and as far apart, for a player to pass between.
            s.Collider(at.Move(0f, 0f, 0f), new Vector3(0.1f, length, 0.2f), true);
        }

        private static void Step(Shape s, Timber t, float top, float z, float wide)
        {
            float thick = t.Tier == Tier.Timberwood ? 0.13f : 0.1f;
            s.Box(Frame.At(0f, top - thick * 0.5f, z), new Vector3(Out * 2f - 0.04f, thick, wide), t.Board, 0, t.Tier == Tier.Timberwood ? 0.035f : 0.02f);
            // The step's tenons through the strings, wedged.
            if (t.Tier == Tier.Finewood || t.Tier == Tier.Timberwood)
            {
                foreach (float side in new[] { -1f, 1f })
                    s.Box(Frame.At(side * (Out + 0.05f), top - thick * 0.5f, z), new Vector3(0.11f, 0.06f, 0.1f), t.Board, 0);
            }
            s.Collider(Frame.At(0f, top - 0.05f, z), new Vector3(0.9f, 0.1f, wide), true);
        }
    }
}
