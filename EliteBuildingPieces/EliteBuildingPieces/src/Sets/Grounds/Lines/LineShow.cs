using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The rope of a planned line in the air while a player looks at a post, so the other end and the sag show before anything
    /// is paid. Only on that player's screen; gone a moment after they look away.
    /// </summary>
    public sealed class LineShow : MonoBehaviour
    {
        private const int Points = 25;
        private const float Lasts = 0.25f, Wide = 0.08f;
        private static LineShow shown;

        private LineRenderer rope;
        private LinePlan drawn;
        private float until;

        /// <summary>Shows the plan's rope for a moment; asked again every frame the player looks.</summary>
        public static void Show(LinePlan plan)
        {
            if (shown == null)
            {
                shown = new GameObject("ebp_line_show").AddComponent<LineShow>();
                shown.rope = Rope(shown.gameObject, Wide, Points);
            }
            shown.until = Time.time + Lasts;
            if (shown.drawn != plan)
                shown.Draw(plan);
            if (!shown.gameObject.activeSelf)
                shown.gameObject.SetActive(true);
        }

        /// <summary>A line drawn as the cart draws its rope, its points in the world.</summary>
        public static LineRenderer Rope(GameObject on, float wide, int points)
        {
            LineRenderer line = on.AddComponent<LineRenderer>();
            (line.sharedMaterial, line.widthMultiplier, line.positionCount) = (LinePrefabs.Materials.New(Ropes.Rope), wide, points);
            (line.useWorldSpace, line.textureMode, line.shadowCastingMode) = (true, LineTextureMode.Tile, ShadowCastingMode.Off);
            return line;
        }

        private void Draw(LinePlan plan)
        {
            drawn = plan;
            for (int i = 0; i < Points; i++)
                rope.SetPosition(i, plan.Rope((float)i / (Points - 1)));
        }

        private void Update()
        {
            if (Time.time > until)
                gameObject.SetActive(false);
        }
    }
}
