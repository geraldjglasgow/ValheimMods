using System.Collections.Generic;

namespace EliteEquipment.Casters
{
    /// <summary>The spells built so far, a loot page for every biome and a page for every boss (features/casters.md has them all), in Spellbook order.</summary>
    public static class Spells
    {
        public const string MendKey = "mend";

        public static readonly Spell Mend = new Spell
        {
            Key = MendKey, Icon = "ee_spellicon_mend", Eitr = 8f, Kind = SpellKind.Heal,
            Item = "EE_Spell_Mend", ItemIcon = "ee_spell_mend_icon",
            Motion = SpellClips.Reach, ChargeEffect = SpellFx.ChargeMend,
        };

        public static readonly Spell Hearthsong = new Spell
        {
            Key = "hearthsong", Icon = "ee_spellicon_hearthsong", Eitr = 15f, Kind = SpellKind.Chant,
            Effect = "EE_SE_Hearthsong", Item = "EE_Spell_Hearthsong", ItemIcon = "ee_spell_hearthsong_icon",
            Motion = SpellClips.Raise, ChargeEffect = SpellFx.ChargeHearth, ReleaseEffect = SpellFx.CastHearth,
        };

        public static readonly Spell Swiftness = new Spell
        {
            Key = "swiftness", Icon = "ee_spellicon_swiftness", Eitr = 15f, Kind = SpellKind.Chant,
            Effect = "EE_SE_Swiftness", Item = "EE_Spell_Swiftness", ItemIcon = "ee_spell_swiftness_icon",
            HueShift = 0.2f, Saturation = 0.75f, Boss = "Eikthyr",
            Motion = SpellClips.Sweep, ChargeEffect = SpellFx.ChargeSwift, ReleaseEffect = SpellFx.CastSwift,
        };

        /// <summary>
        /// Six of the Elder's seeds from the wand toward the aim (<see cref="VolleyCast"/>), with its own motion and effects
        /// (features/casters.md, "Spell animations": the wand thrust forward and held, a recoil per seed; green seeds
        /// spiralling into the tip; a green burst at the tip per seed).
        /// </summary>
        public static readonly Spell Volley = new Spell
        {
            Key = "volley", Icon = "ee_spellicon_volley", Eitr = 20f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Volley", ItemIcon = "ee_spell_volley_icon",
            HueShift = 0.2f, Tier = 2, Boss = "gd_king",
            Motion = SpellClips.Thrust, ChargeEffect = SpellFx.ChargeVolley, ReleaseEffect = SpellFx.CastVolley,
        };

        /// <summary>
        /// Takes every harmful status effect off the friend marked, or the caster, with a small heal (<see cref="Cleanse"/>):
        /// a Swamp loot page, Mend's reach motion, a pale water-blue charge at the tip and a washing splash on the target.
        /// </summary>
        public static readonly Spell Cleanse = new Spell
        {
            Key = "cleanse", Icon = "ee_spellicon_cleanse", Eitr = 12f, Kind = SpellKind.Heal,
            Item = "EE_Spell_Cleanse", ItemIcon = "ee_spell_cleanse_icon",
            HueShift = 0.45f, Saturation = 0.6f, Tier = 3,
            Motion = SpellClips.Reach, ChargeEffect = SpellFx.ChargeCleanse, ReleaseEffect = SpellFx.CastCleanse,
        };

        /// <summary>
        /// Moder's frost from the wand toward the aim, six bursts on the thrust's six <c>Hit</c>s (<see cref="BreathCast"/>):
        /// Moder's boss page, a frost charge at the tip, Moder's own breath as its release.
        /// </summary>
        public static readonly Spell Breath = new Spell
        {
            Key = "breath", Icon = "ee_spellicon_breath", Eitr = 25f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Breath", ItemIcon = "ee_spell_breath_icon",
            HueShift = 0.45f, Saturation = 0.5f, Tier = 4, Boss = "Dragon",
            Motion = SpellClips.Thrust, ChargeEffect = BreathCast.Charge,
        };

        /// <summary>A shield on the friend marked, or the caster (<see cref="Casters.Ward"/>): a Mountain loot page.</summary>
        public static readonly Spell Ward = new Spell
        {
            Key = "ward", Icon = "ee_spellicon_ward", Eitr = 20f, Kind = SpellKind.Ward,
            Item = "EE_Spell_Ward", ItemIcon = "ee_spell_ward_icon",
            HueShift = 0.45f, Saturation = 0.4f, Tier = 4,
            Motion = SpellClips.Reach, ChargeEffect = SpellFx.ChargeWard, ReleaseEffect = SpellFx.CastWard,
        };

