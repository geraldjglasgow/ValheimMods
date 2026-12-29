using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The tower's spiral stair: an eighth of a turn that climbs 1 m in five steps round a newel, clockwise going up, as
    /// wide as the round tower inside. The pivot is the newel's foot; the next section stands on it, turned two notches on.
    /// Four of them climb the two wall courses of a storey over half the tower, and the other half is floor.
    /// </summary>
    public static class CastleStair
    {
        private const int Steps = 5;
        private const float Turn = TowerRing.Section / Steps, Rise = 1f / Steps, Newel = 0.34f, Thick = 0.3f;

        public static void Section(Shape s)
        {
            for (int i = 0; i < Steps; i++)
                Step(s, i);
            Post(s);
            foreach ((float from, float to) in new[] { (0.25f, 1.4f), (1.4f, TowerRing.Inner) })
            {
                for (int i = 0; i < Steps; i++)
                    Ramp(s, i, from, to);
            }
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(Newel * 1.8f, 1f, Newel * 1.8f));
            s.Snap("bottom", 0f, 0f, 0f);
            s.Snap("top", 0f, 1f, 0f);
            Vector3 start = TowerRing.At(0f, TowerRing.Inner, 0f), end = TowerRing.At(TowerRing.Section, TowerRing.Inner, 1f);
            s.Snap("edge", start.x, start.y, start.z);
            s.Snap("edge", end.x, end.y, end.z);
        }

        // One step: a long block's rough top, narrowed toward the newel. It runs a little under the step above; the last one
        // stops at the section's end, where a floor may lie.
        private static void Step(Shape s, int i)
        {
            float top = Rise * (i + 1), from = Turn * i - 0.6f, to = Turn * (i + 1) + (i + 1 < Steps ? 2.5f : -0.2f);
            float side = i % 2 == 0 ? 1f : -1f;
            Hewn.Long().Between(1, 0.5f - Thick, 2f, CastleStone.Face).Map(p => TowerRing.At(
                    Mathf.LerpUnclamped(from, to, p.z * side + 0.5f),
                    Mathf.LerpUnclamped(0.15f, TowerRing.Inner, p.x * 0.5f + 0.5f),
                    top + (p.y > 0.5f ? (p.y - 0.5f) * 0.35f : p.y - 0.5f)))
                .Lay(s);
        }

        // The newel: a block rounded off.
        private static void Post(Shape s)
        {
            Hewn.Block().Map(p =>
            {
                float across = Mathf.Sqrt(p.x * p.x + p.z * p.z), round = across < 0.001f ? 1f : Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) / across;
                return new Vector3(p.x * round * Newel * 2f, p.y > 0.5f ? 1f + (p.y - 0.5f) * 0.3f : p.y + 0.5f, p.z * round * Newel * 2f);
            }).Lay(s);
        }

        // What is walked on: a slope along the middle of the steps, never steeper than a player can stand on (the game
        // starts to slide one at 38 degrees), so near the newel it climbs in small ledges.
        private static void Ramp(Shape s, int i, float from, float to)
        {
            const float deep = 0.24f, steepest = 34f;
            float middle = (from + to) * 0.5f, run = middle * Turn * Mathf.Deg2Rad;
            float tilt = Mathf.Min(steepest, Mathf.Atan2(Rise, run) * Mathf.Rad2Deg);
            Frame slope = Frame.At(0f, Rise * (i + 0.5f) + 0.04f, 0f).TurnY(Turn * (i + 0.5f)).Move(0f, 0f, middle).TurnZ(tilt).Move(0f, deep * -0.5f, 0f);
            float wide = 2f * to * Mathf.Tan(Turn * 0.5f * Mathf.Deg2Rad) / Mathf.Cos(tilt * Mathf.Deg2Rad);
            s.Collider(slope, new Vector3(wide, deep, to - from));
        }
    }
}
