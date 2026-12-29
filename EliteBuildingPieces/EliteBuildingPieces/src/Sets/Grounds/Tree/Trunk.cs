using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A tree's trunk at a height, measured on the tree's own colliders. Trunks lean and bend, metres away from the tree's foot
    /// on some, so it starts from the bark the player aims at and goes through to the far side; from that middle level rays
    /// from eight sides give the true one and how thick it is. A ray that meets a branch is left out with its opposite. Tried on
    /// the game's own tree shapes: beech, birch, oak, fir, pine, swamp tree and Yggdrasil shoot.
    /// </summary>
    public static class Trunk
    {
        private const int Rays = 8, Needed = 6;
        private const float From = 5f, Least = 0.5f, Most = 1.6f;
        private static readonly Collider[] found = new Collider[64];
        private static readonly List<Collider> bark = new List<Collider>();
        private static readonly List<TreeBase> trees = new List<TreeBase>();
        private static readonly float[] wide = new float[Rays], sorted = new float[Rays];
        private static int layers, sight;

        // The layer of the shape that only hides what is behind a tree.
        private static int Sight => sight != 0 ? sight : sight = LayerMask.NameToLayer("viewblock");

        /// <summary>The trees that come this near to a place. The list is used again by the next call.</summary>
        public static List<TreeBase> Touching(Vector3 place, float within)
        {
            if (layers == 0)
                layers = LayerMask.GetMask("Default", "static_solid", "Default_small", "piece_nonsolid");
            trees.Clear();
            int count = Physics.OverlapSphereNonAlloc(place, within, found, layers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                TreeBase tree = found[i].GetComponentInParent<TreeBase>();
                if (tree != null && tree.m_nview.IsValid() && !trees.Contains(tree))
                    trees.Add(tree);
            }
            return trees;
        }

        /// <summary>The trunk behind a point of its bark, seen along a level way.</summary>
        public static bool Behind(TreeBase tree, Vector3 point, Vector3 way, out Vector3 middle, out float radius)
        {
            Gather(tree);
            float back = Nearest(point + way * From, way * -1f);
            Vector3 guess = point + way * (back < From ? (From - back) * 0.5f : 0.25f);
            return Settle(guess, out middle, out radius);
        }

        /// <summary>The trunk round a point inside it.</summary>
        public static bool Round(TreeBase tree, Vector3 inside, out Vector3 middle, out float radius)
        {
            Gather(tree);
            return Settle(inside, out middle, out radius);
        }

        private static void Gather(TreeBase tree)
        {
            bark.Clear();
            foreach (Collider part in tree.GetComponentsInChildren<Collider>())
            {
                if (!part.isTrigger && part.enabled && part.gameObject.layer != Sight)
                    bark.Add(part);
            }
        }

        // Twice: the second time round the middle the first one found.
        private static bool Settle(Vector3 guess, out Vector3 middle, out float radius)
        {
            (middle, radius) = (guess, 0f);
            return Measure(ref middle, ref radius) && Measure(ref middle, ref radius);
        }

        private static float Nearest(Vector3 from, Vector3 way)
        {
            float near = From;
            foreach (Collider part in bark)
            {
                if (part.Raycast(new Ray(from, way), out RaycastHit hit, From) && hit.distance < near)
                    near = hit.distance;
            }
            return near;
        }

        private static bool Measure(ref Vector3 middle, ref float radius)
        {
            int hits = 0;
            for (int i = 0; i < Rays; i++)
            {
                Vector3 way = StoneRing.At(360f / Rays * i, 1f, 0f);
                wide[i] = From - Nearest(middle + way * From, way * -1f);
                if (wide[i] > 0f)
                    sorted[hits++] = wide[i];
            }
            if (hits < Needed)
                return false;
            System.Array.Sort(sorted, 0, hits);
            radius = sorted[hits / 2];
            return Centre(ref middle, radius);
        }

        // Each pair of opposite rays says how far off the middle is along it; two pairs at least, as near as they agree.
        private static bool Centre(ref Vector3 middle, float radius)
        {
            float xx = 0f, xz = 0f, zz = 0f, x = 0f, z = 0f;
            int pairs = 0;
            for (int i = 0; i < Rays / 2; i++)
            {
                float a = wide[i] / radius, b = wide[i + Rays / 2] / radius;
                if (a < Least || a > Most || b < Least || b > Most)
                    continue;
                Vector3 way = StoneRing.At(360f / Rays * i, 1f, 0f);
                float off = (wide[i] - wide[i + Rays / 2]) * 0.5f;
                (xx, xz, zz) = (xx + way.x * way.x, xz + way.x * way.z, zz + way.z * way.z);
                (x, z, pairs) = (x + way.x * off, z + way.z * off, pairs + 1);
            }
            if (pairs < 2)
                return false;
            float whole = xx * zz - xz * xz;
            middle += new Vector3((x * zz - z * xz) / whole, 0f, (z * xx - x * xz) / whole);
            return true;
        }
    }
}
