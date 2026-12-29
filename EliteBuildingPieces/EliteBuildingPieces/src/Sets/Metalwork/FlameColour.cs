using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// Gives a burning piece the game's own blue or green: the flame colours, glow and lamp of its blue and green torches, the
    /// coals of its blue brazier. Warm is the piece's prefab as it was made. Only this player's picture of it; a dedicated
    /// server draws nothing and does nothing here.
    /// </summary>
    public static class FlameColour
    {
        private const string Glow = "flare", Coals = "Coal", Embers = "Quad", Burning = "_enabled";
        private const string ColdBrazier = "piece_brazierfloor02";
        private static readonly int emission = Shader.PropertyToID("_EmissionColor");

        // The torch of each colour, and the child of it that burns.
        private static readonly Dictionary<Flame, (string Torch, string Fire)> torches = new Dictionary<Flame, (string, string)>
        {
            [Flame.Blue] = ("piece_groundtorch_blue", "_enabled/fx_Torch_Blue"),
            [Flame.Green] = ("piece_groundtorch_green", "_enabled/fx_Torch_Green"),
        };

        // The blue coals' glow turned green: made when first asked for, one for each material.
        private static readonly Dictionary<string, Material> green = new Dictionary<string, Material>();

        public static void Show(GameObject piece, int prefab, Flame flame)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || ZNetScene.instance == null)
                return;
            GameObject own = ZNetScene.instance.GetPrefab(prefab);
            if (own == null)
                return;
            Transform torch = null;
            if (flame != Flame.Warm)
            {
                GameObject from = ZNetScene.instance.GetPrefab(torches[flame].Torch);
                torch = from != null ? from.transform.Find(torches[flame].Fire) : null;
                if (torch == null)
                    return;
            }
            Pairs<ParticleSystem>(piece, own, (to, warm) => Burn(to, warm, torch));
            Pairs<Light>(piece, own, (to, warm) => to.color = torch != null ? torch.parent.GetComponentInChildren<Light>(true).color : warm.color);
            Pairs<MeshRenderer>(piece, own, (to, warm) => Glowing(to, warm, flame));
        }

        // Each part of the piece with the same one of its prefab, which has the same children in the same order.
        private static void Pairs<T>(GameObject piece, GameObject own, Action<T, T> match) where T : Component
        {
            T[] ours = piece.GetComponentsInChildren<T>(true), theirs = own.GetComponentsInChildren<T>(true);
            for (int i = 0; ours.Length == theirs.Length && i < ours.Length; i++)
                match(ours[i], theirs[i]);
        }

        // The game's flame shader reads its two colours from the particles' custom data.
        private static void Burn(ParticleSystem to, ParticleSystem warm, Transform torch)
        {
            bool glow = to.name == Glow;
            if (!glow && !to.customData.enabled)
                return;
            ParticleSystem from = warm;
            Transform cold = torch != null && glow ? torch.Find(Glow) : torch;
            if (torch != null && (cold == null || !cold.TryGetComponent(out from)))
                return;
            if (glow)
            {
                ParticleSystem.MainModule main = to.main;
                main.startColor = from.main.startColor;
                return;
            }
            ParticleSystem.CustomDataModule data = to.customData, colours = from.customData;
            data.SetColor(ParticleSystemCustomData.Custom1, colours.GetColor(ParticleSystemCustomData.Custom1));
            data.SetColor(ParticleSystemCustomData.Custom2, colours.GetColor(ParticleSystemCustomData.Custom2));
            ParticleSystem.ColorOverLifetimeModule life = to.colorOverLifetime;
            life.color = from.colorOverLifetime.color;
        }

        private static void Glowing(MeshRenderer to, MeshRenderer warm, Flame flame)
        {
            bool coal = to.name.StartsWith(Coals, StringComparison.Ordinal);
            if (to.transform.parent == null || to.transform.parent.name != Burning || (!coal && !to.name.StartsWith(Embers, StringComparison.Ordinal)))
                return;
            Material cold = flame == Flame.Warm ? null : Cold(coal ? "_enabled/Coal" : "_enabled/Quad (1)");
            to.sharedMaterial = cold == null ? warm.sharedMaterial : flame == Flame.Blue ? cold : Green(cold);
        }

        private static Material Cold(string child)
        {
            GameObject brazier = ZNetScene.instance.GetPrefab(ColdBrazier);
            Transform part = brazier != null ? brazier.transform.Find(child) : null;
            return part != null && part.TryGetComponent(out MeshRenderer renderer) ? renderer.sharedMaterial : null;
        }

        private static Material Green(Material blue)
        {
            if (green.TryGetValue(blue.name, out Material made) && made != null)
                return made;
            made = new Material(blue) { name = blue.name + "_ebp_green" };
            Color light = blue.GetColor(emission);
            made.SetColor(emission, new Color(light.r * 0.7f, light.b, light.r * 0.5f, light.a));
            return green[blue.name] = made;
        }
    }
}