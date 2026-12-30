using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Heads
{
    /// <summary>
    /// What every beast head has: the socket that takes the end of its timber, and eyes, fangs and pointed locks. A piece only
    /// turns about the upright, so the socket is a block round the one snap point, thicker than the wood's timbers: the end
    /// of a pole below it, of a level beam behind it or of a rafter all lie inside it. The head looks along z, as the game's
    /// own do, and is measured for timbers 0.4 m thick.
    /// </summary>
    public sealed class BeastParts
    {
        // How much the block is thicker than any timber of its wood to each side, how far its edges are taken off (more, and the
        // corners of a carved post would come through), and the height of the bands round it.
        private const float Over = 0.018f, Cut = 0.05f, Band = 0.07f;

        public BeastParts(Shape shape, Timber timber)
        {
            (Shape, Timber) = (shape, timber);
            Thick = Plain.Thick(timber);
            Size = (Thick / 0.4f + 1f) * 0.5f;
        }

        public Shape Shape { get; }
        public Timber Timber { get; }

        /// <summary>How thick the wood's timbers are, and how big its heads are for it.</summary>
        public float Thick { get; }
        public float Size { get; }

        /// <summary>How high the block stands over its middle.</summary>
        public float High => Plain.Reach(Timber) + Over;

        /// <summary>The body's wood, and the one its teeth, eyes and locks stand out in.</summary>
        public Swatch Body => Plain.Under(Timber);
        public Swatch Bright => Plain.Relief(Timber);

        public Hewn Hew(Swatch swatch, float sharp = 42f) => new Hewn(Shape, swatch, Frame.Identity, Size, sharp);

        /// <summary>
        /// The block, a twist of two ribbons between two bands round it, its collider and the snap point (a log's beams have
        /// theirs at top and bottom).
        /// </summary>
        public void Socket()
        {
            float wide = High * 2f;
            Vector3 size = new Vector3(wide, wide, wide), band = new Vector3(wide + 0.04f, Band * Size, wide + 0.04f);
            Shape.Box(Frame.Identity, size, Body, 1, Cut);
            foreach (float y in new[] { 1f, -1f })
                Shape.Box(Frame.At(0f, y * (High - Cut - Band * 0.5f * Size), 0f), band, Plain.Trim(Timber), 0, 0.018f);
            Twist(wide);
            Shape.Collider(Frame.Identity, size, true);
            Shape.Snap("attach", 0f, 0f, 0f);
            if (!Timber.Round)
                return;
            Shape.Snap("attach", 0f, 0.25f, 0f);
            Shape.Snap("attach", 0f, -0.25f, 0f);
        }

        // Round the block, eight crossings, two on each side.
        private void Twist(float wide)
        {
            Ground wood = Ground.Post(Frame.Identity, wide, wide, Cut);
            float room = High - Cut - Band * Size, round = wood.Round;
            Ribbon ribbon = new Ribbon { Swatch = Bright, Wide = room * 0.5f, Proud = 0.022f, Slope = 0.013f, Sunk = 0.015f, Ramp = 0.03f };
            Interlace.Cut(Shape, new Knot(round, Patterns.Plait(2, room * 0.52f, round / 4f, 0f, round, room * 0.6f, 0.125f)), wood.Turned(Vector2.zero, 90f), ribbon);
        }

        /// <summary>A collider for a part of the head, in the head's own measure.</summary>
        public void Solid(float z, float y, float lean, float wide, float high, float deep) =>
            Shape.Collider(Frame.At(new Vector3(0f, y, z) * Size).TurnX(-lean), new Vector3(wide, high, deep) * Size, true);

        /// <summary>Does it for the right side and the left.</summary>
        public static void Both(Action<float> side)
        {
            side(1f);
            side(-1f);
        }

        /// <summary>
        /// A pointed thing: a fang, a lock of mane, a horn's end. Its foot is a flat diamond round a place, wide along one way
        /// and thick along another, its point somewhere else.
        /// </summary>
        public static void Spike(Hewn hewn, Vector3 foot, Vector3 wide, Vector3 thick, Vector3 point)
        {
            Vector3[] round = { foot + wide, foot + thick, foot - wide, foot - thick };
            Vector3 inside = Vector3.Lerp(foot, point, 0.3f);
            for (int i = 0; i < 4; i++)
                hewn.Flat(inside, round[i], round[(i + 1) % 4], point);
        }

        /// <summary>
        /// A fang that stands so far out of a jaw at this place, down where that is below nothing, else up; it leans a little
        /// forward, and its root is in the jaw.
        /// </summary>
        public static void Fang(Hewn hewn, Vector3 at, float half, float long_)
        {
            const float root = 0.012f;
            Vector3 foot = at - new Vector3(0f, Mathf.Sign(long_) * root, 0f);
            Spike(hewn, foot, new Vector3(0f, 0f, half), new Vector3(half * 0.75f, 0f, 0f), at + new Vector3(0f, long_, half * 0.5f));
        }
        /// <summary>
        /// A ruff of locks round an upright neck, standing off it a little and pointing down: so many round it at this height,
        /// the first one turned by so much of the way to the next.
        /// </summary>
        public static void Ruff(Hewn hewn, Vector3 middle, float round, int locks, float first, float long_, float out_)
        {
            for (int i = 0; i < locks; i++)
            {
                float a = (i + first) * 2f * Mathf.PI / locks;
                Vector3 way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), along = new Vector3(way.z, 0f, -way.x);
                Vector3 foot = middle + way * round;
                Spike(hewn, foot, along * (round * 2.6f / locks), way * 0.035f + new Vector3(0f, 0.045f, 0f), foot + way * out_ - new Vector3(0f, long_, 0f));
            }
        }

        /// <summary>
        /// An eye: a rim round it and a ball in it, looking out along this way, its long axis along another.
        /// </summary>
        public void Eye(Vector3 at, Vector3 way, Vector3 along, float half)
        {
            Vector3 y = way.normalized, x = (along - y * Vector3.Dot(along, y)).normalized;
            Frame frame = new Frame(at * Size, x * 1.35f, y, Vector3.Cross(x, y));
            float r = half * Size;
            Shape.Lathe(frame, new[] { new Vector2(r * 1.65f, -r * 1.5f), new Vector2(r * 1.3f, r * 0.3f), new Vector2(r * 0.9f, r * 0.3f), new Vector2(r * 0.75f, 0f) }, Body, 8);
            Shape.Lathe(frame, new[] { new Vector2(r * 0.8f, -r * 0.1f), new Vector2(r * 0.6f, r * 0.42f), new Vector2(0f, r * 0.62f) }, Bright, 8);
        }
    }
}