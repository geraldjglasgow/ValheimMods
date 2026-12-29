using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Fight
{
    /// <summary>
    /// The Lookout's horn and the Chief's bellow: every outlaw in hearing is roused and set on the same target. Runs on
    /// the caller's owner; one owned by another peer is roused through the game's own alert message and finds the target
    /// itself.
    /// </summary>
    internal static class OutlawCalls
    {
        private const float Hearing = 40f;

        public static void Sounded(OutlawBody caller, OutlawStrike strike)
        {
            if (!strike.Calls)
            {
                return;
            }
            Character? foe = caller.Human.GetBaseAI()?.GetTargetCreature();
            foreach (OutlawBody other in OutlawBody.Loaded)
            {
                if (other != caller && Vector3.Distance(other.transform.position, caller.transform.position) < Hearing)
                {
                    Rouse(other, foe);
                }
            }
        }

        private static void Rouse(OutlawBody other, Character? foe)
        {
            if (!(other.Human.GetBaseAI() is MonsterAI ai) || other.Human.IsDead())
            {
                return;
            }
            ai.Alert();
            if (foe != null && other.Human.IsOwner() && ai.GetTargetCreature() == null)
            {
                ai.SetTarget(foe);
            }
        }
    }
}
