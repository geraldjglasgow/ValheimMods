using System.Collections.Generic;

namespace Broadside
{
    /// <summary>
    /// One scene of a layout laid out again (Shift + N on one of its previews; DECORATE.md, "Editing the previews"): its
    /// pieces, its levelled ground and its room taken out, then its search run once more with the place it had left out
    /// (<see cref="KwSiteSearch"/>) and new clutter about it. Where it fits nowhere else it is put back as it was. The rest
    /// of the layout is never touched.
    /// </summary>
    public sealed class KwDecorAgain : IKwDecorTask
    {
        private readonly KwDecorLayout layout;
        private readonly KwPlacedScene was;
        private readonly List<KwDecorPlan> plans;
        private readonly List<KwDecorPad> pads;
        private readonly KwSiteSearch search;
        private KwDecorFill? fill;

        public KwDecorAgain(KwDecorLayout layout, KwPlacedScene scene)
        {
            (this.layout, was) = (layout, scene);
            plans = layout.Plans.FindAll(p => p.Group == scene.Group);
            pads = layout.Soil.Pads.FindAll(p => p.Group == scene.Group);
            layout.Plans.RemoveAll(p => p.Group == scene.Group);
            layout.Soil.Pads.RemoveAll(p => p.Group == scene.Group);
            layout.Scenes.Remove(scene);
            search = new KwSiteSearch(layout, scene.Shape, scene.Copy, scene);
        }

        /// <summary>Whether the last scene laid out again found no other place (it stands as it was).</summary>
        public static bool Stayed { get; private set; }

        /// <summary>That, once.</summary>
        public static bool Tell()
        {
            bool stayed = Stayed;
            Stayed = false;
            return stayed;
        }

        public bool Step()
        {
            if (fill != null)
                return fill.Step();
            if (!search.Step())
                return false;
            Stayed = search.Placed == null;
            if (search.Placed != null)
            {
                fill = new KwDecorFill(layout, search.Placed);
                return false;
            }
            layout.Plans.AddRange(plans);
            layout.Soil.Pads.AddRange(pads);
            layout.Scenes.Add(was);
            return true;
        }
    }
}
