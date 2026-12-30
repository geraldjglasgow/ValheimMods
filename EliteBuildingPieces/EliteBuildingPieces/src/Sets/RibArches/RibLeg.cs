using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// The part of an arch or a post that holds it up: its leg, as a box in the piece's own frame that reaches a little under
    /// the foot, as the game's do, but stays clear of the wall beside it.
    /// </summary>
    public sealed class RibLeg : MonoBehaviour
    {
        public Vector3 Middle, Size;

        public WearNTear.BoundData Bound() => new WearNTear.BoundData
        {
            m_pos = transform.TransformPoint(Middle), m_rot = transform.rotation, m_size = Size * 0.5f,
        };
    }

    /// <summary>
    /// An arch stands on its leg alone. The game lets a piece hang on whatever any of its colliders touches; bone that can
    /// stand on a wooden floor would then hang on the roof it should carry when its foot is gone. So of the boxes a piece looks
    /// for support with, an arch keeps its leg's. What lies on the arch still finds it, by its own boxes.
    /// </summary>
    [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.SetupColliders))]
    public static class RibLegHolds
    {
        [HarmonyPostfix]
        private static void Postfix(WearNTear __instance)
        {
            // Hardly any piece of the game has this set, so the others cost no search for a component.
            if (!__instance.m_forceCorrectCOMCalculation || !__instance.TryGetComponent(out RibLeg leg))
                return;
            if (__instance.m_clearCachedSupport)
                Announce(__instance);
            __instance.m_bounds.Clear();
            __instance.m_bounds.Add(leg.Bound());
        }

        // Just placed, a piece has its neighbours look for support afresh; the game does it with the boxes we take away.
        private static void Announce(WearNTear piece)
        {
            foreach (WearNTear.BoundData bound in piece.m_bounds)
            {
                int count = Physics.OverlapBoxNonAlloc(bound.m_pos, bound.m_size, WearNTear.s_tempColliders, bound.m_rot, WearNTear.s_rayMask);
                for (int i = 0; i < count; i++)
                {
                    WearNTear other = WearNTear.s_tempColliders[i].GetComponentInParent<WearNTear>();
                    if (other == null || other == piece || !other.m_nview.IsValid())
                        continue;
                    if (other.m_nview.IsOwner())
                        other.ClearCachedSupport();
                    else
                        other.m_nview.InvokeRPC(other.m_nview.GetZDO().GetOwner(), "RPC_ClearCachedSupport");
                }
            }
        }
    }
}
