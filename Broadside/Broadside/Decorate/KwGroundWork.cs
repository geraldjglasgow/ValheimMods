using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A layout's ground work asked of the terrain (DECORATE.md, "Placing"), on the placing player's game: the map's points
    /// sorted by the zone whose compiler keeps them (a point on a zone's side by both, so no seam opens), those in a ward he
    /// may not build in or a no-build place left out, each compiler asked once (made first where a zone has none, as the hoe
    /// makes it) and what it held before kept, so the undo can ask for it back (<see cref="Back"/>).
    /// </summary>
    public sealed class KwGroundWork
    {
        private readonly List<(Vector3 Zone, List<KwGroundWas> Points)> was = new List<(Vector3, List<KwGroundWas>)>();
        private readonly Vector3 middle;
        private readonly float reach;

        private KwGroundWork(Vector3 middle, float reach)
        {
            (this.middle, this.reach) = (middle, reach);
        }

        /// <summary>How many points were brought to another height.</summary>
        public int Levelled { get; private set; }

        /// <summary>The map's work sent; null when it has none that may be done.</summary>
        public static KwGroundWork? Send(KwGroundMap map, Vector3 middle, float reach)
        {
            KwGroundWork work = new KwGroundWork(middle, reach);
            List<(int X, int Z)> points = new List<(int, int)>();
            foreach ((int x, int z) in map.Points())
            {
                Vector3 at = new Vector3(x, middle.y, z);
                if (!Location.IsInsideNoBuildLocation(at) && PrivateArea.CheckAccess(at, 0f, false, false))
                    points.Add((x, z));
            }
            List<Heightmap> zones = new List<Heightmap>();
            Heightmap.FindHeightmap(middle, reach, zones);
            foreach (Heightmap zone in zones)
                work.Send(zone, map, points);
            return work.was.Count > 0 ? work : null;
        }

        private void Send(Heightmap zone, KwGroundMap map, List<(int X, int Z)> points)
        {
            List<KwGroundPoint> mine = Mine(zone, map, points);
            if (mine.Count == 0 || zone.IsDistantLod || !Mathf.Approximately(zone.m_scale, 1f))
                return;
            TerrainComp comp = zone.GetAndCreateTerrainCompiler();
            if (comp == null || !comp.m_initialized || !comp.m_nview.IsValid())
                return;
            List<KwGroundWas> before = mine.ConvertAll(p => new KwGroundWas(p, comp.m_modifiedHeight[p.Index], comp.m_levelDelta[p.Index],
                comp.m_smoothDelta[p.Index], comp.m_modifiedPaint[p.Index], KwGroundOwner.Paint(comp, p.Index)));
            was.Add((zone.transform.position, before));
            Levelled += mine.FindAll(p => !float.IsNaN(p.Height)).Count;
            Ask(comp, KwGroundEdit.Write(mine, middle, reach));
        }

        // The points on a zone, its sides' included, by their number there.
        private static List<KwGroundPoint> Mine(Heightmap zone, KwGroundMap map, List<(int X, int Z)> points)
        {
            List<KwGroundPoint> mine = new List<KwGroundPoint>();
            Vector3 corner = zone.transform.position - new Vector3(zone.m_width / 2, 0f, zone.m_width / 2);
            int x0 = Mathf.RoundToInt(corner.x), z0 = Mathf.RoundToInt(corner.z);
            foreach ((int x, int z) in points)
            {
                if (x >= x0 && z >= z0 && x <= x0 + zone.m_width && z <= z0 + zone.m_width)
                    mine.Add(new KwGroundPoint((z - z0) * (zone.m_width + 1) + x - x0, map.Height(x, z) ?? float.NaN, map.Dirt(x, z)));
            }
            return mine;
        }

        // To the compiler's owner; one nobody owns is claimed first (the game would tell everybody and nobody would do it).
        private static void Ask(TerrainComp comp, ZPackage package)
        {
            if (!comp.m_nview.HasOwner())
                comp.m_nview.ClaimOwnership();
            comp.m_nview.InvokeRPC(KwGroundOwner.Call, package);
        }

        /// <summary>
        /// Every point asked back as it was, where the work still shows; with the heights kept, only the dirt. Zones not loaded
        /// here now are left. False when nothing could be asked.
        /// </summary>
        public bool Back(bool keepHeights)
        {
            bool asked = false;
            foreach ((Vector3 zone, List<KwGroundWas> points) in was)
            {
                TerrainComp comp = TerrainComp.FindTerrainCompiler(zone);
                List<KwGroundWas> back = keepHeights ? points.ConvertAll(Flat).FindAll(p => p.Made.Dirt > 0f) : points;
                if (comp == null || !comp.m_initialized || !comp.m_nview.IsValid() || back.Count == 0)
                    continue;
                Ask(comp, KwGroundEdit.Write(back, middle, reach));
                asked = true;
            }
            return asked;
        }

        private static KwGroundWas Flat(KwGroundWas p) =>
            new KwGroundWas(new KwGroundPoint(p.Made.Index, float.NaN, p.Made.Dirt), p.Moved, p.Level, p.Smooth, p.Painted, p.Paint);

        /// <summary>The levelled points in the world, for what stands on them.</summary>
        public List<Vector3> LevelledPoints()
        {
            List<Vector3> found = new List<Vector3>();
            foreach ((Vector3 zone, List<KwGroundWas> points) in was)
            {
                Heightmap map = Heightmap.FindHeightmap(zone);
                int pitch = map != null ? map.m_width + 1 : 65, half = pitch / 2;
                foreach (KwGroundWas p in points)
                {
                    if (!float.IsNaN(p.Made.Height))
                        found.Add(new Vector3(zone.x - half + p.Made.Index % pitch, p.Made.Height, zone.z - half + p.Made.Index / pitch));
                }
            }
            return found;
        }
    }
}
