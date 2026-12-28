using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a name board's name is written in, so it reads on every tier's wood (<see cref="KwNameText"/>). The game's sign
    /// writes nearly black: right on the Deep North's pale peach timberwood and kept on a Meadows board, but lost on the
    /// darker woods between, whose names are painted in light inks of their tier's own cast, at least six times as bright as
    /// their wood. The sign's lit text material halves whatever colour it is given, so a light ink wears a copy of it that
    /// does not, made once.
    /// </summary>
    public static class KwNameInk
    {
        private const string Face = "_FaceColor";

        private static readonly Dictionary<string, Color> Inks = new Dictionary<string, Color>
        {
            ["blackforest"] = new Color(0.97f, 0.87f, 0.62f),
            ["swamp"] = new Color(0.87f, 0.86f, 0.74f),
            ["mountains"] = new Color(0.93f, 0.96f, 1f),
            ["plains"] = new Color(0.95f, 0.89f, 0.62f),
            ["mistlands"] = new Color(0.79f, 0.98f, 0.88f),
            ["ashlands"] = new Color(1f, 0.76f, 0.46f),
        };

        private static Material? light;

        /// <summary>The ink of a tier's board; null for the sign's own.</summary>
        public static Color? Of(KwBiomeTier? tier) => tier != null && Inks.TryGetValue(tier.Id, out Color ink) ? ink : (Color?)null;

        /// <summary>A board's texts put in its tier's ink (just made, in the sign's own); nothing for a tier that keeps that.</summary>
        public static void Wear(List<TMP_Text> texts, KwBiomeTier? tier)
        {
            if (!(Of(tier) is Color ink))
                return;
            foreach (TMP_Text text in texts)
            {
                if (Light(text.fontSharedMaterial) is Material material)
                    text.fontSharedMaterial = material;
                text.color = ink;
            }
        }

        private static Material? Light(Material? own)
        {
            if (light != null || own == null || !own.HasProperty(Face))
                return light;
            light = new Material(own) { name = "kw_name_light" };
            light.SetColor(Face, Color.white);
            return light;
        }
    }
}