        /// <summary>A dome at the caster's feet, less damage inside (<see cref="Casters.Sanctuary"/>): The Queen's page.</summary>
        public static readonly Spell Sanctuary = new Spell
        {
            Key = "sanctuary", Icon = "ee_spellicon_sanctuary", Eitr = 40f, Kind = SpellKind.Ward,
            Item = "EE_Spell_Sanctuary", ItemIcon = "ee_spell_sanctuary_icon",
            Saturation = 0.5f, Tier = 6, Boss = "SeekerQueen",
            Motion = SpellClips.Raise, ChargeEffect = SpellFx.ChargeWard, ReleaseEffect = SpellFx.CastSanctuary,
        };

        /// <summary>A chant of more damage (<see cref="Casters.WarChant"/>): a Plains loot page.</summary>
        public static readonly Spell WarChant = new Spell
        {
            Key = "warchant", Icon = "ee_spellicon_warchant", Eitr = 25f, Kind = SpellKind.Chant,
            Effect = "EE_SE_WarChant", Item = "EE_Spell_WarChant", ItemIcon = "ee_spell_warchant_icon",
            HueShift = 0.88f, Tier = 5,
            Motion = SpellClips.Raise, ChargeEffect = SpellFx.ChargeWar, ReleaseEffect = SpellFx.CastWarchant,
        };

        /// <summary>A chant of the feather cape's slow fall (<see cref="Casters.FeatherFall"/>): a Mountain loot page.</summary>
        public static readonly Spell FeatherFall = new Spell
        {
            Key = "featherfall", Icon = "ee_spellicon_featherfall", Eitr = 15f, Kind = SpellKind.Chant,
            Effect = "EE_SE_FeatherFall", Item = "EE_Spell_FeatherFall", ItemIcon = "ee_spell_featherfall_icon",
            HueShift = 0.45f, Saturation = 0.2f, Tier = 4,
            Motion = SpellClips.Sweep, ChargeEffect = SpellFx.ChargeFeather, ReleaseEffect = SpellFx.CastFeatherfall,
        };

        /// <summary>A healing circle on the ground where the caster aims, 8 s (<see cref="Casters.Spring"/>): a Swamp loot page.</summary>
        public static readonly Spell Spring = new Spell
        {
            Key = "spring", Icon = "ee_spellicon_spring", Eitr = 25f, Kind = SpellKind.Heal,
            Item = "EE_Spell_Spring", ItemIcon = "ee_spell_spring_icon",
            HueShift = 0.45f, Saturation = 0.6f, Tier = 3,
            Motion = SpellClips.Raise, ChargeEffect = SpellFx.ChargeCleanse, ReleaseEffect = HealReleases.Spring,
        };

        /// <summary>50 stamina to every player within 10 m (<see cref="Casters.SecondWind"/>): a Plains loot page.</summary>
        public static readonly Spell SecondWind = new Spell
        {
            Key = "secondwind", Icon = "ee_spellicon_secondwind", Eitr = 20f, Kind = SpellKind.Heal,
            Item = "EE_Spell_SecondWind", ItemIcon = "ee_spell_secondwind_icon",
            HueShift = 0.2f, Saturation = 0.75f, Tier = 5,
            Motion = SpellClips.Sweep, ChargeEffect = SpellFx.ChargeSwift, ReleaseEffect = HealReleases.SecondWind,
        };

        /// <summary>Mend jumping on to up to 4 friends, 20% less each (<see cref="Casters.ChainMend"/>): a Mistlands loot page.</summary>
        public static readonly Spell ChainMend = new Spell
        {
            Key = "chainmend", Icon = "ee_spellicon_chainmend", Eitr = 20f, Kind = SpellKind.Heal,
            Item = "EE_Spell_ChainMend", ItemIcon = "ee_spell_chainmend_icon", Tier = 6,
            Motion = SpellClips.Reach, ChargeEffect = SpellFx.ChargeMend, ReleaseEffect = HealReleases.ChainArc,
        };

        /// <summary>A friend dead within 3 min back at their grave (<see cref="Casters.Revive"/>): only in dungeon chests, 2%.</summary>
        public static readonly Spell Revive = new Spell
        {
            Key = "revive", Icon = "ee_spellicon_revive", Eitr = 50f, Kind = SpellKind.Heal,
            Item = "EE_Spell_Revive", ItemIcon = "ee_spell_revive_icon", ChestOnly = 0.02f,
            Motion = SpellClips.Reach, ChargeEffect = SpellFx.ChargeMend, ReleaseEffect = HealReleases.Revive,
        };

