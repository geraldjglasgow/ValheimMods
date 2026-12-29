using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The ashwood doors, small sister and big brother of the game's own: a black arch, studded black borders round grey
    /// boards, and bare branches spread under the arch. In the game's door material, so all three are one family. The
    /// corners over the arch are boarded, so a door fills a wall's place. Two leaves share one arch, half each.
    /// </summary>
    public static class ArchDoor
    {
        private const float Jamb = 0.18f, Deep = 0.28f, Border = 0.11f, Thick = 0.13f;

        private static readonly Look look = Look.Of("ashwood_door", "ashwood_door_mat", "ashwood_door_worn_mat");
        private static readonly Swatch black = new Swatch(look, Rect.MinMaxRect(0.45f, 0.02f, 0.77f, 0.98f), true, 2.6f, 0.9f);
        private static readonly Swatch grey = new Swatch(look, Rect.MinMaxRect(0.02f, 0.02f, 0.41f, 0.98f), true, 2.6f, 1.1f);
        private static readonly Swatch metal = new Swatch(look, Rect.MinMaxRect(0.88f, 0.06f, 0.96f, 0.2f), true, 0.5f, 0.5f);

        public static void Build(Shape s, Timber t, DoorPlan plan)
        {
            // The small door's arch is flat, so one can walk under its middle; the tall one's is the game's.
            float spring = plan.Head - (plan.Head > 1.5f ? 1.15f : 0.62f), inside = plan.Half - Jamb;
            Outline arch = Outline.Arch(plan.Half, DoorPlan.Foot, spring, plan.Head, 10);
            OutlineWork.Rim(s, arch, Jamb, Deep, black, 0.03f, true);
            OutlineWork.Around(s, arch.Inset(Jamb * 0.4f), plan.Half, DoorPlan.Foot, plan.Head - Joinery.Short, plan.Pair ? 12 : 6, 0.17f, grey, false);
            plan.Solid(s, inside, plan.Head - Jamb, Deep);
            // Moving the sides in moves the foot up as well: started that much lower, the leaf ends a finger over the ground.
            Outline opening = Outline.Arch(plan.Half, DoorPlan.Foot - Jamb + 0.015f, spring, plan.Head, 10).Inset(Jamb - DoorPlan.Lap);
            float hinge = opening.Bounds().Max.x;
            plan.Hang(s, hinge, leaf => Leaf(leaf, plan.Pair ? Half(opening) : opening, hinge, spring));
            plan.Snaps(s, 0f);
        }

        // The right half of an arch.
        private static Outline Half(Outline whole)
        {
            (Vector2 min, Vector2 max) = whole.Bounds();
            float spring = max.y;
            for (int i = 0; i < whole.Count; i++)
                spring = whole[i].x > max.x - 0.001f && whole[i].y > min.y + 0.01f ? Mathf.Min(spring, whole[i].y) : spring;
            return Outline.Quarter(max.x, 0f, min.y, spring, max.y, 6);
        }

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Outline line, float hinge, float spring)
        {
            Outline own = line.Moved(-hinge, 0f);
            (Vector2 min, Vector2 max) = own.Bounds();
            float rail = spring + 0.03f, wide = max.x - min.x;
            OutlineWork.Rim(s, own, Border, Thick, black, 0.014f);
            OutlineWork.Fill(s, own.Inset(Border * 0.6f), 0.27f, 0.075f, grey);
            Joinery.Squared(s, Frame.Identity, Frame.At((min.x + max.x) * 0.5f, rail, 0f), new Vector3(wide - Border, Border, Thick - 0.008f), black, 0, 0.014f);
            foreach (int side in new[] { 1, -1 })
            {
                Studs(s, own.Inset(Border * 0.5f), rail, side);
                Branches(s, own.Inset(Border), rail + Border * 0.5f, side, wide > hinge * 1.5f);
                LeafIron.Grip(s, metal, min.x + Border * 0.5f, DoorPlan.Foot + 1f, 0.5f, Thick * 0.5f - 0.006f, side);
            }
            DoorPlan.LeafSolid(s, wide, min.y, Mathf.Min(max.y, spring + 0.5f), Thick);
        }

        // Round the border, about a third of a metre apart but not under the grip, and along the rail.
        private static void Studs(Shape s, Outline line, float rail, int side)
        {
            (Vector2 min, Vector2 max) = line.Bounds();
            for (int i = 0; i < line.Count; i++)
            {
                Vector2 a = line[i], b = line[i + 1];
                int count = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(a, b) / 0.34f));
                for (int k = 0; k < count; k++)
                {
                    Vector2 p = Vector2.Lerp(a, b, (float)k / count);
                    if (p.x > min.x + 0.05f || Mathf.Abs(p.y - DoorPlan.Foot - 1f) > 0.31f)
                        LeafIron.Stud(s, metal, p.x, p.y, 0.026f, Thick * 0.5f, side);
                }
            }
            for (float x = min.x + 0.32f; x < max.x - 0.2f; x += 0.32f)
                LeafIron.Stud(s, metal, x, rail, 0.026f, Thick * 0.5f, side);
        }

        // A bare tree in the arch's field: from its foot's middle in a door of one leaf, in the halves from where they meet.
        private static void Branches(Shape s, Outline line, float foot, int side, bool whole)
        {
            (Vector2 min, Vector2 max) = line.Bounds();
            Vector2 root = new Vector2(whole ? (min.x + max.x) * 0.5f : min.x + 0.05f, foot - 0.02f);
            float top = max.y - root.y, reach = max.x - root.x;
            foreach (float way in whole ? new[] { 1f, -1f } : new[] { 1f })
            {
                Branch(s, root, new Vector2(way * reach * 0.42f, top * 0.42f), new Vector2(way * reach * 0.96f, top * 0.3f), 0.03f, side);
                Branch(s, root, new Vector2(way * reach * 0.22f, top * 0.5f), new Vector2(way * reach * 0.62f, top * 0.86f), 0.026f, side);
                Branch(s, root, new Vector2(way * reach * 0.03f, top * 0.45f), new Vector2(way * reach * 0.2f, top * 0.97f), 0.022f, side);
                Branch(s, root + new Vector2(way * reach * 0.42f, top * 0.42f), new Vector2(way * reach * 0.2f, top * 0.1f), new Vector2(way * reach * 0.33f, top * 0.32f), 0.018f, side);
                Branch(s, root + new Vector2(way * reach * 0.22f, top * 0.5f), new Vector2(way * reach * 0.04f, top * 0.2f), new Vector2(way * reach * 0.2f, top * 0.4f), 0.016f, side);
                Branch(s, root + new Vector2(way * reach * 0.6f, top * 0.4f), new Vector2(way * reach * 0.14f, -top * 0.12f), new Vector2(way * reach * 0.24f, -top * 0.3f), 0.014f, side);
            }
        }

        private static void Branch(Shape s, Vector2 from, Vector2 bend, Vector2 to, float thick, int side)
        {
            const float z = 0.042f;
            Vector2 knee = from + bend, end = from + to;
            List<Vector3> path = new List<Vector3>();
            foreach (Vector2 p in new[] { from, Vector2.Lerp(from, knee, 0.55f) + new Vector2(0.012f, -0.01f), knee, Vector2.Lerp(knee, end, 0.5f) + new Vector2(-0.01f, 0.015f), end })
                path.Add(new Vector3(p.x, p.y, side * z));
            s.Sweep(path, share => thick * Mathf.Lerp(1.35f, 0.4f, share), black, 5);
        }
    }
}
