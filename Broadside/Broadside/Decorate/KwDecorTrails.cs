using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>A trodden path of a layout: its line over the ground, the density that first shows it and the scene it goes to (-1: between docks and doors).</summary>
    public sealed class KwDecorTrail
    {
        public KwDecorTrail(List<Vector3> points, int level, int group)
        {
            (Points, Level, Group) = (points, level, group);
        }

        public List<Vector3> Points { get; }
        public int Level { get; }
        public int Group { get; }
    }

    /// <summary>
    /// The trodden paths (DECORATE.md, "Worn ground"): from the front of each scene to the nearest way people already go (a
    /// painted path, a dock's entry, a door, a path to a scene of an earlier density), the docks and doors linked with each
    /// other first, each going the way a person would: round what stands, off the steep. One a step
    /// (<see cref="KwDecorRoute"/>). None with the ground left alone.
    /// </summary>
    public sealed class KwDecorTrails : IKwDecorTask
    {
        private const float Before = 0.9f, EndReach = 24f;
        private const int Ends = 6, Smooth = 2, Fewest = 4;
        private readonly KwDecorLayout layout;
        private readonly List<(Vector3 At, int Level, int Group)> starts = new List<(Vector3, int, int)>();
        private KwDecorRoute? route;
        private int next;

        public KwDecorTrails(KwDecorLayout layout)
        {
            this.layout = layout;
        }

        public bool Step()
        {
            if (!layout.GroundWork)
                return true;
            if (route == null)
            {
                Begin();
                return starts.Count == 0;
            }
            (Vector3 at, int level, int group) = starts[next++];
            List<int>? cells = layout.Area.Grid.CellOf(at, out int k) ? route.From(k) : null;
            if (cells != null && cells.Count >= Fewest)
                layout.Trails.Add(new KwDecorTrail(Line(cells), level, group));
            return next >= starts.Count;
        }

        // What stands and where people go now; then each dock's entry and door, and each scene's front, by density.
        private void Begin()
        {
            layout.Trails.Clear();
            route = new KwDecorRoute(layout);
            List<Vector3> ends = new List<Vector3>(layout.Area.Entries);
            ends.AddRange(layout.Area.Ways);
            Vector3 heart = layout.Area.Fields!.Heart;
            ends.RemoveAll(e => KwDecorLikes.Flat(e - heart) > EndReach);
            for (int n = 0; n < Mathf.Min(Ends, ends.Count); n++)
                starts.Add((ends[n], 1, -1));
            int docks = starts.Count;
            foreach (KwPlacedScene scene in layout.Scenes)
                starts.Add((scene.Frame.World(0f, scene.Shape.Front + Before), LevelOf(scene), scene.Group));
            starts.Sort(docks, starts.Count - docks, Comparer<(Vector3 At, int Level, int Group)>.Create((a, b) => a.Level != b.Level ? a.Level.CompareTo(b.Level) : a.Group.CompareTo(b.Group)));
        }

        private int LevelOf(KwPlacedScene scene)
        {
            int level = KwDecorLayout.Densities;
            foreach (KwDecorPlan plan in layout.Plans)
                level = plan.Group == scene.Group ? Mathf.Min(level, plan.Level) : level;
            return level;
        }

        // The cells' middles rounded off, the ends kept.
        private List<Vector3> Line(List<int> cells)
        {
            List<Vector3> line = cells.ConvertAll(k => layout.Area.Grid.On(k));
            for (int pass = 0; pass < Smooth; pass++)
            {
                List<Vector3> round = new List<Vector3>(line);
                for (int i = 1; i + 1 < line.Count; i++)
                    round[i] = (line[Mathf.Max(0, i - 2)] + line[i - 1] + line[i] + line[i + 1] + line[Mathf.Min(line.Count - 1, i + 2)]) / 5f;
                line = round;
            }
            return line;
        }
    }
}
