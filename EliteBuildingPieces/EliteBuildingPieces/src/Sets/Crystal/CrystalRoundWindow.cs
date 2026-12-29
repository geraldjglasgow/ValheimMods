using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The round window: a boarded 2 m wall panel with a wheel in it, a rim of twelve felloes and six spokes from a hub,
    /// a crystal pane between each two spokes.
    /// </summary>
    public static class CrystalRoundWindow
    {
        private const float Opening = 0.66f, RimIn = 0.55f, RimOut = 0.73f, Inside = 0.86f, Low = -0.88f, High = 0.88f;
        private const int Boards = 8, Felloes = 12, Spokes = 6;

        public static void Panel(Shape s, CrystalTimber timber)
        {
            CrystalWindows.Surround(s, 1f, -1f, 1f, timber.Frame);
            float wide = Inside * 2f / Boards;
            for (int i = 0; i < Boards; i++)
                Board(s, -Inside + wide * i, -Inside + wide * (i + 1), timber.Board);
            for (int i = 0; i < Felloes; i++)
                Felloe(s, 360f * i / Felloes, timber.Frame);
            for (int i = 0; i < Spokes; i++)
                Sector(s, 360f * i / Spokes, timber.Frame);
            s.Log(new Vector3(0f, 0f, -0.1f), new Vector3(0f, 0f, 0.1f), 0.115f, 0.115f, timber.Frame, 8);
            CrystalWindows.Body(s, 1f, -1f, 1f);
        }

        // A board beside the opening runs through; one that meets it is two, sawn on the slant along it (under the rim).
        private static void Board(Shape s, float left, float right, Swatch wood)
        {
            float middle = (left + right) * 0.5f, deep = 0.14f + s.Vary(-0.012f, 0.012f);
            if (Mathf.Min(Mathf.Abs(left), Mathf.Abs(right)) > Opening - 0.03f)
            {
                s.Add(CrystalTimber.Plank(new Vector3(right - left, High - Low, deep), 1, 0.014f), Frame.At(middle, 0f, 0f), wood);
                return;
            }
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 centre = new Vector3(middle, side * High * 0.5f, 0f);
                Vector3 a = new Vector3(left, side * Edge(left), 0f), b = new Vector3(right, side * Edge(right), 0f);
                Vector3 toOpening = new Vector3(a.y - b.y, b.x - a.x, 0f) * -side;
                Solid solid = CrystalTimber.Plank(new Vector3(right - left, High, deep), 1, 0.014f).Cut(a - centre, toOpening);
                s.Add(solid, Frame.At(centre), wood);
            }
        }

        private static float Edge(float x) => Mathf.Sqrt(Mathf.Max(0f, Opening * Opening - x * x));

        // In a frame turned to its place on the wheel: x along the rim, y outward; both ends sawn toward the hub.
        private static void Felloe(Shape s, float degrees, Swatch wood)
        {
            const float middle = (RimIn + RimOut) * 0.5f, half = Mathf.PI / Felloes;
            Vector3 size = new Vector3(2f * RimOut * Mathf.Tan(half), RimOut - RimIn, 0.33f + s.Vary(-0.014f, 0.014f));
            Vector3 hub = new Vector3(0f, -middle, 0f);
            Solid solid = CrystalTimber.Plank(size, 0, 0.025f);
            solid.Cut(hub, new Vector3(Mathf.Cos(half), -Mathf.Sin(half), 0f)).Cut(hub, new Vector3(-Mathf.Cos(half), -Mathf.Sin(half), 0f));
            s.Add(solid, Frame.Identity.TurnZ(degrees).Move(0f, middle, 0f), wood, 0);
        }

        // One spoke and the pane on its left.
        private static void Sector(Shape s, float degrees, Swatch wood)
        {
            const float step = 2f * Mathf.PI / Spokes, reach = RimIn + 0.09f;
            Frame at = Frame.Identity.TurnZ(degrees);
            s.Add(CrystalTimber.Plank(new Vector3(0.07f, RimIn - 0.03f, 0.13f), 1, 0.012f), at.Move(0f, (RimIn + 0.09f) * 0.5f, 0f), wood);
            CrystalPanes.Pane(s, at.Move(0f, 0f, s.Vary(-0.012f, 0.012f)), new Vector2(0f, 0.04f), Round(0f, reach), Round(step * 0.5f, reach), Round(step, reach));
        }

        private static Vector2 Round(float angle, float radius) => new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
    }
}
