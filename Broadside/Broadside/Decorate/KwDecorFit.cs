using System;

namespace Broadside
{
    /// <summary>
    /// The kinds of place a decoration stands in (<see cref="KwDecorFit.Places"/>, any mix), as the auto-decorate tool reads an
    /// area (DECORATE.md, "Reading the area"). Ground and Deck pieces have their origin at the footprint's centre; Wall and Edge
    /// pieces hang: their origin at the foot of the face behind them, their back on it (z = 0), the piece in front (+Z).
    /// A scene's member stands in one of its piece's kinds of place (<see cref="KwSceneMember.Place"/>).
    /// </summary>
    [Flags]
    public enum KwDecorPlace
    {
        None = 0,

        /// <summary>Open ground (and a wide floor's open middle), not too steep, dry.</summary>
        Ground = 1,

        /// <summary>A floor or dock along its edges (its back to the edge or a wall on it), never in its lane or at its ends' access.</summary>
        Deck = 2,

        /// <summary>Hung on a floor's or dock's side face at a drop (the fenders): its back on the side, over the water or the drop.</summary>
        Edge = 4,

        /// <summary>Hung on a building wall that faces open space, its back on the wall.</summary>
        Wall = 8,

        /// <summary>The water's edge: ground within 1.5 m of water, the waterline itself, or a dock's water-facing edge.</summary>
        Shore = 16,

        /// <summary>Standing in shallow water, on the bottom (<see cref="KwDecorFit.MaxDepth"/> at most).</summary>
        Shallows = 32,
    }

    /// <summary>How a standing decoration takes uneven ground (<see cref="KwDecorSettle"/>; DECORATE.md, "On the ground").</summary>
    public enum KwDecorRest
    {
        /// <summary>Stands upright, its uphill side let into the ground by <see cref="KwDecorFit.Sink"/> at most (posts, racks).</summary>
        Upright,

        /// <summary>Lies as the ground lies, tilted with it by <see cref="KwDecorFit.Lean"/> at most (pots, coils, anchors, sacks).</summary>
        Loose,

        /// <summary>Big and rigid: the ground is levelled under it where it is not level enough (a shed, hull frames, a long rack).</summary>
        Level,
    }

    /// <summary>
    /// A dockside decoration's placement metadata for the auto-decorate tool (<see cref="KwDockDef.Decor"/>; DECORATE.md,
    /// "Decoration metadata"): its footprint on the ground (metres along its own x and z from its origin, what its mesh
    /// covers, which need not be centred), its height, the kinds of place it may stand in, how it takes uneven ground, the
    /// gap it keeps from decorations of other scenes, whether it may lie in a path or lane, and whether it may stand in water
    /// (also when placed by hand: the piece's <c>m_noInWater</c> is cleared, <see cref="KwDockside"/>). Where it goes and with
    /// what is the scenes' business (<see cref="KwDecorScenes"/>, <see cref="KwDecorQuay"/>). Plain data.
    /// </summary>
    public sealed class KwDecorFit
    {
        /// <summary>A footprint of a size: about the origin, or in front of it for a piece that hangs.</summary>
        public KwDecorFit(float width, float depth, float height, KwDecorPlace places)
            : this(-width / 2f, width / 2f, Hung(places) ? 0f : -depth / 2f, Hung(places) ? depth : depth / 2f, height, places)
        {
        }

        /// <summary>A footprint as its mesh lies: left to right and back to front of its origin.</summary>
        public KwDecorFit(float minX, float maxX, float minZ, float maxZ, float height, KwDecorPlace places)
        {
            (MinX, MaxX, MinZ, MaxZ, Height, Places) = (minX, maxX, minZ, maxZ, height, places);
        }

        public float MinX { get; }
        public float MaxX { get; }
        public float MinZ { get; }
        public float MaxZ { get; }

        /// <summary>Footprint along the piece's own x (left to right as the player faces its front), metres.</summary>
        public float Width => MaxX - MinX;

        /// <summary>Footprint along the piece's own z (back to front), metres.</summary>
        public float Depth => MaxZ - MinZ;

        /// <summary>Height, metres: a wall piece needs a wall this high above <see cref="Lift"/>; an edge piece hangs this far down.</summary>
        public float Height { get; }

        public KwDecorPlace Places { get; }

        /// <summary>How it takes uneven ground.</summary>
        public KwDecorRest Rest { get; set; } = KwDecorRest.Upright;

        /// <summary>Metres of it the ground may cover at its uphill side.</summary>
        public float Sink { get; set; } = 0.1f;

        /// <summary>A <see cref="KwDecorRest.Loose"/> piece's steepest tilt, degrees.</summary>
        public float Lean { get; set; } = 12f;

        /// <summary>Metres kept clear round its footprint from decorations of other scenes and standing ones (the larger of two pieces' counts).</summary>
        public float Spacing { get; set; } = 0.6f;

        /// <summary>May lie in a path or a floor's lane (a flat floor scatter that nobody trips over); false for anything standing.</summary>
        public bool InPath { get; set; }

        /// <summary>
        /// Set against a dock's edge it may reach this far in from it whatever the dock's width: its far part is only rope lying
        /// on the deck (the mooring post's coil).
        /// </summary>
        public float Reaches { get; set; }

        /// <summary>
        /// Made for the water: may stand at the waterline and in shallow water. The piece's <c>m_noInWater</c> is cleared,
        /// so it is placed there by hand too (the game's table, which the decorations copy, refuses water).
        /// </summary>
        public bool Wet { get; set; }

        /// <summary>A <see cref="KwDecorPlace.Shallows"/> piece's deepest water, metres over the bottom.</summary>
        public float MaxDepth { get; set; } = 1.6f;

        /// <summary>A <see cref="KwDecorPlace.Wall"/> piece's origin this high over the floor at the wall's foot, metres.</summary>
        public float Lift { get; set; } = 0.4f;

        /// <summary>Whether it stands in a place of this kind.</summary>
        public bool In(KwDecorPlace place) => (Places & place) != 0;

        /// <summary>Whether it hangs (its origin at its back): a Wall or Edge piece.</summary>
        public bool Hangs => Hung(Places);

        private static bool Hung(KwDecorPlace places) => (places & (KwDecorPlace.Wall | KwDecorPlace.Edge)) != 0;
    }
}
