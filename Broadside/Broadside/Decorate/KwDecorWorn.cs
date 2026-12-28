using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ground work that goes with the decorations shown (or placed) of a layout (DECORATE.md, "On the ground" and "Worn
    /// ground"): the pads their big pieces stand on, and dirt worn bare where people work (each scene's working space, and
    /// round each piece) and walk (the trodden paths), soft at its edges and broken up by a noise fixed to the place, so it is
    /// never a rectangle or a stripe and the same on every look. Only on dry open ground. Plain arithmetic.
    /// </summary>
    public static class KwDecorWorn
    {
        private const float Work = 0.8f, WorkFade = 1.5f, Round = 0.6f, RoundFade = 0.9f, Path = 0.95f, PathHalf = 0.35f, PathFade = 0.95f, Moved = 0.01f, Beyond = 4f;

        /// <summary>The map for some of a layout's plans; an empty one with the ground left alone.</summary>
        public static KwGroundMap Map(KwDecorLayout layout, List<KwDecorPlan> plans)
        {
            KwDecorGrid grid = layout.Area.Grid;
            float reach = grid.Half * 1.4143f + Beyond;
            int x0 = Mathf.FloorToInt(grid.Centre.x - reach), z0 = Mathf.FloorToInt(grid.Centre.z - reach), size = Mathf.CeilToInt(2f * reach) + 1;
            KwGroundMap map = new KwGroundMap(x0, z0, size, size);
            if (!layout.GroundWork || plans.Count == 0)
                return map;
            Level(layout, plans, map);
            Wear(layout, plans, map);
            return map;
        }

        // Round the pieces, over the scenes' working spaces, along the paths to them.
        private static void Wear(KwDecorLayout layout, List<KwDecorPlan> plans, KwGroundMap map)
        {
            HashSet<int> groups = new HashSet<int>();
            int density = 0;
            foreach (KwDecorPlan plan in plans)
            {
                (_, density) = (groups.Add(plan.Group), Mathf.Max(density, plan.Level));
                if (!plan.Slot.Pushed && !plan.Kind.Fit.Hangs)
                    Stamp(layout, map, plan.Box, Round, RoundFade);
            }
            foreach (KwPlacedScene scene in layout.Scenes)
            {
                for (int b = 1; groups.Contains(scene.Group) && b < scene.Boxes.Count; b++)
                    Stamp(layout, map, scene.Boxes[b].Grown(-WorkFade / 3f), Work, WorkFade);
            }
            foreach (KwDecorTrail trail in layout.Trails)
            {
                if (trail.Level <= density && (trail.Group < 0 || groups.Contains(trail.Group)))
                    Tread(layout, map, trail.Points);
            }
        }

        /// <summary>
        /// The layout's pads these plans need: one of them stands on it, or was settled beside it (what stood on it itself may
        /// have been taken away, or not be paid for).
        /// </summary>
        public static List<KwDecorPad> Pads(KwDecorLayout layout, List<KwDecorPlan> plans) => layout.Soil.Pads.FindAll(pad => plans.Exists(p => Needs(p, pad)));

        private static bool Needs(KwDecorPlan plan, KwDecorPad pad)
        {
            if (plan.Slot.Pushed || plan.Kind.Fit.Hangs)
                return false;
            return (plan.Group == pad.Group && plan.Box.Overlaps(pad.Box, 0f)) || (plan.Level >= pad.Level && plan.Box.Overlaps(pad.Box, KwDecorPad.Flat + KwDecorPad.Soft));
        }

        private static void Level(KwDecorLayout layout, List<KwDecorPlan> plans, KwGroundMap map)
        {
            KwDecorSoil soil = layout.Soil.With(Pads(layout, plans));
            if (soil.Pads.Count == 0)
                return;
            for (int x = map.X0; x < map.X0 + map.Wide; x++)
            {
                for (int z = map.Z0; z < map.Z0 + map.Deep; z++)
                {
                    if (!soil.Reached(x, z))
                        continue;
                    float y = soil.Point(x, z, KwDecorSoil.All);
                    if (Mathf.Abs(y - soil.Natural(x, z).Y) > Moved)
                        map.Bring(x, z, y);
                }
            }
        }

        // Dirt over a rectangle, fading out past it.
        private static void Stamp(KwDecorLayout layout, KwGroundMap map, KwDecorBox box, float share, float fade)
        {
            float r = Mathf.Sqrt(box.HalfX * box.HalfX + box.HalfZ * box.HalfZ) + fade;
            for (int x = Mathf.CeilToInt(box.Centre.x - r); x <= box.Centre.x + r; x++)
            {
                for (int z = Mathf.CeilToInt(box.Centre.z - r); z <= box.Centre.z + r; z++)
                    Wear(layout, map, x, z, share * Fade(box.Distance(new Vector3(x, 0f, z)), fade));
            }
        }

        // Dirt along a line, half a metre a dab.
        private static void Tread(KwDecorLayout layout, KwGroundMap map, List<Vector3> line)
        {
            const float r = PathHalf + PathFade;
            foreach (Vector3 at in line)
            {
                for (int x = Mathf.CeilToInt(at.x - r); x <= at.x + r; x++)
                {
                    for (int z = Mathf.CeilToInt(at.z - r); z <= at.z + r; z++)
                        Wear(layout, map, x, z, Path * Fade(KwDecorLikes.Flat(new Vector3(x - at.x, 0f, z - at.z)) - PathHalf, PathFade));
                }
            }
        }

        private static float Fade(float away, float over)
        {
            float t = Mathf.Clamp01(away / over);
            return 1f - t * t * (3f - 2f * t);
        }

        private static void Wear(KwDecorLayout layout, KwGroundMap map, int x, int z, float share)
        {
            if (share < KwGroundMap.Least)
                return;
            Vector3 at = new Vector3(x, 0f, z);
            if (layout.Area.Grid.CellOf(at, out int k) && layout.Area.Grid.Cells[k].Kind == KwCellKind.Ground)
                map.Wear(x, z, share * Mathf.Lerp(0.55f, 1.15f, Noise(x, z)));
        }

        /// <summary>A noise fixed to the place, 0 to 1: patches about 3 m across with a finer grain over them.</summary>
        public static float Noise(int x, int z) => 0.65f * Patch(x / 3f, z / 3f) + 0.35f * Hash(x, z);

        private static float Patch(float x, float z)
        {
            int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
            float fx = x - i, fz = z - j;
            (fx, fz) = (fx * fx * (3f - 2f * fx), fz * fz * (3f - 2f * fz));
            return Mathf.Lerp(Mathf.Lerp(Hash(i, j), Hash(i + 1, j), fx), Mathf.Lerp(Hash(i, j + 1), Hash(i + 1, j + 1), fx), fz);
        }

        private static float Hash(int x, int z)
        {
            unchecked
            {
                uint h = (uint)x * 374761393u + (uint)z * 668265263u;
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }
    }
}
