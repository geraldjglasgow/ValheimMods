using HarmonyLib;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Where Valkyrie's Grace saves (<see cref="Grace"/>): every damage in the game, a blow, a fall, a burn or poison tick,
    /// ends in <c>Character.SetHealth</c> on the character's owner (<c>Character.ApplyDamage</c>, read 2026-12-25), after
    /// armour, resistances and shields; one that would leave no health leaves 1 while the grace is on, so the game's death
    /// check (<c>CheckDeath</c>) finds them alive. Costs one compare for every other health change.
    /// </summary>
    [HarmonyPatch(typeof(Character), nameof(Character.SetHealth))]
    public static class GraceHold
    {
        private const float Left = 1f;

        [HarmonyPrefix]
        private static void Prefix(Character __instance, ref float health)
        {
            if (health > 0f || !CastersSettings.On || __instance.IsDead())
                return;
            if (!(__instance.GetSEMan()?.GetStatusEffect(GraceEffect.Hash) is GraceEffect grace))
                return;
            health = Left;
            CasterSafe.Run("valkyrie's grace", grace.Save);
        }
    }
}