using System.Collections.Generic;
using EliteCrafting.Affixes;
using EliteCrafting.Items;
using EliteCrafting.Rules;

namespace EliteCrafting.Rolling
{
    /// <summary>
    /// One roll's working state over a builder (classes-and-tiers.md section 5): which ids and exclusion groups the item
    /// already holds, its prefix and suffix counts against the rarity's limits, and the two-stage draw itself - the
    /// affix by <c>weight</c> from the item class's pool, then its tier by tier weight, then the value. Short-lived:
    /// made per roll, never shared.
    /// <para>
    /// Occupancy: every affix on the item holds its id (dormant ones too); its exclusion group and kind are known when
    /// the id is still defined (enabled or not); an orphaned id has neither and blocks nothing else.
    /// </para>
    /// <para>
    /// An essence (<see cref="RollContext.Essence"/>) is owed one inscription: the first one drawn comes from its own, and
    /// the rest from the whole pool.
    /// </para>
    /// </summary>
    internal sealed class AffixDraw
    {
        private readonly RollContext _context;
        private readonly AffixLimits _limits;
        private readonly HashSet<string> _ids = new HashSet<string>();
        private readonly HashSet<string> _groups = new HashSet<string>();
        private readonly List<PoolEntry> _candidates = new List<PoolEntry>();
        private readonly List<AffixTierDef> _tiers = new List<AffixTierDef>();
        private readonly List<float> _weights = new List<float>();
        private string? _owed;

        public AffixDraw(ItemStateBuilder builder, RollContext context)
        {
            Builder = builder;
            _context = context;
            _owed = context.Essence;
            _limits = AffixLimits.For(builder, context);
            foreach (AffixRoll roll in builder.Affixes)
            {
                Occupy(roll.Id);
            }
        }

        public ItemStateBuilder Builder { get; }

        /// <summary>Draws one affix and appends it. False (nothing changed) when the pool has no candidate.</summary>
        public bool TryAdd()
        {
            if (!TryDraw(out AffixRoll roll, out AffixDef def))
            {
                return false;
            }
            Builder.AddAffix(roll);
            Occupy(roll.Id);
            _limits.Count(def);
            _owed = null;
            return true;
        }

        private bool TryDraw(out AffixRoll roll, out AffixDef def)
        {
            roll = default;
            def = null!;
            Gather();
            int index = PickAffix();
            if (index < 0)
            {
                return false;
            }
            PoolEntry entry = _candidates[index];
            def = entry.Def;
            TierEligibility.Eligible(def, entry.Fit, _context, _tiers);
            AffixTierDef tier = TierEligibility.Pick(_tiers, _context, _weights);
            roll = TierValues.Roll(def, tier, _context);
            return true;
        }

        /// <summary>Marks an id (and its exclusion group) as held by the item.</summary>
        private void Occupy(string id)
        {
            _ids.Add(id);
            string? group = _context.Rules.Affixes.Get(id)?.ExclusionGroup;
            if (group != null)
            {
                _groups.Add(group);
            }
        }

        /// <summary>Every inscription the next draw could take, in pool order; draws nothing (the Rune Table shows them).</summary>
        public void Candidates(List<PoolEntry> into)
        {
            Gather();
            into.Clear();
            into.AddRange(_candidates);
        }

        private void Gather()
        {
            _candidates.Clear();
            IReadOnlyList<PoolEntry> pool = _context.Rules.Affixes.Pool(_context.Class.ClassId);
            for (int i = 0; i < pool.Count; i++)
            {
                if (IsCandidate(pool[i]))
                {
                    _candidates.Add(pool[i]);
                }
            }
        }

        private bool IsCandidate(PoolEntry entry)
        {
            AffixDef def = entry.Def;
            if (!def.Enabled || def.Weight <= 0f || _ids.Contains(def.Id) || !_limits.Allows(def.Kind) || (_owed != null && def.Essence != _owed))
            {
                return false;
            }
            if (def.ExclusionGroup != null && _groups.Contains(def.ExclusionGroup))
            {
                return false;
            }
            if (!ItemClasses.Satisfies(_context.Class, def.Requires))
            {
                return false;
            }
            TierEligibility.Eligible(def, entry.Fit, _context, _tiers);
            return _tiers.Count > 0;
        }

        private int PickAffix()
        {
            _weights.Clear();
            foreach (PoolEntry entry in _candidates)
            {
                _weights.Add(entry.Def.Weight);
            }
            return RollMath.PickWeighted(_weights, _context.Random);
        }
    }
}
