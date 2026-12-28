using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Surtr's Wake (features/casters.md, "Holding, slowing, stunning"; an Ashlands loot page): fire breaks out of the ground
    /// ahead of the caster toward the aim, <see cref="Bursts"/> times, each <see cref="Stride"/> m on from the last, following
    /// the ground; it stops at a wall, a steep bank or an edge. Every enemy standing within <see cref="Radius"/> m of a burst
    /// takes <see cref="Share"/> times the wand's bolt, all of it fire (which burns by the game's own rule), once a cast
    /// however many bursts reach it. A coroutine on the caster's machine; each burst is its own message.
    /// </summary>
    public static class Surtr
    {
        public const int Bursts = 5;
        public const float Stride = 3f;
        public const float Radius = 2.5f;
        public const float Share = 1.6f;
        private const float Every = 0.13f;
        private const float Climb = 2f;
        private const float Fall = 5f;

        private static readonly WaitForSeconds wait = new WaitForSeconds(Every);
        private static readonly List<Character> found = new List<Character>();

        public static void Cast(Player caster, ItemDrop.ItemData wand, Spell spell)
        {
            Vector3 way = Vector3.ProjectOnPlane(TipSpawn.AimPoint(caster) - caster.transform.position, Vector3.up);
            if (way.sqrMagnitude < 0.01f)
                way = Vector3.ProjectOnPlane(caster.transform.forward, Vector3.up);
            caster.StartCoroutine(Run(caster, wand, way.normalized));
        }

        private static IEnumerator Run(Player caster, ItemDrop.ItemData wand, Vector3 way)
        {
            var struck = new HashSet<Character>();
            Vector3 at = caster.transform.position;
            for (int burst = 0; burst < Bursts; burst++)
            {
                if (burst > 0)
                    yield return wait;
                if (caster == null || !CastersSettings.On || !GroundPoint.Step(ref at, way * Stride, Climb, Fall))
                    break;
                Vector3 spot = at;
                CasterSafe.Run("surtr's wake", () => Erupt(caster, wand, spot, struck));
            }
            if (struck.Count > 0 && caster != null)
                BreathCone.Raise(caster, wand);
        }

        private static void Erupt(Player caster, ItemDrop.ItemData wand, Vector3 spot, HashSet<Character> struck)
        {
            CasterFx.Send(StageFx.CastSurtr, spot, ZDOID.None, Spells.Surtr);
            var damage = new HitData.DamageTypes { m_fire = StrikeHit.Bolt(wand) };
            GroundTargets.Find(caster, spot, Radius, found);
            foreach (Character target in found)
            {
                if (struck.Add(target))
                    StrikeHit.Deal(caster, wand, target, Vector3.up, Share, damage);
            }
            found.Clear();
        }
    }
}
