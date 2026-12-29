using System;
using System.Globalization;
using StatusTemplates;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// What a drink from a well does to the player who takes it, on their own game: it washes off tar, fire and wet every time,
    /// and gives some stamina and a quicker recovery of it for a while (a status effect of ours), once every ten minutes. When
    /// the next one helps is kept with the character (its custom data) by the real clock, so neither another well, another
    /// world nor logging out shortens it.
    /// </summary>
    public static class WellDrink
    {
        private const string Key = "ebp_well_next";
        private const long Every = 600;
        private const float Lasts = 180f, AtOnce = 40f, Recovery = 1.25f;

        private static readonly int[] washed = { SEMan.s_statusEffectTared, SEMan.s_statusEffectBurning, SEMan.s_statusEffectWet };
        private static readonly string[] pictures = { "MeadStaminaMinor", "MeadTasty" };
        private static readonly StatusTemplate<SE_Stats> refreshed = new StatusTemplate<SE_Stats>("EBP_WellWater", Setup, () => GameIcons.Item(pictures));

        private static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        private static void Setup(SE_Stats effect)
        {
            (effect.m_name, effect.m_tooltip) = (Lang.Token("ebp_grounds_refreshed"), Lang.Token("ebp_grounds_refreshed_desc"));
            (effect.m_ttl, effect.m_staminaUpFront, effect.m_staminaRegenMultiplier) = (Lasts, AtOnce, Recovery);
        }

        /// <summary>Seconds until a drink helps again; 0 when it does.</summary>
        public static long Wait(Player player)
        {
            if (!player.m_customData.TryGetValue(Key, out string saved) || !long.TryParse(saved, NumberStyles.Integer, CultureInfo.InvariantCulture, out long next))
                return 0;
            long left = next - Now;
            // More than a whole wait: the clock was set back.
            return left > 0 && left <= Every ? left : 0;
        }

        public static void Take(Player player)
        {
            bool clean = false;
            foreach (int effect in washed)
                clean |= player.GetSEMan().RemoveStatusEffect(effect, true);
            if (Wait(player) == 0)
            {
                refreshed.Add(player, true);
                player.m_customData[Key] = (Now + Every).ToString(CultureInfo.InvariantCulture);
                player.Message(MessageHud.MessageType.Center, Lang.Get("ebp_grounds_well_drunk"));
            }
            else
                player.Message(MessageHud.MessageType.Center, Lang.Get(clean ? "ebp_grounds_well_washed" : "ebp_grounds_well_enough"));
            player.m_zanim.SetTrigger("eat");
            GameObject gulp = ZNetScene.instance.GetPrefab("sfx_drink");
            if (gulp != null)
                UnityEngine.Object.Instantiate(gulp, player.GetHeadPoint(), Quaternion.identity);
        }
    }
}
