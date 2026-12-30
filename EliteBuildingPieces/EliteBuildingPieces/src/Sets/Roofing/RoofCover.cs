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

        /// <summary>How far an eave's covering hangs over the end of its boards.</summary>
        public const float Drip = 0.15f;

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

        /// <summary>How far out of the roof its highest parts lie: a gable's boards stand a little higher.</summary>
        public virtual float Highest => Lift + 0.02f;

        /// <summary>How deep the rafters under the boards reach.</summary>
        public virtual float Rafter => 0.125f;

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

        /// <summary>
        /// What stands on the point of a tip and hides where its four hips meet: a short post, or a stone, with a pointed head; here
        /// so high over the point as the hips' caps, this thick.
        /// </summary>
        public virtual void Knob(Shape s, Vector3 point, float cap, float thick) => Post(s, Cope, point, cap, thick);

        /// <summary>A board on edge under a crest's cap.</summary>
        public void Web(Shape s, Frame at, Vector3 size) => s.Box(at, size, Cope, 0);

        /// <summary>What the boards on a gable are of; a stone roof has blocks of its stone.</summary>
        public virtual Swatch Verge => Cope;
        public virtual Mason Stone => null;

        /// <summary>What the hips' caps are of.</summary>
        protected abstract Swatch Cope { get; }

        protected static void Post(Shape s, Swatch swatch, Vector3 point, float cap, float thick)
        {
            const float down = 0.12f, neck = 0.12f, head = 0.13f;
            float half = thick * 0.5f, high = down + cap + neck + head;
            Solid post = Solid.Box(new Vector3(thick, high, thick)).Bevel(new Vector3(thick, high, thick), 0.02f);
            foreach (Vector3 way in new[] { new Vector3(1f, 0f, 0f), new Vector3(-1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, 0f, -1f) })
                post.Cut(way * half + new Vector3(0f, high * 0.5f - head, 0f), way * head + new Vector3(0f, half, 0f));
            s.Add(post, Frame.At(point + new Vector3(0f, high * 0.5f - down, 0f)), swatch);
        }

        /// <summary>The covering's stuff, for the strip under the next tile's lap.</summary>
        protected abstract Swatch Skin { get; }

        /// <summary>How far the lowest row hangs over the tile below, on tiles this long.</summary>
        public float Lap(float tile) => Mathf.Min(Step(tile), MostLap);

        /// <summary>How much of a row shows below the next, on tiles this long.</summary>
        public float Step(float tile) => tile / (tile < 2.5f ? Rows.Low : tile < 3.5f ? Rows.Mid : Rows.Steep);

        /// <summary>Boards and covers a side of a roof whose whole straight tiles are this long.</summary>
        public virtual void Lay(RoofPlane p, float tile)
        {
            if (p.Length > 0f && !p.Bare)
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

        /// <summary>The boards of a side alone.</summary>
        public void Deck(RoofPlane p) => Under(p);

        /// <summary>
        /// Boards and covers a strip that hangs on the foot of a slope: as many rows as fill it between the lap of the tile above
        /// and a hand's breadth past its boards, the last one on the joints of the tile's first.
        /// </summary>
        public virtual void Hang(RoofPlane p, float tile)
        {
            Under(p);
            float lap = Lap(tile), foot = p.Low - Drip, room = p.High - lap - foot;
            int count = Mathf.Max(1, Mathf.RoundToInt(room / Step(tile)));
            if (Open)
                Course(p, foot + 0.09f, p.High - lap);
            for (int i = 0; i < count; i++)
                Row(p, At(foot + room / count * i, room / count, 0f, i, count - 1 - i));
            Strip(p, p.High - lap - 0.02f);
        }

        // A flat course under an eave's first row, as thatchers and slaters lay it.
        private void Course(RoofPlane p, float from, float to)
        {
            const float top = RoofDeck.Top + 0.045f;
            Vector3 up = new Vector3(0f, 1f, 0f), across = new Vector3(1f, 0f, 0f), out_ = new Vector3(0f, 0f, 1f);
            float inside = p.Side(1f) - p.Hair * 2f, left = -inside, right = p.RightSide ? inside : p.Reach;
            Vector3 At(float x, float u, float w) => new Vector3(x, u, w);
            p.Face(Skin, out_, up, At(left, from, top), At(right, from, top), At(right, to, top), At(left, to, top));
            p.Face(Skin, out_ * -1f, up, At(left, from, RoofDeck.Top), At(right, from, RoofDeck.Top), At(right, p.Low, RoofDeck.Top), At(left, p.Low, RoofDeck.Top));
            p.Face(Skin, up * -1f, across, At(left, from, RoofDeck.Top), At(right, from, RoofDeck.Top), At(right, from, top), At(left, from, top));
            foreach (float x in new[] { left, right })
                p.Face(Skin, across * x, up, At(x, from, RoofDeck.Top), At(x, to, RoofDeck.Top), At(x, to, top), At(x, from, top));
        }

        /// <summary>Its rows leave gaps between their points or rounds, through which an eave would show the bare deck.</summary>
        protected virtual bool Open => false;

        private static RoofRow At(float front, float step, float more, int i) => At(front, step, more, i, i + 1);

        private static RoofRow At(float front, float step, float more, int i, int above) =>
            new RoofRow(front, step, front + step + more, front + step + Hidden + more, above % 2 == 0, i == 0);

        // The head of the tile, which the next one laps over: seen only where a slope ends without a ridge.
        private void Strip(RoofPlane p, float from)
        {
            Vector3 up = new Vector3(0f, 1f, 0f), across = new Vector3(1f, 0f, 0f);
            p.Face(Skin, new Vector3(0f, 0f, 1f), up, new Vector3(-p.Half, from, Head), new Vector3(p.Half, from, Head), new Vector3(p.Half, p.High, Head), new Vector3(-p.Half, p.High, Head));
            p.Face(Skin.End, up, across, new Vector3(-p.Half, p.High, RoofDeck.Top), new Vector3(p.Half, p.High, RoofDeck.Top), new Vector3(p.Half, p.High, Head), new Vector3(-p.Half, p.High, Head));
            // The 2 m pieces were released with a crack of 3 mm over the deck's edge; the narrow ones reach down behind it.
            float foot = p.Half < 1f ? Bed : RoofDeck.Top;
            foreach (float x in new[] { 0.003f - p.Half, p.Half - 0.003f })
                p.Face(Skin, across * x, up, new Vector3(x, from, foot), new Vector3(x, p.High, foot), new Vector3(x, p.High, Head), new Vector3(x, from, Head));
        }
    }
}
