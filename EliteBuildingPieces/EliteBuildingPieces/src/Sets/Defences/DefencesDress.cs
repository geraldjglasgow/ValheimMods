using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// What the secret levers' copies of the game's candle need beyond their shape, once on each prefab: the candle's own fuel
    /// and switch go (its use key is the lever's), and the candlestick keeps its flame, moved to the wick on the arm.
    /// </summary>
    public static class DefencesDress
    {
        /// <summary>The candle's child with its flame and light.</summary>
        public const string Flame = "high";

        private const float Health = 100f;

        public static void Candlestick(GameObject piece)
        {
            Plain(piece);
            // It hangs on a wall; the candle stands on level ground only.
            piece.GetComponent<Piece>().m_notOnTiltingSurface = false;
            SecretLever.Fit(piece, "ebp_defences_candle_plain", -38f, Vector3.zero);
            Light(piece.transform.Find(Flame), piece.transform.Find(LeverShapes.Handle));
        }

        public static void Books(GameObject piece)
        {
            Plain(piece);
            SecretLever.Fit(piece, "ebp_defences_books_plain", -15f, new Vector3(0f, 0.035f, -0.075f));
        }

        private static void Plain(GameObject piece)
        {
            Object.DestroyImmediate(piece.GetComponent<Fireplace>());
            piece.GetComponent<WearNTear>().m_health = Health;
        }

        // The flame rides on the arm. What makes a candle count as a player's base goes: this one is only a lever.
        private static void Light(Transform flame, Transform arm)
        {
            if (flame == null || arm == null)
                return;
            foreach (EffectArea area in flame.GetComponentsInChildren<EffectArea>(true))
                Object.DestroyImmediate(area.gameObject);
            Transform fire = flame.Find("vfx");
            float low = fire != null ? fire.localPosition.y : 0f;
            flame.SetParent(arm, false);
            flame.localRotation = Quaternion.identity;
            flame.localPosition = LeverShapes.Wick - new Vector3(0f, low, 0f);
            flame.gameObject.SetActive(true);
        }
    }
}