        /// <summary>A chant of more armour, a fixed amount, so it means most early (<see cref="CasterStatus"/>): the Black Forest's loot page.</summary>
        public static readonly Spell BarkSkin = new Spell
        {
            Key = "barkskin", Icon = "ee_spellicon_barkskin", Eitr = 20f, Kind = SpellKind.Chant,
            Effect = "EE_SE_BarkSkin", Item = "EE_Spell_BarkSkin", ItemIcon = "ee_spell_barkskin_icon",
            HueShift = 0.2f, Saturation = 0.75f, Tier = 2,
            Motion = SpellClips.Plant, ChargeEffect = StageFx.ChargeBark, ReleaseEffect = StageFx.CastBark,
        };

        /// <summary>A chant that resists poison: Bonemass's page.</summary>
        public static readonly Spell Purity = new Spell
        {
            Key = "purity", Icon = "ee_spellicon_purity", Eitr = 20f, Kind = SpellKind.Chant,
            Effect = "EE_SE_Purity", Item = "EE_Spell_Purity", ItemIcon = "ee_spell_purity_icon",
            HueShift = 0.25f, Tier = 3, Boss = "Bonemass",
            Motion = SpellClips.Circle, ChargeEffect = StageFx.ChargePurity, ReleaseEffect = StageFx.CastPurity,
        };

        /// <summary>The next killing blow leaves the friend marked, or the caster, at 1 health (<see cref="Casters.Grace"/>): Yagluth's page.</summary>
        public static readonly Spell Grace = new Spell
        {
            Key = "grace", Icon = "ee_spellicon_grace", Eitr = 40f, Kind = SpellKind.Ward,
            Item = "EE_Spell_Grace", ItemIcon = "ee_spell_grace_icon",
            HueShift = 0.47f, Saturation = 0.6f, Tier = 5, Boss = "GoblinKing",
            Motion = SpellClips.Heart, ChargeEffect = StageFx.ChargeGrace, ReleaseEffect = StageFx.CastGrace,
        };

        /// <summary>A chant that resists fire and puts it out (<see cref="AshwardEffect"/>): the Ashlands' loot page.</summary>
        public static readonly Spell Ashward = new Spell
        {
            Key = "ashward", Icon = "ee_spellicon_ashward", Eitr = 20f, Kind = SpellKind.Chant,
            Effect = "EE_SE_Ashward", Item = "EE_Spell_Ashward", ItemIcon = "ee_spell_ashward_icon",
            HueShift = 0.93f, Tier = 7,
            Motion = SpellClips.Fling, ChargeEffect = StageFx.ChargeAsh, ReleaseEffect = StageFx.CastAsh,
        };

        /// <summary>Half their health, no harmful effect and fresh chants for everyone near (<see cref="Casters.Hymn"/>): Fader's page.</summary>
        public static readonly Spell Hymn = new Spell
        {
            Key = "hymn", Icon = "ee_spellicon_hymn", Eitr = 50f, Kind = SpellKind.Heal, Reach = Casters.Hymn.Reach,
            Item = "EE_Spell_Hymn", ItemIcon = "ee_spell_hymn_icon",
            HueShift = 0.65f, Saturation = 0.8f, Tier = 7, Boss = "Fader",
            Motion = SpellClips.Skyward, ChargeEffect = StageFx.ChargeHymn, ReleaseEffect = StageFx.CastHymn,
        };

        /// <summary>A strong heal over 10 s for everyone near (<see cref="Casters.Renewal"/>): the Deep North's loot page.</summary>
        public static readonly Spell Renewal = new Spell
        {
            Key = "renewal", Icon = "ee_spellicon_renewal", Eitr = 35f, Kind = SpellKind.Heal, Reach = Casters.Renewal.Reach,
            Item = "EE_Spell_Renewal", ItemIcon = "ee_spell_renewal_icon",
            HueShift = 0.4f, Saturation = 0.8f, Tier = 8,
            Motion = SpellClips.Lift, ChargeEffect = StageFx.ChargeRenewal, ReleaseEffect = StageFx.CastRenewal,
        };

        /// <summary>A whip of light through every enemy in a line, hardest on the undead (<see cref="Casters.Lash"/>): a Black Forest loot page.</summary>
        public static readonly Spell Lash = new Spell
        {
            Key = "lash", Icon = "ee_spellicon_lash", Eitr = 15f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Lash", ItemIcon = "ee_spell_lash_icon",
            HueShift = 0.6f, Saturation = 0.6f, Tier = 2,
            Motion = SpellClips.Whip, ChargeEffect = StageFx.ChargeLash, ReleaseEffect = StageFx.CastLash,
        };

