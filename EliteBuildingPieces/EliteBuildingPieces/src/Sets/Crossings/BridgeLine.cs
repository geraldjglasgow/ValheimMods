using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The ropes of a planned bridge in the air while a player looks at a post: its two foot ropes and two hand ropes as
    /// they would hang, so the other end, the sag and what is in the way show before anything is paid. Only on that
    /// player's screen; gone a moment after they look away.
    /// </summary>
    public sealed class BridgeLine : MonoBehaviour
    {
        private const int Points = 17;
        private const float Lasts = 0.25f, Wide = 0.07f;
        private static BridgeLine shown;

        private readonly LineRenderer[] ropes = new LineRenderer[4];
        private BridgePlan drawn;
        private float until;

        /// <summary>Shows the plan's ropes for a moment; asked again every frame the player looks.</summary>
        public static void Show(BridgePlan plan)
        {
            if (shown == null)
                shown = new GameObject("ebp_bridge_line").AddComponent<BridgeLine>();
            shown.until = Time.time + Lasts;
            if (shown.drawn != plan)
                shown.Draw(plan);
            if (!shown.gameObject.activeSelf)
                shown.gameObject.SetActive(true);
        }

        private void Awake()
        {
            Material rope = BridgePrefab.Materials.New(Ropes.Rope);
            for (int i = 0; i < ropes.Length; i++)
            {
                GameObject part = new GameObject("rope");
                part.transform.SetParent(transform, false);
                LineRenderer line = part.AddComponent<LineRenderer>();
                (line.sharedMaterial, line.widthMultiplier, line.positionCount) = (rope, Wide, Points);
                (line.useWorldSpace, line.textureMode, line.shadowCastingMode) = (true, LineTextureMode.Tile, ShadowCastingMode.Off);
                ropes[i] = line;
            }
        }

        private void Draw(BridgePlan plan)
        {
            drawn = plan;
            for (int i = 0; i < Points; i++)
            {
                float along = (float)i / (Points - 1);
                for (int side = 0; side < 2; side++)
                {
                    ropes[side].SetPosition(i, plan.World(plan.Spec.At(along, side * 1.4f - 0.7f, BridgeShape.Deck)));
                    ropes[side + 2].SetPosition(i, plan.World(BridgeShape.Hand(plan.Spec, along, side * 2f - 1f)));
                }
            }
        }

        private void Update()
        {
            if (Time.time > until)
                gameObject.SetActive(false);
        }
    }
}
