using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Build
{
    /// <summary>
    /// The outlaws' materials: the game's skin with our clothes painted over it (the player shader's own chest layer),
    /// the game's cloth and weapon materials wearing our pictures, and the trophies' own for the animal heads.
    /// </summary>
    internal static class OutlawPaint
    {
        private static readonly (string name, float value)[] Matt = { ("_Metallic", 0f), ("_Cutoff", 0.5f), ("_BumpScale", 0f), ("_UseGlossmap", 0f), ("_MetalGloss", 0f) };
        private static readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();

        /// <summary>The game's PNG decoder, by name: its module is built against a newer netstandard than net48 may reference.</summary>
        private static readonly MethodInfo? Decoder = Type.GetType("UnityEngine.ImageConversion, UnityEngine.ImageConversionModule")
            ?.GetMethod("LoadImage", new[] { typeof(Texture2D), typeof(byte[]), typeof(bool) });

        /// <summary>Skin, and hair where the body has it, with the outlaw's clothes over the skin.</summary>
        public static Material[] Body(OutlawFile file, string who, Material[] game)
        {
            Material[] mine = game.Select(m => new Material(m)).ToArray();
            mine[0].SetColor("_SkinColor", file.Tint);
            mine[0].SetTexture("_ChestTex", Picture($"ecp_outlaw_{who}_overlay.png"));
            if (mine.Length > 1)
            {
                mine[1].SetColor("_SkinColor", file.Hair);
            }
            return mine;
        }

        public static Material Beard(OutlawFile file, Material game)
        {
            var hair = new Material(game);
            hair.SetColor("_SkinColor", file.Hair);
            return hair;
        }

        public static Material[] Head(string trophy, Material[] game)
        {
            Material[] mine = game.Select(m => new Material(m)).ToArray();
            if (trophy == "TrophyBoar")
            {
                mine[0].color = new Color(1f, 0.86f, 0.72f);
            }
            return mine;
        }

        /// <summary>Clothes: the game's cape cloth, whose holes make the ragged edges.</summary>
        public static Material Clothes(string who) => Ours(GameItem("ArmorFenringChest").GetComponentsInChildren<SkinnedMeshRenderer>(true).First().sharedMaterial, $"ecp_outlaw_{who}_kit_d.png", 0.1f);

        /// <summary>Weapons: the game's club wood.</summary>
        public static Material Held(string item) => Ours(GameItem("Club").GetComponentsInChildren<MeshRenderer>(true).First().sharedMaterial, $"ecp_outlaw_{item}_d.png", 0.12f);

        /// <summary>
        /// An item of the game's by name, out of whichever item database is there: this runs as the network scene wakes,
        /// which may be before the world's own database has.
        /// </summary>
        public static GameObject GameItem(string name)
        {
            IEnumerable<ObjectDB> all = Resources.FindObjectsOfTypeAll<ObjectDB>();
            return all.SelectMany(db => db.m_items).FirstOrDefault(item => item != null && item.name == name)
                ?? throw new InvalidOperationException($"the game has no item {name}");
        }

        private static Material Ours(Material game, string picture, float gloss)
        {
            var mine = new Material(game) { name = picture, mainTexture = Picture(picture), color = Color.white };
            foreach (string map in mine.GetTexturePropertyNames().Where(n => n != "_MainTex"))
            {
                mine.SetTexture(map, null);
            }
            foreach ((string name, float value) in Matt.Append(("_Glossiness", gloss)))
            {
                if (mine.HasProperty(name))
                {
                    mine.SetFloat(name, value);
                }
            }
            return mine;
        }

        private static Texture2D Picture(string file)
        {
            if (pictures.TryGetValue(file, out Texture2D made) && made != null)
            {
                return made;
            }
            using Stream stream = OutlawFile.Open(file);
            using var bytes = new MemoryStream();
            stream.CopyTo(bytes);
            made = new Texture2D(2, 2, TextureFormat.RGBA32, true) { name = file };
            (Decoder ?? throw new InvalidOperationException("the game has no PNG decoder")).Invoke(null, new object[] { made, bytes.ToArray(), false });
            (made.filterMode, made.wrapMode) = (FilterMode.Point, TextureWrapMode.Clamp);
            return pictures[file] = made;
        }
    }
}