        /// <summary>Lightning from the sky onto where the caster aims (<see cref="Casters.Thunder"/>): a Plains loot page.</summary>
        public static readonly Spell Thunder = new Spell
        {
            Key = "thunder", Icon = "ee_spellicon_thunder", Eitr = 30f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Thunder", ItemIcon = "ee_spell_thunder_icon",
            HueShift = 0.48f, Saturation = 0.7f, Tier = 5,
            Motion = SpellClips.Smite, ChargeEffect = StageFx.ChargeThunder, ReleaseEffect = StageFx.CastThunder,
        };

        /// <summary>A frost storm round the caster for 8 s (<see cref="Casters.Winter"/>): the page of Kall, whose last form drops his loot.</summary>
        public static readonly Spell Winter = new Spell
        {
            Key = "winter", Icon = "ee_spellicon_winter", Eitr = 60f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Winter", ItemIcon = "ee_spell_winter_icon",
            HueShift = 0.45f, Saturation = 0.5f, Tier = 8, Boss = "FrozenKing_p3",
            Motion = SpellClips.Whirl, ChargeEffect = StageFx.ChargeWinter, ReleaseEffect = StageFx.CastWinter,
        };

        /// <summary>Roots that hold every enemy where aimed for 3 s (<see cref="Casters.Rootbind"/>): a Black Forest loot page.</summary>
        public static readonly Spell Rootbind = new Spell
        {
            Key = "rootbind", Icon = "ee_spellicon_rootbind", Eitr = 15f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Rootbind", ItemIcon = "ee_spell_rootbind_icon", HueShift = 0.2f, Saturation = 0.75f, Tier = 2,
            Motion = SpellClips.Pull, ChargeEffect = StageFx.ChargeRootbind, ReleaseEffect = StageFx.CastRootbind,
        };

        /// <summary>A bog that slows every enemy in it for 8 s (<see cref="Casters.Mire"/>): a Swamp loot page.</summary>
        public static readonly Spell Mire = new Spell
        {
            Key = "mire", Icon = "ee_spellicon_mire", Eitr = 20f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Mire", ItemIcon = "ee_spell_mire_icon", HueShift = 0.12f, Saturation = 0.8f, Tier = 3,
            Motion = SpellClips.Stir, ChargeEffect = StageFx.ChargeMire, ReleaseEffect = StageFx.CastMire,
        };

        /// <summary>A blast that stuns every enemy within 7 m (<see cref="Casters.Horn"/>): a Mistlands loot page.</summary>
        public static readonly Spell Horn = new Spell
        {
            Key = "horn", Icon = "ee_spellicon_horn", Eitr = 25f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Horn", ItemIcon = "ee_spell_horn_icon", Tier = 6,
            Motion = SpellClips.Blow, ChargeEffect = StageFx.ChargeHorn, ReleaseEffect = StageFx.CastHorn,
        };

        /// <summary>Fire breaking out of the ground in a line 15 m long (<see cref="Casters.Surtr"/>): an Ashlands loot page.</summary>
        public static readonly Spell Surtr = new Spell
        {
            Key = "surtr", Icon = "ee_spellicon_surtr", Eitr = 40f, Kind = SpellKind.Strike,
            Item = "EE_Spell_Surtr", ItemIcon = "ee_spell_surtr_icon", HueShift = 0.93f, Tier = 7,
            Motion = SpellClips.Bowl, ChargeEffect = StageFx.ChargeSurtr, ReleaseEffect = StageFx.CastSurtr,
        };

        public static readonly IReadOnlyList<Spell> All = new[]
        {
            Mend, Hearthsong, Swiftness, Volley, Cleanse, Breath, Ward, Sanctuary, WarChant, FeatherFall,
            Spring, SecondWind, ChainMend, Revive, BarkSkin, Purity, Grace, Ashward, Hymn, Renewal,
            Lash, Thunder, Winter, Rootbind, Mire, Horn, Surtr,
        };

        public static Spell Find(string key)
        {
            foreach (Spell spell in All)
            {
                if (spell.Key == key)
                    return spell;
            }
            return null;
        }

        public static Spell ByItem(string prefab)
        {
            foreach (Spell spell in All)
            {
                if (spell.Item == prefab)
                    return spell;
            }
            return null;
        }
    }
}
