using EliteCreaturesPack.Core;
using HarmonyLib;

namespace EliteCreaturesPack.Outlaws.Fight
{
    /// <summary>
    /// An outlaw is in an attack for as long as his own clock says (<see cref="OutlawBody"/>), on every peer. Asked for
    /// every humanoid several times a frame: a lookup decides, and nothing else runs for anyone who is not one.
    /// </summary>
    [HarmonyPatch(typeof(Humanoid), nameof(Humanoid.InAttack))]
    internal static class OutlawInAttackPatch
    {
        private static void Postfix(Humanoid __instance, ref bool __result)
        {
            OutlawBody? body = OutlawBody.Find(__instance);
            if (body != null)
            {
                __result = body.Attacking;
            }
        }
    }

    /// <summary>The game started an outlaw's attack: his clock starts with it.</summary>
    [HarmonyPatch(typeof(Humanoid), nameof(Humanoid.StartAttack))]
    internal static class OutlawStartAttackPatch
    {
        private static void Postfix(Humanoid __instance, bool __result)
        {
            OutlawBody? body = __result ? OutlawBody.Find(__instance) : null;
            if (body != null)
            {
                SafeCall.Run("outlaw attack start", static b => b.Begin(), body);
            }
        }
    }
}
