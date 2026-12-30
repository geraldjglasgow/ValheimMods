using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>One row of a roof's covering, in metres up the slope from the middle of its side.</summary>
    public readonly struct RoofRow
    {
        public RoofRow(float front, float step, float shown, float top, bool odd, bool eave)
        {
            (Front, Step, Shown, Top, Odd, Eave) = (front, step, shown, top, odd, eave);
        }

        /// <summary>Its lower edge, where the row above begins, how far it is seen, and its hidden upper edge.</summary>
        public float Front { get; }
        public float Step { get; }
        public float Shown { get; }
        public float Top { get; }

        /// <summary>Every second row: its joints lie over the middles of the row below.</summary>
        public bool Odd { get; }

        /// <summary>The lowest, which hangs over the tile or the wall below and is seen from underneath.</summary>
        public bool Eave { get; }
    }

    /// <summary>
    /// What a material's roof is covered with and how it looks from inside. The rows lap like real shingles and repeat with
    /// the tile: the lowest row hangs over the head of the tile below, at the height of the game's own shingles, so tiles
    /// of any material run on into each other.
    /// </summary>
    public abstract class RoofCover
    {
        /// <summary>Where the covering's sides and its eave's underside end: just inside the boards' edges.</summary>
        protected const float Bed = RoofDeck.Top - 0.01f;

        private const float MostLap = 0.56f, Hidden = 0.12f;

        // How high the strip at a tile's head lies: up to the row before it, under the next tile's lap.
        private float Head => Lift - 0.11f;

        /// <summary>
        /// How many rows a tile has at 26, 45 and 67 degrees. Always even, so a tile's first row lies on the joints of the last
        /// row of the tile below, and a ridge, half as long, has half of them.
        /// </summary>
        protected abstract (int Low, int Mid, int Steep) Rows { get; }

        /// <summary>How far out of the roof a row's lower edge lies: just over the head of the game's shingle and thatch tiles.</summary>
        protected virtual float Lift => 0.21f;

        /// <summary>The underside of a side of the roof.</summary>
        protected abstract void Under(RoofPlane p);

        /// <summary>One row of the covering.</summary>
        protected abstract void Row(RoofPlane p, RoofRow row);

        /// <summary>What covers a ridge or a hip.</summary>
        public abstract void Cap(RoofSpine spine);

        /// <summary>What lies in a valley.</summary>
        public abstract void Valley(RoofSpine spine);

        /// <summary>The beam under a ridge, a hip or a valley.</summary>
        public abstract void Beam(RoofSpine spine);

        /// <summary>The covering's stuff, for the strip under the next tile's lap.</summary>
        protected abstract Swatch Skin { get; }

        /// <summary>How far the lowest row hangs over the tile below, on tiles this long.</summary>
        public float Lap(float tile) => Mathf.Min(Step(tile), MostLap);

        // How much of a row shows below the next, on tiles this long.
        private float Step(float tile) => tile / (tile < 2.5f ? Rows.Low : tile < 3.5f ? Rows.Mid : Rows.Steep);

        /// <summary>Boards and covers a side of a roof whose whole straight tiles are this long.</summary>
        public virtual void Lay(RoofPlane p, float tile)
        {
            Under(p);
            float step = Step(tile) * p.Share, lap = Lap(tile) * p.Share;
            int count = Mathf.RoundToInt(p.Length / step);
            for (int i = 0; i < count; i++)
                Row(p, At(p.Low - lap + step * i, step, 0f, i));
            if (p.Peak)
                Row(p, At(p.High - lap, step, 0.6f, count));
            else
                Strip(p, p.High - lap - 0.02f);
        }

        private static RoofRow At(float front, float step, float more, int i) =>
            new RoofRow(front, step, front + step + more, front + step + Hidden + more, i % 2 == 1, i == 0);

        // The head of the tile, which the next one laps over: seen only where a slope ends without a ridge.
        private void Strip(RoofPlane p, float from)
        {
            Vector3 up = new Vector3(0f, 1f, 0f), across = new Vector3(1f, 0f, 0f);
            p.Face(Skin, new Vector3(0f, 0f, 1f), up, new Vector3(-p.Half, from, Head), new Vector3(p.Half, from, Head), new Vector3(p.Half, p.High, Head), new Vector3(-p.Half, p.High, Head));
            p.Face(Skin.End, up, across, new Vector3(-p.Half, p.High, RoofDeck.Top), new Vector3(p.Half, p.High, RoofDeck.Top), new Vector3(p.Half, p.High, Head), new Vector3(-p.Half, p.High, Head));
            foreach (float x in new[] { 0.003f - p.Half, p.Half - 0.003f })
                p.Face(Skin, across * x, up, new Vector3(x, from, RoofDeck.Top), new Vector3(x, p.High, RoofDeck.Top), new Vector3(x, p.High, Head), new Vector3(x, from, Head));
        }
    }
}
