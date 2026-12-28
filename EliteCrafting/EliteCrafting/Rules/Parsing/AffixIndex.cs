using System;
using System.Collections.Generic;
using EliteCrafting.Core;
using EliteCrafting.Effects;

namespace EliteCrafting.Rules
{
    /// <summary>
    /// The affix family's cross-entry work, done once per load: the id table, the channel table (one per effect and
    /// param of the enabled affixes, with its cap resolved per channel: see <see cref="ResolveCap"/>), the
    /// rollable pools per item class with their fit, the note naming the retired ones and the load warnings (an
    /// affix with no class; unknown cap effects are errors).
    /// </summary>
    internal static class AffixIndex
    {
        public static void Build(AffixRules rules, RuleIssues issues)
        {
            Dictionary<string, AffixDef> byId = new Dictionary<string, AffixDef>(StringComparer.Ordinal);
            List<string> retired = new List<string>();
            foreach (AffixDef def in rules.Affixes)
            {
                byId[def.Id] = def;
                CheckRolls(def, retired, issues);
            }
            if (retired.Count > 0)
            {
                issues.Note($"{retired.Count} inscriptions have weight 0 and never roll (existing copies keep working): {string.Join(", ", retired)}");
            }
            rules.ById = byId;
            CheckCapKeys(rules, issues);
            rules.Channels = BuildChannels(rules);
            BuildPools(rules);
        }

        // Weight 0 is how an inscription is retired, so it is a note; no class to roll on is most likely a mistake.
        private static void CheckRolls(AffixDef def, List<string> retired, RuleIssues issues)
        {
            if (def.Enabled && (def.Weight <= 0f || NoTierWeight(def)))
            {
                retired.Add(def.Id);
            }
            if (def.Enabled && def.BestClasses.Count == 0 && def.AllowedClasses.Count == 0)
            {
                issues.Warn($"inscriptions[{def.Id}].classes", null, "names no class in best or allowed: it never rolls");
            }
        }

        private static bool NoTierWeight(AffixDef def)
        {
            foreach (AffixTierDef tier in def.Tiers)
            {
                if (tier.Weight > 0f)
                {
                    return false;
                }
            }
            return true;
        }

        private static void CheckCapKeys(AffixRules rules, RuleIssues issues)
        {
            foreach (string key in rules.Caps.Keys)
            {
                string effect = EffectPart(key);
                if (!EffectRegistry.IsRegistered(effect))
                {
                    issues.Error($"caps.{key}", null, $"'{effect}' is not an effect this version implements");
                }
            }
        }

        private static string EffectPart(string key)
        {
            int cut = key.IndexOf(':');
            return cut < 0 ? key : key.Substring(0, cut);
        }

        public static string ChannelKey(AffixDef def) => def.Param == null ? def.Effect : def.Effect + ":" + def.Param;

        private static List<ChannelDef> BuildChannels(AffixRules rules)
        {
            List<ChannelDef> channels = new List<ChannelDef>();
            Dictionary<string, ChannelDef> byKey = new Dictionary<string, ChannelDef>(StringComparer.Ordinal);
            foreach (AffixDef def in rules.Affixes)
            {
                if (!def.Enabled)
                {
                    continue;
                }
                string key = ChannelKey(def);
                if (!byKey.TryGetValue(key, out ChannelDef channel))
                {
                    channel = NewChannel(rules, def, key, channels.Count);
                    byKey[key] = channel;
                    channels.Add(channel);
                }
                def.ChannelIndex = channel.Index;
            }
            return channels;
        }

        private static ChannelDef NewChannel(AffixRules rules, AffixDef def, string key, int index)
        {
            return new ChannelDef
            {
                Index = index,
                Key = key,
                Effect = def.EffectDef,
                Param = def.Param,
                Cap = ResolveCap(rules, def, key),
                Sample = def,
            };
        }

        /// <summary>
        /// The cap of one channel (classes-and-tiers.md section 8): the most specific <c>caps:</c> key wins, each
        /// channel capped on its own. <c>effect:param</c>, then <c>effect</c> (so <c>damage_taken: 50</c> caps every
        /// damage type separately), then the registry default.
        /// </summary>
        private static float ResolveCap(AffixRules rules, AffixDef def, string key)
        {
            if (rules.Caps.TryGetValue(key, out float cap) || rules.Caps.TryGetValue(def.Effect, out cap))
            {
                return cap;
            }
            return def.EffectDef.DefaultCap ?? float.PositiveInfinity;
        }

        // One pool per class id any affix names, in file order; unknown ids get a pool no item reaches (ClassChecks warns).
        private static void BuildPools(AffixRules rules)
        {
            Dictionary<string, List<PoolEntry>> pools = new Dictionary<string, List<PoolEntry>>(StringComparer.Ordinal);
            foreach (AffixDef def in rules.Affixes)
            {
                if (!def.Enabled || def.Weight <= 0f)
                {
                    continue;
                }
                AddAll(pools, def, def.BestClasses, ClassFit.Best);
                AddAll(pools, def, def.AllowedClasses, ClassFit.Allowed);
            }
            rules.Pools = Freeze(pools);
        }

        private static void AddAll(Dictionary<string, List<PoolEntry>> pools, AffixDef def, IReadOnlyList<string> classes, ClassFit fit)
        {
            foreach (string classId in classes)
            {
                if (!pools.TryGetValue(classId, out List<PoolEntry> list))
                {
                    list = new List<PoolEntry>();
                    pools[classId] = list;
                }
                list.Add(new PoolEntry(def, fit));
            }
        }

        private static Dictionary<string, PoolEntry[]> Freeze(Dictionary<string, List<PoolEntry>> pools)
        {
            Dictionary<string, PoolEntry[]> frozen = new Dictionary<string, PoolEntry[]>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, List<PoolEntry>> pair in pools)
            {
                frozen[pair.Key] = pair.Value.ToArray();
            }
            return frozen;
        }
    }
}
