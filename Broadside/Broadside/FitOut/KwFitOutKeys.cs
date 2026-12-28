using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A piece built from a text or a choice in its ZDO that it reads once as it wakes, told that a fit-out has just written
    /// those values to it (<see cref="KwFitOutKeys.Give"/>): it reads them again and builds itself from them.
    /// </summary>
    public interface IKwFitted
    {
        void Fitted();
    }

    /// <summary>
    /// Which of a rider's saved values a fit-out keeps: only those named here, each a look or a setting (a sign's words, a
    /// crate's marks, a lantern's post, a hammock's shape, an armour stand's pose, a cannon's lay, a flag's cloth). Everything
    /// else stays with the piece it was read from: what a chest or a stand holds, what a cannon is loaded with, who owns a bed,
    /// who works a winch, health, fuel, wards' and beds' owners. A new piece with a look of its own adds its key to
    /// <see cref="Names"/> (a string, an int or a float), and is an <see cref="IKwFitted"/> when it reads it only as it wakes.
    /// </summary>
    public static class KwFitOutKeys
    {
        private const string Text = "text", Pose = "pose";

        /// <summary>The longest text kept for one value (a flag's or a hammock's shape is far under it).</summary>
        public const int Longest = 512;

        /// <summary>The keys, as the ZDO has them.</summary>
        public static readonly string[] Names =
        {
            Text, Pose, KwHammockSpec.Key, KwCrateCoat.SeedName, KwDockLanternSpec.Key, "bs_arm_yaw", "bs_arm_pitch", "bs_arm_untied", KwFlagSpec.Key, KwDockWood.Key,
        };

        private static readonly int TextHash = Text.GetStableHashCode(), PoseHash = Pose.GetStableHashCode(), HammockHash = KwHammockSpec.Key.GetStableHashCode();

        /// <summary>The values of a rider's ZDO a fit-out keeps.</summary>
        public static List<KwBpValue> Read(ZDO zdo)
        {
            List<KwBpValue> values = new List<KwBpValue>();
            foreach (string name in Names)
            {
                int hash = name.GetStableHashCode();
                if (zdo.GetString(hash, out string text) && text.Length > 0 && text.Length <= Longest)
                    values.Add(new KwBpValue(hash, text));
                else if (zdo.GetInt(hash, out int number))
                    values.Add(new KwBpValue(hash, number));
                else if (zdo.GetFloat(hash, out float real) && !float.IsNaN(real) && !float.IsInfinity(real))
                    values.Add(new KwBpValue(hash, real));
            }
            return values;
        }

        /// <summary>Whether a fit-out may hand a piece this value (a file is anyone's: only the keys named here, of a sane length).</summary>
        public static bool Kept(KwBpValue value)
        {
            foreach (string name in Names)
            {
                if (name.GetStableHashCode() == value.Hash)
                    return !(value.Value is string text) || text.Length <= Longest;
            }
            return false;
        }

        /// <summary>
        /// A piece just placed on this game given its fit-out's values, in the frame it was placed: a sign's words the game's own
        /// way (this player their author), a hammock and an armour stand through what they build from them, any other in its ZDO.
        /// </summary>
        public static void Give(GameObject piece, List<KwBpValue> values)
        {
            ZDO? zdo = piece.GetComponent<ZNetView>()?.GetZDO();
            if (zdo == null)
                return;
            foreach (KwBpValue value in values)
            {
                if (Kept(value) && !Handed(piece, value))
                    Set(zdo, value);
            }
            foreach (IKwFitted fitted in piece.GetComponents<IKwFitted>())
                fitted.Fitted();
        }

        // The values a piece takes through its own way of being given them; false for one its ZDO just holds.
        private static bool Handed(GameObject piece, KwBpValue value)
        {
            if (value.Hash == TextHash)
            {
                if (value.Value is string words && piece.TryGetComponent(out Sign sign))
                    sign.SetText(words.Length > sign.m_characterLimit ? words.Substring(0, sign.m_characterLimit) : words);
                return true;
            }
            if (value.Hash == PoseHash)
            {
                if (value.Value is int pose && piece.TryGetComponent(out ArmorStand stand) && pose >= 0 && pose < stand.m_poseCount)
                    stand.RPC_SetPose(0L, pose);
                return true;
            }
            if (value.Hash != HammockHash)
                return false;
            if (value.Value is string shape && KwHammockSpec.TryParse(shape, out KwHammockSpec spec))
                KwHammock.Take(piece, spec);
            return true;
        }

        private static void Set(ZDO zdo, KwBpValue value)
        {
            if (value.Value is string text)
                zdo.Set(value.Hash, text);
            else if (value.Value is int number)
                zdo.Set(value.Hash, number);
            else if (value.Value is float real)
                zdo.Set(value.Hash, real);
        }
    }
}
