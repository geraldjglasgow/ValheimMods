using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ground a layout stands on (DECORATE.md, "On the ground"): the game's own terrain (a point a metre, flat between
    /// them as its collision mesh is), or a floor's top where one is read, with the pads levelled for the layout's big pieces
    /// (<see cref="KwDecorPad"/>). A pad moves no point more than about half a metre (55 cm), never brings dry ground down to the water,
    /// and leaves alone every point beside a floor, a building, a rock, the water, a zone kept clear or the area's outside:
    /// where it would have to move one of those by more than 12 cm it is refused. Two pads whose flats meet share a height;
    /// one that would upset a piece already settled is refused. Plain arithmetic but the terrain's points
    /// (<see cref="KwDecorWorld.Vertex"/>).
    /// </summary>
    public sealed class KwDecorSoil
    {
        /// <summary>The most any point of the ground is moved, metres.</summary>
        public const float Most = 0.55f;

        /// <summary>Every density: the ground with every pad made.</summary>
        public const int All = 99;

        private const float HeldMost = 0.12f, Upset = 0.012f, OverSea = 0.05f, Beside = 0.75f, Deeper = 2.5f, Apart = 0.8f;
        private static readonly List<Vector3> looks = new List<Vector3>();
        private readonly KwDecorGrid grid;
        private readonly float sea;
        private readonly Dictionary<long, (float Y, bool Held)> points = new Dictionary<long, (float, bool)>();

        /// <param name="grid">The area read.</param>
        /// <param name="worked">Whether the ground may be levelled; where not, big pieces are let deeper into it.</param>
        public KwDecorSoil(KwDecorGrid grid, bool worked)
        {
            (this.grid, Sinks) = (grid, worked ? 1f : Deeper);
            sea = float.MinValue;
            for (int k = 0; k < grid.Cells.Length && sea == float.MinValue; k++)
            {
                if (grid.Cells[k].Kind == KwCellKind.Water)
                    sea = grid.Cells[k].Y + grid.Cells[k].Depth;
            }
        }

        // The same ground with other pads: its points shared.
        private KwDecorSoil(KwDecorSoil soil, List<KwDecorPad> pads)
        {
            (grid, sea, points, Sinks) = (soil.grid, soil.sea, soil.points, soil.Sinks);
            Pads.AddRange(pads);
        }

        /// <summary>How many times as deep as on worked ground a big rigid piece may be let in at its uphill side.</summary>
        public float Sinks { get; }

        public List<KwDecorPad> Pads { get; } = new List<KwDecorPad>();

        /// <summary>The same ground with only these pads.</summary>
        public KwDecorSoil With(List<KwDecorPad> pads) => new KwDecorSoil(this, pads);

        /// <summary>Whether a pad moves a terrain point at all.</summary>
        public bool Reached(int x, int z) => Pads.Exists(p => p.Reaches(new Vector3(x, 0f, z), 0f));

        /// <summary>The surface under a point with the pads shown at a density.</summary>
        public float Height(Vector3 at, int level)
        {
            if (grid.CellOf(at, out int k) && grid.Cells[k].Kind == KwCellKind.Deck)
                return grid.Cells[k].Y;
            int x = Mathf.FloorToInt(at.x), z = Mathf.FloorToInt(at.z);
            float fx = at.x - x, fz = at.z - z, a = Point(x + 1, z, level), b = Point(x, z + 1, level);
            // the game's two triangles a square: split from its +x corner to its +z corner
            if (fx + fz <= 1f)
            {
                float near = Point(x, z, level);
                return near + fx * (a - near) + fz * (b - near);
            }
            float far = Point(x + 1, z + 1, level);
            return far + (1f - fx) * (b - far) + (1f - fz) * (a - far);
        }

        /// <summary>A terrain point as it lies, and whether it is left alone.</summary>
        public (float Y, bool Held) Natural(int x, int z)
        {
            long key = ((long)x << 32) ^ (uint)z;
            if (!points.TryGetValue(key, out (float, bool) point))
                points[key] = point = Read(new Vector3(x, 0f, z), x, z);
            return point;
        }

        private (float, bool) Read(Vector3 at, int x, int z)
        {
            float? y = KwDecorWorld.Vertex(x, z);
            bool held = y == null || !Free(at);
            foreach (Vector3 way in new[] { grid.Right, grid.Forward })
                held = held || !Free(at + way * Beside) || !Free(at - way * Beside);
            return (y ?? (grid.CellOf(at, out int k) ? grid.Cells[k].Y : grid.Centre.y), held);
        }

        // Dry open ground read in the area, not kept clear.
        private bool Free(Vector3 at) => grid.CellOf(at, out int k) && grid.Cells[k].Kind == KwCellKind.Ground && !grid.Cells[k].Has(KwCellMark.Clear);

        /// <summary>A terrain point with the pads shown at a density.</summary>
        public float Point(int x, int z, int level)
        {
            (float y, bool held) = Natural(x, z);
            return held ? y : Wanted(x, z, y, level);
        }

        // Where the pads would have a point: on one's flat its height, between two easing pads their mix, each counted less
        // the nearer the other's flat is, so a flat stays flat beside another pad.
        private float Wanted(int x, int z, float natural, int level)
        {
            Vector3 at = new Vector3(x, 0f, z);
            (float sum, float total, float most) = (0f, 0f, 0f);
            foreach (KwDecorPad pad in Pads)
            {
                float weight = pad.Level <= level ? pad.Weight(at) : 0f;
                if (weight <= 0f)
                    continue;
                most = Mathf.Max(most, weight);
                float share = weight * Others(pad, at, level);
                (sum, total) = (sum + share * pad.Y, total + share);
            }
            return total > 1e-5f ? Mathf.Lerp(natural, sum / total, most) : natural;
        }

        private float Others(KwDecorPad pad, Vector3 at, int level)
        {
            float left = 1f;
            foreach (KwDecorPad other in Pads)
            {
                if (other != pad && other.Level <= level && Mathf.Abs(other.Y - pad.Y) > 0.005f)
                    left *= 1f - other.Weight(at);
            }
            return left;
        }

        /// <summary>
        /// The ground levelled under a footprint for a density, at the middle of the heights under it (or the height of the pads
        /// its flat meets); false, and nothing changed, where that is refused.
        /// </summary>
        public bool Level(KwDecorBox box, int level, int group, IEnumerable<KwDecorPlan> standing)
        {
            float? y = null;
            foreach (KwDecorPad pad in Pads)
            {
                if (!pad.Meets(box))
                    continue;
                if (y != null && Mathf.Abs(y.Value - pad.Y) > 0.01f)
                    return false;
                y = pad.Y;
            }
            KwDecorPad made = new KwDecorPad(box, y ?? Middle(box, level), level, group);
            Pads.Add(made);
            if (Holds(made, level) && !Upsets(made, standing) && KwDecorWorld.MayChange(box))
                return true;
            Pads.Remove(made);
            return false;
        }

        // Halfway between the lowest and highest ground under a footprint.
        private float Middle(KwDecorBox box, int level)
        {
            (float low, float high) = (float.MaxValue, float.MinValue);
            for (int i = -2; i <= 2; i++)
            {
                for (int j = -2; j <= 2; j++)
                {
                    float y = Height(box.Centre + box.Right * (box.HalfX * i / 2f) + box.Forward * (box.HalfZ * j / 2f), level);
                    (low, high) = (Mathf.Min(low, y), Mathf.Max(high, y));
                }
            }
            return (low + high) / 2f;
        }

        // No point it reaches moved too far, none left alone that would have to move, none brought down to the water.
        private bool Holds(KwDecorPad pad, int level)
        {
            float reach = Mathf.Sqrt(pad.Box.HalfX * pad.Box.HalfX + pad.Box.HalfZ * pad.Box.HalfZ) + KwDecorPad.Flat + KwDecorPad.Soft;
            Vector3 c = pad.Box.Centre;
            for (int x = Mathf.CeilToInt(c.x - reach); x <= c.x + reach; x++)
            {
                for (int z = Mathf.CeilToInt(c.z - reach); z <= c.z + reach; z++)
                {
                    if (pad.Weight(new Vector3(x, 0f, z)) <= 0f)
                        continue;
                    (float y, bool held) = Natural(x, z);
                    float wanted = Wanted(x, z, y, level);
                    if (Mathf.Abs(wanted - y) > (held ? HeldMost : Most) || (wanted < y && wanted < sea + OverSea))
                        return false;
                }
            }
            return true;
        }

        // A piece already settled whose ground this last pad would move.
        private bool Upsets(KwDecorPad pad, IEnumerable<KwDecorPlan> standing)
        {
            foreach (KwDecorPlan plan in standing)
            {
                if (pad.Box.Overlaps(plan.Box, KwDecorPad.Flat + KwDecorPad.Soft + 1f) && !Same(plan.Box, Mathf.Max(plan.Level, pad.Level), pad))
                    return true;
            }
            return false;
        }

        private bool Same(KwDecorBox box, int level, KwDecorPad without)
        {
            foreach (Vector3 at in Looks(box))
            {
                float with = Height(at, level);
                Pads.Remove(without);
                float before = Height(at, level);
                Pads.Add(without);
                if (Mathf.Abs(with - before) > Upset)
                    return false;
            }
            return true;
        }

        /// <summary>Whether another set of pads leaves the ground under a footprint as it is now.</summary>
        public bool Same(KwDecorSoil other, KwDecorBox box, int level)
        {
            foreach (Vector3 at in Looks(box))
            {
                if (Mathf.Abs(Height(at, level) - other.Height(at, level)) > Upset)
                    return false;
            }
            return true;
        }

        // Places over a footprint, its corners among them, no more than 80 cm apart (the ground has a point a metre).
        private static List<Vector3> Looks(KwDecorBox box)
        {
            looks.Clear();
            int across = Mathf.Max(1, Mathf.CeilToInt(2f * box.HalfX / Apart)), along = Mathf.Max(1, Mathf.CeilToInt(2f * box.HalfZ / Apart));
            Vector3 corner = box.Corner(0), stepX = box.Right * (2f * box.HalfX / across), stepZ = box.Forward * (2f * box.HalfZ / along);
            for (int i = 0; i <= across; i++)
            {
                for (int j = 0; j <= along; j++)
                    looks.Add(corner + stepX * i + stepZ * j);
            }
            return looks;
        }

        /// <summary>Whether the pads of later densities leave the ground under a footprint as it is at this one.</summary>
        public bool Steady(KwDecorBox box, int level)
        {
            foreach (Vector3 at in Looks(box))
            {
                if (Mathf.Abs(Height(at, level) - Height(at, All)) > Upset)
                    return false;
            }
            return true;
        }
    }
}
