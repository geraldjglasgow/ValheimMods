using System.Collections.Generic;
using System.Linq;
using EliteCreaturesPack.Custom.Humans;
using EliteCreaturesPack.Outlaws.Data;
using EliteCreaturesPack.Outlaws.Fight;
using EliteCreaturesPack.Outlaws.Look;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// An outlaw as a creature of the game's: the player's body made hostile (<see cref="HumanShell"/>: rig, animator,
    /// swimming, footsteps, hit effects, network sync) with a Draugr's mind (<see cref="HumanAi"/>), then his own size,
    /// speeds, health, attacks and look. The player's body stays under his as a hidden skeleton: the game reads
    /// staggering, water and falling from its animator, and he borrows its swimming and falling
    /// (<see cref="OutlawPose"/>).
    /// </summary>
    internal static class OutlawCreature
    {
        public static GameObject Build(ZNetScene scene, OutlawKind kind, GameObject[] items, GameObject corpse)
        {
            GameObject creature = HumanShell.Copy(scene, kind.Prefab);
            Humanoid human = HumanShell.Convert(creature, scene);
            HumanAi.Add(creature, scene);
            HumanDeath.Quiet(human);
            Body(creature, human, kind);
            Mind(creature.GetComponent<MonsterAI>(), kind);
            human.m_defaultItems = items;
            Death(human, corpse);
            creature.GetComponent<CharacterDrop>().m_drops = Drops(scene, kind);
            Look(creature, kind);
            creature.AddComponent<OutlawBody>().Who = kind.Who;
            return creature;
        }

        private static void Body(GameObject creature, Humanoid human, OutlawKind kind)
        {
            var capsule = creature.GetComponent<CapsuleCollider>();
            (capsule.radius, capsule.height, capsule.center) = (kind.Radius, kind.Height, Vector3.up * kind.Height / 2f);
            human.m_name = "$" + kind.Word;
            (human.m_health, human.m_staggerDamageFactor) = (kind.Health, kind.Stagger);
            (human.m_walkSpeed, human.m_speed, human.m_runSpeed) = (kind.Walk, kind.Walk, kind.Run);
            (human.m_turnSpeed, human.m_runTurnSpeed, human.m_acceleration) = (300f, 300f, 0.5f);
            human.m_unarmedWeapon = null;
        }

        private static void Mind(MonsterAI ai, OutlawKind kind)
        {
            (ai.m_alertRange, ai.m_minAttackInterval) = (kind.Alert, kind.Rest);
            // robbers after the player: they leave a first hut standing
            ai.m_attackPlayerObjects = false;
        }

        /// <summary>The player's burst of blood, and the outlaw's body where the player's would lie.</summary>
        private static void Death(Humanoid human, GameObject corpse)
        {
            foreach (EffectList.EffectData effect in human.m_deathEffects.m_effectPrefabs.Where(e => e.m_prefab != null && e.m_prefab.GetComponent<Ragdoll>() != null))
            {
                effect.m_prefab = corpse;
            }
        }

        private static List<CharacterDrop.Drop> Drops(ZNetScene scene, OutlawKind kind) => kind.Drops
            .Select(d => new CharacterDrop.Drop { m_prefab = scene.GetPrefab(d.item), m_amountMin = d.least, m_amountMax = d.most, m_chance = d.chance })
            .Where(d => d.m_prefab != null).ToList();

        private static void Look(GameObject creature, OutlawKind kind)
        {
            var dress = creature.GetComponent<VisEquipment>();
            (dress.m_isPlayer, dress.m_bodyModel.enabled) = (false, false);
            Transform visual = creature.transform.Find("Visual");
            // no visible part of its own is left to wake it, and the game reads staggering from it on every peer
            visual.GetComponent<Animator>().cullingMode = AnimatorCullingMode.AlwaysAnimate;
            if (!OutlawLook.Drawn)
            {
                return;
            }
            GameObject rig = OutlawLook.Build(kind, visual, "character");
            creature.AddComponent<OutlawPose>();
            LODGroup distance = visual.GetComponent<LODGroup>();
            LOD[] steps = distance.GetLODs();
            steps[0].renderers = rig.GetComponentsInChildren<Renderer>(true);
            distance.SetLODs(steps);
        }
    }
}
