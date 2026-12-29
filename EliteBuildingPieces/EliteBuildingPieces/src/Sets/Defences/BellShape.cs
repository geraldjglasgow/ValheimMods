using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The alarm bell's shape: the game's own cast bell under a small boarded roof, hung on a headstock between two log posts,
    /// with a rope to ring it by. Bell, headstock and rope are one moving part, swung by <see cref="AlarmBell"/>.
    /// </summary>
    public static class BellShape
    {
        /// <summary>The moving part's name.</summary>
        public const string Bell = "bell";

        private const float Side = 0.74f, Axle = 1.98f, Top = 2.32f, Cast = 0.74f, Drop = 0.98f;

        public static void Build(Shape s)
        {
            foreach (float side in new[] { 1f, -1f })
                Post(s, side * Side);
            s.Beam(new Vector3(-Side - 0.12f, Top, 0f), new Vector3(Side + 0.12f, Top, 0f), 0.17f, 0.17f, Swatches.Plank, 0.025f);
            foreach (float side in new[] { 1f, -1f })
                Roof(s, side);
            s.Beam(new Vector3(-Side - 0.24f, Top + 0.36f, 0f), new Vector3(Side + 0.24f, Top + 0.36f, 0f), 0.12f, 0.1f, Swatches.Plank, 0.02f);
            Hung(s.Node(Bell, Frame.At(0f, Axle, 0f)));
            s.Collider(Frame.At(0f, Top + 0.15f, 0f), new Vector3(Side * 2f + 0.4f, 0.42f, 0.8f));
            foreach (float x in new[] { 1f, -1f })
                s.Snap("bottom", x * Side, 0f, 0f);
            s.Snap("center", 0f, 0f, 0f);
        }

        // A log on a cross foot, braced both ways, with an iron plate where the axle turns.
        private static void Post(Shape s, float x)
        {
            float inside = x > 0f ? -1f : 1f;
            s.Log(new Vector3(x, 0f, 0f), new Vector3(x, Top, 0f), 0.125f, 0.115f, Swatches.Bark, 9);
            s.Beam(new Vector3(x, 0.08f, -0.52f), new Vector3(x, 0.08f, 0.52f), 0.2f, 0.16f, Swatches.Plank, 0.025f);
            foreach (float z in new[] { 1f, -1f })
                s.Beam(new Vector3(x, 0.1f, z * 0.42f), new Vector3(x, 0.72f, z * 0.05f), 0.1f, 0.1f, Swatches.Plank, 0.015f, new Vector3(1f, 0f, 0f));
            s.Box(Frame.At(x + inside * 0.115f, Axle, 0f), new Vector3(0.05f, 0.2f, 0.2f), Swatches.Iron, 1, 0.012f);
            s.Collider(Frame.At(x, Top * 0.5f, 0f), new Vector3(0.25f, Top, 0.25f));
            s.Collider(Frame.At(x, 0.08f, 0f), new Vector3(0.2f, 0.16f, 1.04f));
        }

        // One slope of the little roof: four boards side by side, each a little out of line.
        private static void Roof(Shape s, float side)
        {
            const int boards = 4;
            const float wide = 0.46f;
            Frame slope = Frame.At(0f, Top + 0.24f, side * 0.24f).TurnX(side * 33f);
            for (int i = 0; i < boards; i++)
            {
                Frame at = slope.Move((i - (boards - 1) * 0.5f) * wide, s.Vary(-0.008f, 0.008f), s.Vary(-0.015f, 0.015f));
                s.Box(at, new Vector3(wide - 0.004f, 0.06f, 0.62f), Swatches.Plank, 2, 0.014f);
            }
        }

        // In the headstock's frame: the axle along x.
        private static void Hung(Shape s)
        {
            s.Log(new Vector3(-Side + 0.1f, 0f, 0f), new Vector3(Side - 0.1f, 0f, 0f), 0.04f, 0.04f, Swatches.Iron, 7);
            s.Box(Frame.At(0f, 0f, 0f), new Vector3(0.94f, 0.17f, 0.17f), Swatches.Plank, 0, 0.025f);
            s.Borrow("Bell", "attach/model", Frame.At(0f, -Drop, 0f), new Vector3(Cast, Cast, Cast));
            foreach (float x in new[] { 0.09f, -0.09f })
                s.Box(Frame.At(x, -0.04f, 0f), new Vector3(0.05f, 0.27f, 0.2f), Swatches.Iron, 1, 0.01f);
            // Looked up into: dark inside, with the clapper hanging out of it.
            s.Disc(Frame.At(0f, -Drop + 0.06f, 0f).TurnX(180f), 0.35f, Swatches.Iron, 14);
            s.Lathe(Frame.At(0f, -Drop - 0.1f, 0f), new[] { new Vector2(0f, 0f), new Vector2(0.075f, 0.04f), new Vector2(0.085f, 0.09f), new Vector2(0.03f, 0.17f) }, Swatches.Iron, 8);
            s.Beam(new Vector3(0.36f, 0f, 0f), new Vector3(0.36f, 0.05f, -0.42f), 0.05f, 0.06f, Swatches.Iron, 0.008f);
            Ropes.Lay(s, new[] { new Vector3(0.36f, 0.05f, -0.4f), new Vector3(0.36f, -0.45f, -0.41f), new Vector3(0.355f, -0.95f, -0.4f) }, 0.024f);
            Ropes.Knot(s, new Vector3(0.355f, -0.95f, -0.4f), new Vector3(0f, 1f, 0f), 0.024f);
            s.Collider(Frame.At(0f, -Drop + 0.42f, 0f), new Vector3(0.68f, 0.84f, 0.68f));
        }
    }
}
