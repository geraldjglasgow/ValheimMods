using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A stretch of a game texture with one grain: where it lies (a rectangle in texture coordinates, or the whole
    /// tiling texture), which way its grain runs, how many metres it stands for along and across the grain (the game's
    /// own density, so new wood is as coarse as the game's), and the swatch its cut ends show. A face takes a random
    /// place in it (the shape's own seed: the same on every peer), and one too big for it is squeezed to fit.
    /// </summary>
    public sealed class Swatch
    {
        private readonly Rect area;
        private readonly bool alongV, tiles;
        private readonly float metresAlong, metresAcross;

        public Swatch(Look look, Rect area, bool alongV, float metresAlong, float metresAcross, bool tiles = false, Swatch end = null)
        {
            (Look, this.area, this.alongV, this.metresAlong, this.metresAcross, this.tiles) = (look, area, alongV, metresAlong, metresAcross, tiles);
            End = end ?? this;
        }

        public Look Look { get; }

        /// <summary>What the timber's ends show; itself when it has none.</summary>
        public Swatch End { get; }

        /// <summary>A place for a face of this size: where its corner lies, as shares of the swatch along and across.</summary>
        public Vector2 Place(float along, float across, System.Random random) =>
            new Vector2(Room(along / metresAlong, random), Room(across / metresAcross, random));

        private float Room(float share, System.Random random) =>
            (float)random.NextDouble() * (tiles ? 1f : Mathf.Max(0f, 1f - share));

        /// <summary>
        /// The texture coordinate of a point of a face: metres along and across the grain from its corner, the face's
        /// size, and its place.
        /// </summary>
        public Vector2 At(float along, float across, Vector2 size, Vector2 place)
        {
            return Mix(place.x + Share(along, size.x, metresAlong), place.y + Share(across, size.y, metresAcross));
        }

        /// <summary>
        /// The texture coordinate on something round: metres along it, how far round it (0 to 1), its length and radius. Once
        /// round is the swatch's whole width; a tiling one goes round as many whole times as its size asks for.
        /// </summary>
        public Vector2 Round(float along, float around, float length, float radius, Vector2 place)
        {
            float times = tiles ? Mathf.Max(1f, Mathf.Round(2f * Mathf.PI * radius / metresAcross)) : 1f;
            return Mix(place.x + Share(along, length, metresAlong), around * times);
        }

        private Vector2 Mix(float along, float across) => alongV
            ? new Vector2(area.xMin + across * area.width, area.yMin + along * area.height)
            : new Vector2(area.xMin + along * area.width, area.yMin + across * area.height);

        private float Share(float at, float size, float metres) => at / (tiles ? metres : Mathf.Max(metres, size));

        /// <summary>The same stretch of texture at another scale (1.5: its grain half as coarse again).</summary>
        public Swatch Scaled(float scale) =>
            new Swatch(Look, area, alongV, metresAlong * scale, metresAcross * scale, tiles, End == this ? null : End);
    }

    /// <summary>
    /// The swatches of the game's building textures, measured from the game's own pieces' texture coordinates.
    /// </summary>
    public static class Swatches
    {
        /// <summary>Darkwood's near black tarred timber (the beams and poles); the texture's left third, grain up it.</summary>
        public static readonly Swatch DarkTimber = new Swatch(Looks.DarkWood, Rect.MinMaxRect(0.02f, 0.02f, 0.33f, 0.98f), true, 2.7f, 0.85f);

        /// <summary>The smoother dark strip beside it (the beams' chamfers).</summary>
        public static readonly Swatch DarkTrim = new Swatch(Looks.DarkWood, Rect.MinMaxRect(0.355f, 0.02f, 0.415f, 0.98f), true, 2.7f, 0.17f);

        /// <summary>The brown boards of the same material (Timberwood walls, the carved darkwood divider); grain up it.</summary>
        public static readonly Swatch TimberBoard = new Swatch(Looks.DarkWood, Rect.MinMaxRect(0.45f, 0.02f, 0.98f, 0.98f), true, 2.6f, 1.45f);

        /// <summary>The game's plain planks: a tiling texture, 2 m along and half a metre across.</summary>
        public static readonly Swatch Plank = new Swatch(Looks.Planks, Rect.MinMaxRect(0f, 0f, 1f, 1f), false, 2f, 0.5f, true);

        /// <summary>A core wood log's sawn end (use <see cref="Shape.Log"/>, which lays it as a disc).</summary>
        public static readonly Swatch LogEnd = new Swatch(Looks.Log, Rect.MinMaxRect(0.597f, 0.82f, 0.747f, 0.97f), true, 0.1f, 0.1f);

        /// <summary>Core wood bark: its width goes once round a log; grain up it.</summary>
        public static readonly Swatch Bark = new Swatch(Looks.Log, Rect.MinMaxRect(0.012f, 0.015f, 0.565f, 0.915f), true, 2.2f, 1.7f, false, LogEnd);

        /// <summary>The stone walls' weathered face; no grain.</summary>
        public static readonly Swatch Stone = new Swatch(Looks.Stone, Rect.MinMaxRect(0.012f, 0.012f, 0.70f, 0.39f), false, 4f, 2.1f);

        /// <summary>Dark iron: a small tiling texture.</summary>
        public static readonly Swatch Iron = new Swatch(Looks.Iron, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 2f, true);

        /// <summary>See-through crystal: no picture of its own, only its bumps.</summary>
        public static readonly Swatch Crystal = new Swatch(Looks.Crystal, Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 1f, 1f, true);
    }
}
