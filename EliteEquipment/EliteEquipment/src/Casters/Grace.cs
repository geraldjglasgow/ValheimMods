using Translations;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Valkyrie's Grace (features/casters.md, spell 16; Yagluth's page, <see cref="BossPages"/>): aimed like Mend, it stays
    /// on the friend marked, or the caster, for <see cref="Seconds"/> (<see cref="GraceEffect"/>, sent to the friend's owner
    /// by the game). The next damage that would kill them leaves them at 1 health instead (<see cref="GraceHold"/>), and
    /// nothing kills them for <see cref="Hold"/> seconds after, so the poison or the second blow behind it does not undo it.
    /// A friend can be saved once every <see cref="Wait"/> seconds: the save writes when that ends in the friend's own ZDO
    /// (<see cref="WaitKey"/>), which every machine near has, so a cast on them before then is refused before any eitr is
    /// paid; a death clears it with the character.
    /// </summary>
    public static class Grace
    {
        public const float Seconds = 60f;
        public const float Hold = 2f;
        public const float Wait = 300f;

        /// <summary>The network time's ticks until which this character cannot be graced again.</summary>
        public const string WaitKey = "EliteEquipment.graceWait";

        /// <summary>Why the cast cannot start (a word), or null; asked of the friend marked as it starts, or the caster.</summary>
        public static string Refusal(Player caster) => Waits(Target(HealTarget.Current, caster)) ? "ee_spell_grace_wait" : null;

        public static void Cast(Player caster, Spell spell, Character locked)
        {
            Character target = Target(locked, caster);
            target.GetSEMan().AddStatusEffect(GraceEffect.Hash, resetTime: true);
            CasterFx.Send(spell.ReleaseEffect, target.transform.position, target.GetZDOID(), spell);
        }

        public static bool Waits(Character character)
        {
            ZDO zdo = Zdo(character);
            return zdo != null && ZNet.instance != null && zdo.GetLong(WaitKey, 0L) > ZNet.instance.GetTime().Ticks;
        }

        /// <summary>
        /// The save, on the friend's owner: the wait begun and shown, the friend told, the valkyrie's wings opening round them for
        /// every player near. It adds a status effect and removes none, so it is safe while the game walks them (a burn or
        /// poison tick is dealt from there).
        /// </summary>
        public static void Saved(Character friend)
        {
            Zdo(friend)?.Set(WaitKey, ZNet.instance.GetTime().AddSeconds(Wait).Ticks);
            friend.GetSEMan().AddStatusEffect(GraceEffect.WaitHash, resetTime: true);
            friend.Message(MessageHud.MessageType.Center, Lang.Get("ee_spell_grace_held"));
            CasterFx.Send(StageFx.GraceSave, friend.transform.position, friend.GetZDOID(), Spells.Grace);
        }

        private static Character Target(Character marked, Player caster) => FriendTarget.StillValid(marked, caster) ? marked : caster;

        private static ZDO Zdo(Character character) =>
            character != null && character.m_nview != null && character.m_nview.IsValid() ? character.m_nview.GetZDO() : null;
    }
}