using System.Collections.Generic;
using EliteCrafting.Rules;

namespace EliteCrafting.Tables
{
    /// <summary>
    /// What one Rune Table holds, kept in its ZDO so the game saves and replicates it (rune-table.md section 6): a count
    /// per rune (<c>ecf_rt_rune_&lt;id&gt;</c>) and per essence (<c>ecf_rt_essence_&lt;id&gt;</c>), and the Raw Essence a
    /// table from before the five essences pooled (<c>ecf_rt_essence</c>). Anyone reads; only the ZDO's owner writes, and
    /// the table hands its ownership to whoever opens it (as the game's chests do), so every write here happens on the
    /// client that has it open. A write without ownership changes nothing and answers false.
    /// </summary>
    internal sealed class TableStore
    {
        private static readonly Dictionary<string, int> Keys = new Dictionary<string, int>();
        private static readonly int RawKey = "ecf_rt_essence".GetStableHashCode();
        private static readonly int CastKey = "ecf_rt_cast".GetStableHashCode();
        private static readonly int CastStoneKey = "ecf_rt_cast_stone".GetStableHashCode();

        private readonly ZNetView _view;

        public TableStore(ZNetView view)
        {
            _view = view;
        }

        public bool Valid => _view != null && _view.IsValid();

        public bool Writable => Valid && _view.IsOwner();

        public int Runes(string runeId) => Held(RuneKey(runeId));

        /// <summary>How much of one essence the table holds.</summary>
        public int Essence(string essenceId) => Held(EssenceKey(essenceId));

        /// <summary>Raw Essence, traded for any kind on the Trade tab.</summary>
        public int RawEssence => Held(RawKey);

        /// <summary>Every essence together, Raw Essence at what it trades for: what the table's bowl shows.</summary>
        public int AllEssence
        {
            get
            {
                int total = RawEssence / TrophyYields.RawPerEssence;
                foreach (string id in EssenceKinds.All)
                {
                    total += Essence(id);
                }
                return total;
            }
        }

        /// <summary>How many stones were used at the table (every client plays the vortex when it grows) and the last one's id.</summary>
        public int Casts => Held(CastKey);

        public string CastStone => Valid ? _view.GetZDO().GetString(CastStoneKey) : "";

        /// <summary>One use of a stone at the table, on its owner (<see cref="TableCast"/> shows it everywhere).</summary>
        public void MarkCast(string stoneId)
        {
            if (!Writable)
            {
                return;
            }
            ZDO zdo = _view.GetZDO();
            zdo.Set(CastStoneKey, stoneId);
            zdo.Set(CastKey, zdo.GetInt(CastKey) + 1);
        }

        public bool AddRunes(string runeId, int count) => Change(RuneKey(runeId), count);

        public bool TakeRunes(string runeId, int count) => Runes(runeId) >= count && Change(RuneKey(runeId), -count);

        public bool AddEssence(string essenceId, int amount) => Change(EssenceKey(essenceId), amount);

        public bool TakeEssence(string essenceId, int amount) =>
            Essence(essenceId) >= amount && Change(EssenceKey(essenceId), -amount);

        public bool AddRaw(int amount) => Change(RawKey, amount);

        public bool TakeRaw(int amount) => RawEssence >= amount && Change(RawKey, -amount);

        private int Held(int key) => Valid ? _view.GetZDO().GetInt(key) : 0;

        private bool Change(int key, int delta)
        {
            if (!Writable || delta == 0)
            {
                return Writable;
            }
            ZDO zdo = _view.GetZDO();
            zdo.Set(key, System.Math.Max(0, zdo.GetInt(key) + delta));
            return true;
        }

        private static int RuneKey(string runeId) => KeyOf("ecf_rt_rune_" + runeId);

        private static int EssenceKey(string essenceId) => KeyOf("ecf_rt_essence_" + essenceId);

        private static int KeyOf(string name)
        {
            if (!Keys.TryGetValue(name, out int key))
            {
                key = name.GetStableHashCode();
                Keys[name] = key;
            }
            return key;
        }
    }
}
