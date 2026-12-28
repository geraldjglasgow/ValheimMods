using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The small clutter that makes a scene look lived in (DECORATE.md, "Clutter"): a barrel, a crate stack, sacks, a bucket,
    /// a fish basket, a chopping block or a plank pile set down beside a piece of the scene, a hand's breadth or two off one of
    /// its sides and turned roughly with it. Never between the scene's own work pieces, in a working space, in another
    /// scene's room, on a path, or within 9 m of another of its kind, and no more than three of a kind in a layout. A scene
    /// of several pieces takes up to two, one more a density; a scene of one piece none. A scene a step. Plain arithmetic but
    /// the world's checks.
    /// </summary>
    public sealed class KwDecorFill : IKwDecorTask
    {
        private const int Each = 2, Tries = 14, Most = 3;
        private const float Same = 9f, Near = 0.1f, Far = 0.3f, Askew = 20f, WaterSide = 5f, Between = 0.06f, Inside = -0.35f;
        private static readonly List<KwDecorPlan> none = new List<KwDecorPlan>();
        private readonly KwDecorLayout layout;
        private readonly KwPlacedScene? only;
        private int next;

        /// <param name="only">The one scene to fill; null for every scene of the layout.</param>
        public KwDecorFill(KwDecorLayout layout, KwPlacedScene? only)
        {
            (this.layout, this.only) = (layout, only);
        }

        public bool Step()
        {
            KwPlacedScene? scene = only ?? (next < layout.Scenes.Count ? layout.Scenes[next] : null);
            next++;
            if (scene != null && scene.Shape.Pieces.Count > 1)
                Fill(scene);
            return only != null || next >= layout.Scenes.Count;
        }

        private void Fill(KwPlacedScene scene)
        {
            List<KwDecorPlan> beside = layout.Plans.FindAll(p => p.Group == scene.Group && !p.Kind.Fit.InPath && !p.Kind.Fit.Hangs);
            int level = scene.Shape.Scene.Level + scene.Copy * scene.Shape.Scene.Later - layout.Shift;
            for (int n = 0; n < Each && beside.Count > 0; n++)
            {
                int shows = Mathf.Clamp(level + 1 + n, 1, KwDecorLayout.Densities);
                for (int t = 0; t < Tries; t++)
                {
                    KwDecorPlan by = beside[layout.Dice.Next(beside.Count)];
                    if (by.Level <= shows && Beside(scene, by, shows))
                        break;
                }
            }
        }

        // One piece of clutter off a side of a piece of the scene, added when it fits there.
        private bool Beside(KwPlacedScene scene, KwDecorPlan by, int level)
        {
            KwDecorKind? kind = KwDecorVariety.Least(layout, none, Pool(by), k => !Alike(k, by.Position));
            if (kind == null)
                return false;
            int side = layout.Dice.Next(4);
            Vector3 way = side < 2 ? by.Box.Right : by.Box.Forward, along = side < 2 ? by.Box.Forward : by.Box.Right;
            way = side % 2 == 0 ? way : -way;
            (float deep, float wide) = side < 2 ? (by.Box.HalfX, by.Box.HalfZ) : (by.Box.HalfZ, by.Box.HalfX);
            float off = deep + Mathf.Lerp(Near, Far, Throw()) + Mathf.Max(kind.Fit.Width, kind.Fit.Depth) / 2f;
            Vector3 at = by.Box.Centre + way * off + along * (wide * (2f * Throw() - 1f));
            float yaw = KwDecorPose.Facing(way) + Askew * (2f * Throw() - 1f);
            KwDecorPlan? plan = KwDecorStand.At(layout, kind, KwDecorPlace.Ground, at, yaw, level, scene.Group);
            return plan != null && Open(scene, plan) && layout.TryAdd(plan);
        }

        private float Throw() => (float)layout.Dice.NextDouble();

        private string[] Pool(KwDecorPlan by) =>
            layout.Area.Grid.CellOf(by.Position, out int k) && layout.Area.Grid.Cells[k].Water < WaterSide ? KwDecorVariety.Shore : KwDecorVariety.Yard;

        private bool Alike(KwDecorKind kind, Vector3 at)
        {
            List<KwDecorPlan> same = layout.Plans.FindAll(p => p.Kind == kind);
            return same.Count >= Most || same.Exists(p => KwDecorLikes.Flat(p.Position - at) < Same);
        }

        // Clear of its own scene's pieces, out from between them, clear of every scene's working spaces and out of the other scenes' rooms.
        private bool Open(KwPlacedScene scene, KwDecorPlan plan)
        {
            if (layout.Plans.Exists(p => p.Group == plan.Group && !p.Kind.Fit.InPath && p.Box.Overlaps(plan.Box, Between)))
                return false;
            if (scene.Frame.Box(scene.Shape.Core.Grow(Inside)).Overlaps(plan.Box, 0f))
                return false;
            foreach (KwPlacedScene other in layout.Scenes)
            {
                for (int b = other == scene ? 1 : 0; b < other.Boxes.Count; b++)
                {
                    if (other.Boxes[b].Overlaps(plan.Box, 0f))
                        return false;
                }
            }
            return true;
        }
    }
}
