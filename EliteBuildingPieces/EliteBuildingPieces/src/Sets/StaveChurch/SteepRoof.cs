using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Roofing;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// The roof of a spire: four sides round the upright through its middle, in the covering of the wood's roofs, of any slope and as
    /// narrow as it has to be. It is measured where one sees it, by the outside of its covering: half its width and the height, at the
    /// foot of a stage and at its head. Stages stand on each other as tiles do, each lapping over the head of the one below.
    /// </summary>
    public sealed class SteepRoof
    {
        // Rows are closer than on the great roofs; its sides are laid this wide by half and cut to the hips.
        private const float Closer = 0.8f, Wide = 2f / 3f;

        // The hips reach this much deeper than they are thick, to the boards under the shingles: no light comes in beside them.
        private const float Rooted = 0.09f;
        private static readonly float tile = RoofPitch.Low.Length;

        private readonly Shape shape;
        private readonly Timber timber;
        private readonly RoofCover cover;

        public SteepRoof(Shape shape, Timber timber)
        {
            (this.shape, this.timber, cover) = (shape, timber, RoofCovers.Of(timber.Tier));
        }

        // How far out of the roof's line the covering's face lies, between its high edges and its low ones; straw lies flat beside a hip.
        private float Out => timber.Tier == Tier.Wood ? 0.13f : cover.Highest - (timber.Tier == Tier.Darkwood || timber.Tier == Tier.Timberwood ? 0.1f : 0.07f);

        /// <summary>
        /// One stage, from half its width and height at the foot to those at the head. Its boards show from below only where they are
        /// asked for; the last one runs to a point.
        /// </summary>
        public void Stage(Vector2 foot, Vector2 head, bool boards, bool point)
        {
            Vector2 way = (head - foot).normalized;
            Vector3 up = new Vector3(0f, way.y, way.x), out_ = new Vector3(0f, -way.x, way.y);
            Vector2 middle = (foot + head) * 0.5f;
            Vector3 origin = new Vector3(0f, middle.y, middle.x) - out_ * Out;
            float length = Vector2.Distance(foot, head), step = cover.Step(tile);
            float share = length / (Mathf.Max(1, Mathf.RoundToInt(length / (step * Closer))) * step), half = Mathf.Ceil((foot.x + 0.2f) / Wide) * Wide;
            for (int i = 0; i < 4; i++)
            {
                int turn = i;
                Vector3 Way(Vector3 v) => Quarter(v, turn);
                RoofPlane side = new RoofPlane(shape, RoofShapes.Each(new Frame(origin, new Vector3(1f, 0f, 0f), up, out_), Way), length)
                {
                    LeftSide = false, RightSide = false, Half = half, Share = share, Peak = point, Bare = !boards, Hair = RoofShapes.Hair,
                };
                cover.Lay(side.Cut(Vector3.zero, Way(new Vector3(1f, 0f, -1f))).Cut(Vector3.zero, Way(new Vector3(-1f, 0f, -1f))), tile);
                Lining(side);
            }
        }

        // The boards' upper side: seen between the shingles' points and beside the hips.
        private void Lining(RoofPlane side)
        {
            const float z = RoofDeck.Top;
            side.Face(timber.Tier == Tier.Darkwood ? timber.Frame : timber.Board, new Vector3(0f, 0f, 1f), new Vector3(0f, 1f, 0f), new Vector3(-side.Half, side.Low, z), new Vector3(side.Half, side.Low, z), new Vector3(side.Half, side.High, z), new Vector3(-side.Half, side.High, z));
        }

        /// <summary>The four timbers over the hips of a stage, this thick, from their foot a little past the covering's.</summary>
        public void Hips(Vector2 foot, Vector2 head, float thick, float past)
        {
            Vector2 way = (head - foot).normalized, low = foot - way * past;
            for (int i = 0; i < 4; i++)
            {
                Vector3 in_ = Quarter(new Vector3(-0.5f, 0f, -0.5f), i) * Rooted, a = Quarter(new Vector3(low.x, low.y, low.x), i) + in_, b = Quarter(new Vector3(head.x, head.y, head.x), i) + in_;
                // Two that face each other cross at the point: not in one plane.
                shape.Beam(a, b, thick + Rooted, thick + i / 2 * 0.004f, cover.Verge, thick * 0.2f, Quarter(new Vector3(1f, 0f, -1f), i));
            }
        }

        /// <summary>What stands on the point: a collar over the ends of the hips, a ball and a spike, turned of one piece.</summary>
        public void Finial(float foot, float thick, float high)
        {
            Vector2[] outline =
            {
                new Vector2(0.9f, 0f), new Vector2(1.35f, 0.03f), new Vector2(1.35f, 0.12f), new Vector2(0.75f, 0.18f), new Vector2(0.62f, 0.3f), new Vector2(1.05f, 0.38f),
                new Vector2(1.05f, 0.46f), new Vector2(0.45f, 0.55f), new Vector2(0f, 1f),
            };
            shape.Lathe(Frame.At(0f, foot, 0f), System.Array.ConvertAll(outline, p => new Vector2(p.x * thick, p.y * high)), cover.Verge, 8);
        }

        // Turned a quarter at a time: the front (+z) goes to +x.
        private static Vector3 Quarter(Vector3 v, int times)
        {
            for (int i = 0; i < times; i++)
                v = new Vector3(v.z, v.y, -v.x);
            return v;
        }
    }
}
