using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a decoration, or a dock lantern, gains from the wood it is made of: its health times the wood's against plain
    /// wood's (1 for the first three, whose decorations stay as they were; 1.8 for ancient bark up to 4.6 for timberwood),
    /// and what weather and fire do to it (<see cref="KwPierHardy"/>). Set on every peer as the piece builds, from the health
    /// the game woke it with (its base piece's, the world level counted in), so its owner reckons with it whoever that is; a
    /// damaged piece keeps the health it has.
    /// </summary>
    public static class KwDockSturdy
    {
        /// <summary>How many times plain wood's health a piece in this wood has.</summary>
        public static float Share(KwPierKind kind) => kind.Style == null ? 1f : kind.Health / KwPierKinds.Wood.Health;

        /// <summary>How far past the first three woods it is: 0 for those, 1 for ancient bark, 6 for timberwood.</summary>
        public static int Stage(KwPierKind kind) => kind.Style == null ? 0 : System.Array.IndexOf(KwPierKinds.All, kind) - 2;

        /// <summary>A piece just woken made as strong as its wood; once a piece.</summary>
        public static void Make(WearNTear? wear, KwPierKind kind)
        {
            if (wear == null || kind.Style == null)
                return;
            wear.m_health *= Share(kind);
            kind.Hardy.Apply(wear);
            ZDO? zdo = wear.m_nview != null && wear.m_nview.IsValid() ? wear.m_nview.GetZDO() : null;
            if (zdo != null)
                wear.m_healthPercentage = Mathf.Clamp01(zdo.GetFloat(ZDOVars.s_health, wear.m_health) / wear.m_health);
        }
    }
}
