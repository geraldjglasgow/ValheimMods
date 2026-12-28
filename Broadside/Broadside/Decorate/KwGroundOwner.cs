using HarmonyLib;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The Auto-decorate tool's ground work on the game's own terrain (DECORATE.md, "Multiplayer"): every terrain compiler (the
    /// networked object that keeps a zone's changed ground) answers one more call, <see cref="Call"/>, on its owner, as it
    /// answers the hoe's (<c>TerrainComp.RPC_ApplyOperation</c>): the points are changed in its own height and paint values
    /// the way the game's level and paint tools change them, saved to its ZDO once and the ground rebuilt, so every peer
    /// loads the same ground from the ZDO as after the hoe, and a world without the mod keeps it. A point is worked only
    /// within a metre of where the asking game saw it; paved and cultivated ground keeps its paint. Putting back gives a
    /// point its former values only where the work still shows as it was made. Nothing else is saved.
    /// </summary>
    [HarmonyPatch(typeof(TerrainComp), nameof(TerrainComp.Awake))]
    public static class KwGroundOwner
    {
        public const string Call = "BS_dock_ground";
        private const float MostMoved = 1f, Alike = 0.05f, Kept = 0.3f, Deepest = 8f;

        [HarmonyPostfix]
        private static void Postfix(TerrainComp __instance)
        {
            if (__instance.m_initialized && __instance.m_nview != null && __instance.m_nview.IsValid())
                __instance.m_nview.Register<ZPackage>(Call, (sender, package) => Guard.Run("Broadside ground work", () => Take(__instance, package)));
        }

        private static void Take(TerrainComp comp, ZPackage package)
        {
            if (!comp.m_nview.IsOwner() || comp.m_hmap == null)
                return;
            // a change still waiting to be built would be read as not yet made, and made twice
            if (comp.m_hmap.m_doLateUpdate != 0)
                comp.m_hmap.Regenerate();
            int kind = package.ReadInt();
            (Vector3 middle, float reach, int count) = (package.ReadVector3(), package.ReadSingle(), package.ReadInt());
            bool changed = false;
            for (int n = 0; n < count; n++)
                changed |= kind == KwGroundEdit.Back ? Back(comp, KwGroundEdit.ReadWas(package)) : Work(comp, KwGroundEdit.ReadPoint(package));
            if (changed)
                Settle(comp, middle, reach);
        }

        // As the game after one of its own operations: counted (so every peer regrows the grass just there), saved, rebuilt.
        private static void Settle(TerrainComp comp, Vector3 middle, float reach)
        {
            comp.m_operations++;
            (comp.m_lastOpPoint, comp.m_lastOpRadius) = (middle, reach);
            comp.Save();
            comp.m_hmap.Poke(1);
            if (ClutterSystem.instance != null)
                ClutterSystem.instance.ResetGrass(middle, reach);
        }

        private static bool Work(TerrainComp comp, KwGroundPoint point)
        {
            if (point.Index < 0 || point.Index >= comp.m_levelDelta.Length)
                return false;
            bool moved = !float.IsNaN(point.Height) && Move(comp, point.Index, point.Height);
            return (point.Dirt > 0f && Wear(comp, point.Index, point.Dirt)) || moved;
        }

        // The game's own levelling of a point (TerrainComp.LevelTerrain).
        private static bool Move(TerrainComp comp, int i, float height)
        {
            float by = height - Now(comp, i);
            if (Mathf.Abs(by) > MostMoved)
                return false;
            comp.m_levelDelta[i] = Mathf.Clamp(comp.m_levelDelta[i] + by + comp.m_smoothDelta[i], -Deepest, Deepest);
            comp.m_smoothDelta[i] = 0f;
            comp.m_modifiedHeight[i] = true;
            return true;
        }

        // More of the game's dirt, never less; paved and cultivated ground left as it is (in the Deep North green is snow, trodden off).
        private static bool Wear(TerrainComp comp, int i, float dirt)
        {
            Color paint = Paint(comp, i);
            bool snow = comp.m_hmap.GetBiome(comp.transform.position) == Heightmap.Biome.DeepNorth;
            if (paint.b > Kept || (!snow && paint.g > Kept) || paint.r >= dirt)
                return false;
            (paint.r, paint.g) = (dirt, Mathf.Min(paint.g, 1f - dirt));
            (comp.m_paintMask[i], comp.m_modifiedPaint[i], comp.m_snowSettled[i]) = (paint, true, false);
            return true;
        }

        private static bool Back(TerrainComp comp, KwGroundWas was)
        {
            int i = was.Made.Index;
            if (i < 0 || i >= comp.m_levelDelta.Length)
                return false;
            bool moved = !float.IsNaN(was.Made.Height) && Mathf.Abs(Now(comp, i) - was.Made.Height) <= Alike;
            if (moved)
                (comp.m_modifiedHeight[i], comp.m_levelDelta[i], comp.m_smoothDelta[i]) = (was.Moved, was.Level, was.Smooth);
            bool worn = was.Made.Dirt > 0f && comp.m_modifiedPaint[i] && Mathf.Abs(comp.m_paintMask[i].r - was.Made.Dirt) <= Alike;
            if (worn)
                (comp.m_modifiedPaint[i], comp.m_paintMask[i]) = (was.Painted, was.Paint);
            return moved || worn;
        }

        /// <summary>A point's height as the ground is built now, world metres.</summary>
        public static float Now(TerrainComp comp, int i) => comp.m_hmap.GetHeight(i % comp.m_pitch, i / comp.m_pitch) + comp.transform.position.y;

        /// <summary>A point's paint now.</summary>
        public static Color Paint(TerrainComp comp, int i) =>
            comp.m_modifiedPaint[i] ? comp.m_paintMask[i] : comp.m_hmap.GetPaintMask(i % comp.m_pitch, i / comp.m_pitch);
    }
}
