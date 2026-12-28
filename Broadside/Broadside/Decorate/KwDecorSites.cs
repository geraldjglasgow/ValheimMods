using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>A place a scene might stand: its middle's cell, its front's way, mirrored or not, and how much it likes it.</summary>
    public readonly struct KwSceneSite
    {
        public KwSceneSite(int cell, Vector3 front, bool mirror, double score)
        {
            (Cell, Front, Mirror, Score) = (cell, front, mirror, score);
        }

        public int Cell { get; }
        public Vector3 Front { get; }
        public bool Mirror { get; }
        public double Score { get; }
    }

    /// <summary>
    /// One scene's search for its place (DECORATE.md, "Scenes"), a row of the area at a time: every metre a middle is
    /// tried, its front turned by the scene's rule at any angle (<see cref="KwDecorFacing"/>), mirrored and not; a place goes
    /// on when the scene's needs are met (<see cref="KwDecorLikes.Meets"/>), its every core piece's footprint is on standable
    /// cells, its working space is walkable (or water, for a scene facing it) and nothing of it reaches into another scene's
    /// room (<see cref="KwDecorReach"/>). The best few by what it likes (a little at random, and never two within 2 m facing
    /// the same way) are then tried whole, one a step (<see cref="KwDecorStage"/>), the first that fits taken. A scene with
    /// nowhere it fits is left out. Laid out again (<see cref="KwDecorAgain"/>) it keeps its group and never takes the place it had.
    /// </summary>
    public sealed class KwSiteSearch : IKwDecorTask
    {
        private const int Keep = 16, Every = 2;
        private const float Near = 2f, Alike = 0.7f;
        private const double Chance = 1.5;
        private readonly KwDecorLayout layout;
        private readonly KwSceneShape shape;
        private readonly int copy;
        private readonly KwPlacedScene? instead;
        private readonly List<KwSceneSite> best = new List<KwSceneSite>();
        private int row = Every / 2, tried;

        public KwSiteSearch(KwDecorLayout layout, KwSceneShape shape, int copy, KwPlacedScene? instead = null)
        {
            (this.layout, this.shape, this.copy, this.instead) = (layout, shape, copy, instead);
        }

        /// <summary>The scene as it was placed; null when it was not.</summary>
        public KwPlacedScene? Placed { get; private set; }

        public bool Step()
        {
            KwDecorGrid grid = layout.Area.Grid;
            if (row < grid.N)
            {
                for (int i = Every / 2; i < grid.N; i += Every)
                    Consider(grid, grid.Index(i, row));
                row += Every;
                return false;
            }
            if (tried >= best.Count)
                return true;
            Placed = KwDecorStage.Try(layout, shape, copy, best[tried++], instead?.Group ?? -1);
            return Placed != null;
        }

        private void Consider(KwDecorGrid grid, int cell)
        {
            if (!KwDecorFields.Walks(grid.Cells[cell]))
                return;
            Vector3 front = KwDecorFacing.Of(layout, shape.Scene.Facing, cell);
            for (int m = 0; front != Vector3.zero && m < 2; m++)
            {
                KwSiteFrame frame = new KwSiteFrame(grid, cell, front, m == 1);
                if (Had(frame) || !KwDecorLikes.Meets(layout, shape, copy, frame) || !Room(frame))
                    continue;
                Offer(new KwSceneSite(cell, front, m == 1, KwDecorLikes.Score(layout, shape, frame) + layout.Dice.NextDouble() * Chance), grid);
            }
        }

        // The place it is laid out again instead of.
        private bool Had(KwSiteFrame frame) =>
            instead != null && KwDecorLikes.Flat(frame.Origin - instead.At) < Near && Vector3.Dot(frame.Front, instead.Front) > Alike && frame.Mirror == instead.Mirror;

        // Every core piece on standable cells, the working spaces walkable, nothing in another scene's room.
        private bool Room(KwSiteFrame frame)
        {
            KwDecorFields fields = layout.Area.Fields!;
            KwDecorReach stand = (shape.Scene.Needs & KwNeed.Land) != 0 ? fields.Land : fields.Ground, walk = shape.Scene.ApronWet ? fields.WalkWet : fields.Walk;
            if (!Free(frame.Box(shape.Bounds.Grow(shape.Scene.Margin))))
                return false;
            foreach (KwScenePiece piece in shape.Pieces)
            {
                if (piece.Stands && piece.Member.Extra == 0 && piece.Member.Place == KwDecorPlace.Ground && !stand.Clear(frame.Box(piece.Rect(frame.Mirror)), true))
                    return false;
            }
            foreach ((float x0, float z0, float x1, float z1) in shape.Scene.Aprons)
            {
                KwDecorBox apron = frame.Box(new KwRect(x0, z0, x1, z1));
                if (!walk.Clear(apron, false) || !Free(apron))
                    return false;
            }
            return true;
        }

        // Clear of every placed scene's room (plain loops: this runs for every place tried).
        private bool Free(KwDecorBox box)
        {
            foreach (KwPlacedScene scene in layout.Scenes)
            {
                foreach (KwDecorBox room in scene.Boxes)
                {
                    if (room.Overlaps(box, 0f))
                        return false;
                }
            }
            return true;
        }

        // Into the best few, sorted; a place within 2 m of a better one facing much the same way is dropped.
        private void Offer(KwSceneSite site, KwDecorGrid grid)
        {
            for (int n = 0; n < best.Count; n++)
            {
                if (!Close(best[n], site, grid))
                    continue;
                if (best[n].Score >= site.Score)
                    return;
                best.RemoveAt(n);
                break;
            }
            int at = best.FindIndex(b => b.Score < site.Score);
            best.Insert(at < 0 ? best.Count : at, site);
            if (best.Count > Keep)
                best.RemoveAt(best.Count - 1);
        }

        private static bool Close(KwSceneSite a, KwSceneSite b, KwDecorGrid grid) =>
            Vector3.Dot(a.Front, b.Front) > Alike && KwDecorLikes.Flat(grid.At(a.Cell) - grid.At(b.Cell)) <= Near;
    }
}
