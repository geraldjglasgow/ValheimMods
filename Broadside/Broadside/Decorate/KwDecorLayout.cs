using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>One step of a layout's work; true once it is done.</summary>
    public interface IKwDecorTask
    {
        bool Step();
    }

    /// <summary>
    /// A scene placed in a layout: which, which copy, where its middle stands and how it is turned, the group its pieces
    /// share, and the boxes other scenes keep out of (its room first, then its working spaces).
    /// </summary>
    public sealed class KwPlacedScene
    {
        public KwPlacedScene(KwSceneShape shape, int copy, KwSiteFrame frame, int group, List<KwDecorBox> boxes)
        {
            (Shape, Copy, Frame, Group, Boxes) = (shape, copy, frame, group, boxes);
        }

        public KwSceneShape Shape { get; }
        public int Copy { get; }
        public KwSiteFrame Frame { get; }
        public int Group { get; }
        public List<KwDecorBox> Boxes { get; }

        public string Id => Shape.Scene.Id;
        public Vector3 At => Frame.Origin;
        public Vector3 Front => Frame.Front;
        public bool Mirror => Frame.Mirror;
    }

    /// <summary>
    /// A layout for a reading and a seed (DECORATE.md, "Scenes" and "The quay"), worked out over frames as a list of
    /// tasks: first the quay's furniture along the docks' edges (<see cref="KwDecorQuay"/>), then each scene in turn
    /// (<see cref="KwDecorScenes.Order"/>), each searching the area for the place it likes best that it fits whole
    /// (<see cref="KwSiteSearch"/>), small clutter about the scenes (<see cref="KwDecorFill"/>), a light for every few of them
    /// (<see cref="KwDecorLamps"/>), the wood each decoration is made in, going with where it stands
    /// (<see cref="KwDecorTiers"/>), and the trodden paths between them (<see cref="KwDecorTrails"/>). Every decoration carries
    /// the density that first shows it, so a density shows those up to it and turning it up or down adds or takes away
    /// scenes and fillers without moving the others (<see cref="Shown"/>). When nothing of the first densities found room, the
    /// densities are shifted down so the first always shows something. The same reading and seed give the same layout. One
    /// scene can be laid out again with the rest kept (<see cref="Again"/>).
    /// </summary>
    public sealed class KwDecorLayout
    {
        public const int Densities = 5;
        public const string QuayName = "quay furniture";
        private readonly List<IKwDecorTask> tasks = new List<IKwDecorTask>();
        private readonly List<string> names = new List<string>();
        private int current;

        public KwDecorLayout(KwDecorArea area, int seed, bool groundWork)
        {
            (Area, Dice, GroundWork, Soil) = (area, new System.Random(seed), groundWork, new KwDecorSoil(area.Grid, groundWork));
            Runs = KwDecorEdges.Runs(area);
            tasks.AddRange(KwDecorQuay.Tasks(this));
            foreach ((KwDecorScene scene, int copy) in KwDecorScenes.Order())
            {
                KwSceneShape shape = new KwSceneShape(scene);
                if (shape.Valid)
                    tasks.Add(new KwSiteSearch(this, shape, copy));
            }
            tasks.Add(new KwDecorFill(this, null));
            tasks.Add(new KwDecorLamps(this));
            tasks.Add(new KwOnceTask(() => KwDecorTiers.Apply(this)));
            tasks.Add(new KwOnceTask(ShiftDown));
            tasks.Add(new KwDecorTrails(this));
        }

        public KwDecorArea Area { get; }
        public System.Random Dice { get; }

        /// <summary>Whether the ground is worked: levelled under big pieces, worn where people work and walk (the player's choice, P).</summary>
        public bool GroundWork { get; }

        /// <summary>The one wood every decoration is made in, the player's choice (I); null: each goes with the dock it stands on (<see cref="KwDecorTiers"/>).</summary>
        public KwPierKind? Wood { get; set; }

        /// <summary>The ground with the layout's levelled pads.</summary>
        public KwDecorSoil Soil { get; }

        /// <summary>The docks' edges, straight run by run (<see cref="KwDecorEdges"/>).</summary>
        public List<KwEdgeRun> Runs { get; }

        public List<KwDecorPlan> Plans { get; } = new List<KwDecorPlan>();
        public List<KwPlacedScene> Scenes { get; } = new List<KwPlacedScene>();
        public List<KwDecorTrail> Trails { get; } = new List<KwDecorTrail>();

        /// <summary>Laid out once through (a scene may be being laid out again).</summary>
        public bool Done { get; private set; }

        /// <summary>Nothing left to work out.</summary>
        public bool Idle => current >= tasks.Count;

        /// <summary>Densities the whole layout was brought down by, so the first shows something.</summary>
        public int Shift { get; private set; }

        /// <summary>Works on until done or the time (realtime since startup, as a double: a float's 4 ms is lost after hours) runs out.</summary>
        public void Step(double until)
        {
            while (!Idle && Time.realtimeSinceStartupAsDouble < until)
                Next();
        }

        private void Next()
        {
            if (tasks[current].Step())
                current++;
            Done |= Idle;
        }

        // The first density that shows anything becomes the first.
        private void ShiftDown()
        {
            int first = Densities;
            foreach (KwDecorPlan plan in Plans)
                first = Mathf.Min(first, plan.Level);
            Shift = first - 1;
            foreach (KwDecorPlan plan in Plans)
                plan.Level -= Shift;
            foreach (KwDecorPad pad in Soil.Pads)
                pad.Level -= Shift;
        }

        /// <summary>One scene laid out again somewhere else, the rest kept; it comes back as it was when it fits nowhere else.</summary>
        public void Again(KwPlacedScene scene)
        {
            if (!Idle)
                return;
            tasks.Clear();
            current = 0;
            tasks.Add(new KwDecorAgain(this, scene));
            tasks.Add(new KwOnceTask(() => KwDecorTiers.Apply(this)));
            tasks.Add(new KwDecorTrails(this));
        }

        /// <summary>The number the next group gets.</summary>
        public int NextGroup => names.Count;

        /// <summary>A new group of decorations under a name (a scene's pieces).</summary>
        public int Group(string name)
        {
            names.Add(name);
            return names.Count - 1;
        }

        /// <summary>What a group is called; the quay's own pieces (no group) are the quay furniture.</summary>
        public string NameOf(int group) => group >= 0 && group < names.Count ? names[group] : QuayName;

        /// <summary>The scene a group's pieces are of; null for the quay's.</summary>
        public KwPlacedScene? SceneOf(int group) => Scenes.Find(s => s.Group == group);

        /// <summary>The plan added when it fits (<see cref="KwDecorFitCheck"/>).</summary>
        public bool TryAdd(KwDecorPlan plan)
        {
            if (!KwDecorFitCheck.Fits(Area, plan, Plans))
                return false;
            Plans.Add(plan);
            return true;
        }

        /// <summary>The decorations a density shows, in the order they are placed.</summary>
        public List<KwDecorPlan> Shown(int density) => Done ? Plans.FindAll(p => p.Level <= density) : new List<KwDecorPlan>();

        /// <summary>The scenes among some decorations, by name, in order, the quay furniture last.</summary>
        public List<string> Names(List<KwDecorPlan> shown)
        {
            List<string> found = new List<string>();
            foreach (KwDecorPlan plan in shown)
            {
                string name = NameOf(plan.Group);
                if (!found.Contains(name))
                    found.Add(name);
            }
            if (found.Remove(QuayName))
                found.Add(QuayName);
            return found;
        }
    }
}
