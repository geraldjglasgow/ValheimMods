using System.Collections.Generic;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// The game sound played with each caster effect (the game's own recordings, by sound prefab name, picked 2026-10-09
    /// from the game's prefab list): the spirit caller's cast, the healing mead, the stamina mead, the frost orb's cast for
    /// a bolt landing, the frost orbs' shield for a full charge. A name the game lacks plays nothing.
    /// </summary>
    public static class CasterSounds
    {
        private static readonly Dictionary<string, string> sounds = new Dictionary<string, string>
        {
            { CasterFx.Cast, "sfx_staffspiritcaller_cast" },
            { CasterFx.Mend, "sfx_Potion_health_Start" },
            { CasterFx.Chant, "sfx_Potion_stamina_Start" },
            // The chants' own releases keep the shared ring's sound.
            { SpellFx.CastHearth, "sfx_Potion_stamina_Start" },
            { SpellFx.CastSwift, "sfx_Potion_stamina_Start" },
            // Cleanse's splash: the frost resistance mead's cool pour (no water splash among the game's sounds).
            { SpellFx.CastCleanse, "sfx_Potion_frostresist_Start" },
            // Ward's bubble and Sanctuary's dome: the frost staff's shield as it forms.
            { SpellFx.CastWard, "sfx_stafffrostorbs_shield_spawn" },
            { SpellFx.CastSanctuary, "sfx_stafffrostorbs_shield_spawn" },
            { SpellFx.CastWarchant, "sfx_Potion_stamina_Start" },
            { SpellFx.CastFeatherfall, "sfx_Potion_stamina_Start" },
            // The stage spells' (picked 2026-12-25, each checked in the running game's
            // prefabs: not every sound in its files is among them): roots growing, the resistance meads, an offering
            // taken, a valkyrie's wing beat, a secret found for a life saved, Kall's frozen whip and storm, the blood thunder staff's thunder.
            { StageFx.CastBark, "sfx_staff_elder_grow" },
            { StageFx.CastPurity, "sfx_Potion_frostresist_Start" },
            { StageFx.CastAsh, "sfx_Potion_fireresist_Start" },
            { StageFx.CastHymn, "sfx_offering" },
            { StageFx.CastRenewal, "sfx_Potion_health_large" },
            { StageFx.CastGrace, "sfx_fallenvalkyrie_wingflap" },
            { StageFx.GraceSave, "sfx_secretfound" },
            { StageFx.CastLash, "sfx_frozenking_frozenspark_whip" },
            { StageFx.CastThunder, "sfx_staffthunderblood_thunder" },
            { StageFx.CastWinter, "sfx_frozenking_frozentwirl_wind" },
            // Roots bursting out, a blob's gurgle, the Gjall's call (named for the horn), Fader's fire breaking out.
            { StageFx.CastRootbind, "sfx_staff_elder_burst" },
            { StageFx.CastMire, "sfx_blob_attack" },
            { StageFx.CastHorn, "sfx_gjall_alerted" },
            { StageFx.CastSurtr, "sfx_fader_firewall_fireburst" },
            { CasterFx.BoltHit, "sfx_stafffrostorbs_cast" },
            // Full charge (user, 2026-10-11: the spell "making that noise when fully charged was cool").
            { CasterFx.ChargeReady, "sfx_stafffrostorbs_shield_spawn" },
        };

        /// <summary>The sound prefab's name, or an empty one for an effect without a sound.</summary>
        public static string For(string effect) => sounds.TryGetValue(effect, out string sound) ? sound : "";
    }
}
