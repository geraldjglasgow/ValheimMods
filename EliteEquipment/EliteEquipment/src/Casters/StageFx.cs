using System.Collections.Generic;
using LocalEffects;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// The effects of the stage spells (features/casters.md, "Spells for every stage"), from the bundle
    /// <c>ee_casterfx_stages</c>: their names, and their releases drawn on this machine (from <see cref="SpellFx.Draw"/>, for
    /// <see cref="CasterFx"/>'s message). A chant's, the Hymn's and Renewal's roll out over the ground at the caster's feet;
    /// Valkyrie's Grace closes its wings round the friend and opens them again as it saves them; Renewal's lights stay on
    /// each friend while they heal (<see cref="StageStay"/>); the lash runs from the wand's tip as this machine sees it to
    /// where it was aimed; the thunder falls where it was aimed; the storm goes with its caster until it is over
    /// (<see cref="WinterOver"/>); Rootbind's roots stay round each one held, as big as they are; the mire lies where it was
    /// aimed for its time; the horn's stars turn over the head of each one stunned.
    /// </summary>
    public static class StageFx
    {
        public const string ChargeBark = "ee_fx_charge_bark";
        public const string ChargePurity = "ee_fx_charge_purity";
        public const string ChargeGrace = "ee_fx_charge_grace";
        public const string ChargeAsh = "ee_fx_charge_ash";
        public const string ChargeHymn = "ee_fx_charge_hymn";
        public const string ChargeRenewal = "ee_fx_charge_renewal";
        public const string ChargeLash = "ee_fx_charge_lash";
        public const string ChargeThunder = "ee_fx_charge_thunder";
        public const string ChargeWinter = "ee_fx_charge_winter";
        public const string CastBark = "ee_fx_cast_bark";
        public const string CastPurity = "ee_fx_cast_purity";
        public const string CastGrace = "ee_fx_cast_grace";
        public const string GraceSave = "ee_fx_grace_save";
        public const string CastAsh = "ee_fx_cast_ash";
        public const string CastHymn = "ee_fx_cast_hymn";
        public const string CastRenewal = "ee_fx_cast_renewal";
        public const string RenewalOn = "ee_fx_renewal_on";
        public const string CastLash = "ee_fx_cast_lash";
        public const string LashHit = "ee_fx_lash_hit";
        public const string CastThunder = "ee_fx_cast_thunder";
        public const string CastWinter = "ee_fx_cast_winter";
        public const string Page = "ee_fx_page";
        public const string ChargeRootbind = "ee_fx_charge_rootbind";
        public const string ChargeMire = "ee_fx_charge_mire";
        public const string ChargeHorn = "ee_fx_charge_horn";
        public const string ChargeSurtr = "ee_fx_charge_surtr";
        public const string CastRootbind = "ee_fx_cast_rootbind";
        public const string RootbindOn = "ee_fx_rootbind_on";
        public const string CastMire = "ee_fx_cast_mire";
        public const string CastHorn = "ee_fx_cast_horn";
        public const string HornHit = "ee_fx_horn_hit";
        public const string CastSurtr = "ee_fx_cast_surtr";

        /// <summary>Not an effect: the message that a caster's storm ended before its time.</summary>
        public const string WinterOver = "winter_over";

        // The body the roots round an enemy were made for, and the most they grow for a bigger one.
        private const float RootsMadeFor = 0.5f;
        private const float RootsMost = 3f;

        private static readonly HashSet<string> rings = new HashSet<string> { CastBark, CastPurity, CastAsh, CastHymn, CastRenewal };
        private static readonly HashSet<string> shots = new HashSet<string> { LashHit, CastThunder, CastRootbind, CastHorn, CastSurtr };

        /// <summary>A charge drawn on the ground under the caster, not at the wand's tip.</summary>
        public static bool AtFeet(string effect) =>
            effect == ChargeBark || effect == ChargeAsh || effect == ChargeHymn || effect == ChargeWinter;

        /// <summary>True when the effect is one of these; <paramref name="shared"/> is then the effect to draw the shared way, or null.</summary>
        public static bool Draw(string effect, Vector3 at, Character character, out string shared)
        {
            shared = null;
            if (rings.Contains(effect))
                shared = Ground(effect, at, character);
            else if (shots.Contains(effect))
                Once(effect, at, null);
            else if (effect == CastLash)
                Whip(at, character);
            else if (effect == CastGrace || effect == GraceSave)
                Once(effect, at, character != null ? character.transform : null);
            else if (effect == HornHit)
                Crown(effect, at, character);
            else
                return Lasting(effect, at, character);
            return true;
        }

        /// <summary>The effects that stay for a time; false for any other.</summary>
        private static bool Lasting(string effect, Vector3 at, Character character)
        {
            if (effect == RenewalOn)
                Stay(effect, character, Renewal.Seconds);
            else if (effect == CastWinter)
                Stay(effect, character, Winter.Seconds);
            else if (effect == WinterOver)
                StageStay.On(character, CastWinter)?.End();
            else if (effect == RootbindOn)
                Stay(effect, character, Rootbind.Seconds, character != null ? Mathf.Clamp(character.GetRadius() / RootsMadeFor, 1f, RootsMost) : 1f);
            else if (effect == CastMire)
                Lie(effect, at, Mire.Seconds);
            else
                return false;
            return true;
        }

        /// <summary>One shot over a character's head, going with them.</summary>
        private static void Crown(string effect, Vector3 at, Character on)
        {
            if (on != null)
                LocalEffect.Attach(CasterFx.Prepared(effect), on.transform, on.GetTopPoint(), endless: false);
        }

        /// <summary>A looping effect on the ground for these seconds.</summary>
        private static void Lie(string effect, Vector3 at, float seconds)
        {
            GameObject copy = LocalEffect.Attach(CasterFx.Prepared(effect), null, at, endless: true);
            if (copy == null)
                return;
            StageStay.Begin(copy, effect).Keep(seconds);
            ReleaseDraws.Sound(effect, at);
        }

        private static string Ground(string effect, Vector3 at, Character caster)
        {
            GameObject prefab = CasterFx.Prepared(effect);
            if (prefab == null)
                return CasterFx.Chant;
            SpellFx.Ground(prefab, at, caster);
            ReleaseDraws.Sound(effect, at);
            return null;
        }

        /// <summary>One shot at a spot, or on a character, going with them.</summary>
        private static GameObject Once(string effect, Vector3 at, Transform on)
        {
            Vector3 place = on != null ? on.position : at;
            ReleaseDraws.Sound(effect, place);
            return LocalEffect.Attach(CasterFx.Prepared(effect), on, place, endless: false);
        }

        /// <summary>The lash from the wand's tip in the caster's hand on this machine toward its far end.</summary>
        private static void Whip(Vector3 end, Character caster)
        {
            Transform tip = TipSpawn.Tip(caster as Player);
            Vector3 from = tip != null ? tip.position : caster != null ? caster.GetCenterPoint() : end;
            GameObject copy = Once(CastLash, from, null);
            if (copy != null && (end - from).sqrMagnitude > 0.01f)
                copy.transform.rotation = Quaternion.LookRotation(end - from);
        }

        /// <summary>A looping effect on a character for these seconds; one already on them lasts longer instead.</summary>
        private static void Stay(string effect, Character on, float seconds, float size = 1f)
        {
            if (on == null)
                return;
            StageStay stay = StageStay.On(on, effect);
            if (stay == null)
            {
                GameObject copy = LocalEffect.AttachScaled(CasterFx.Prepared(effect), on.transform, on.transform.position, endless: true, size);
                if (copy == null)
                    return;
                stay = StageStay.Begin(copy, effect);
                ReleaseDraws.Sound(effect, on.transform.position);
            }
            stay.Keep(seconds);
        }
    }
}
