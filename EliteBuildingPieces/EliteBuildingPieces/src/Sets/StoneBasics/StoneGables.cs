using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StoneBasics
{
    /// <summary>
    /// The gables of every stone for the three roof slopes, on the wood ones' frames: upright (the pivot at the middle of the
    /// foot, the tall side at x +1), the same turned over to fill what is left above a slope, and the peak that closes a
    /// gable under the ridge, whose two copings cross where the wood pieces' beams do. As thick as the stone's walls.
    /// </summary>
    public static class StoneGables
    {
        // How far under the line the wall ends, inside the coping, which hides the cut.
        private const float Hidden = 0.06f, Storey = 2f;

        // The coping's foot reaches a little below the gable, over the wall it stands on; an inverted one is level with its top.
        private const float Foot = -0.13f, LevelFoot = 0.004f;

        public static void Low(Shape s, Mason m) => Upright(s, m, 1f);
        public static void Mid(Shape s, Mason m) => Upright(s, m, 2f);
        public static void Steep(Shape s, Mason m) => Upright(s, m, 4f);

        public static void LowInverted(Shape s, Mason m) => Inverted(s, m, 1f, 1.25f);
        public static void MidInverted(Shape s, Mason m) => Inverted(s, m, 2f, 2.25f);
        public static void SteepInverted(Shape s, Mason m) => Inverted(s, m, 4f, 0f);

        public static void LowPeak(Shape s, Mason m) => Peak(s, m, 0.5f);
        public static void MidPeak(Shape s, Mason m) => Peak(s, m, 1f);
        public static void SteepPeak(Shape s, Mason m) => Peak(s, m, 2f);

        private static void Upright(Shape s, Mason m, float rise)
        {
            Sloped(s, m, Frame.Identity, rise, Coping.Roof, Foot);
            Ashlar.Snaps(s, m, "top", 1f, rise);
            Ashlar.Snaps(s, m, "bottom", 1f, 0f);
            Ashlar.Snaps(s, m, "bottom", -1f, 0f);
        }

        // Turned over about x, as the game turns its own.
        private static void Inverted(Shape s, Mason m, float rise, float top)
        {
            Sloped(s, m, Frame.At(0f, top, 0f).TurnX(180f), rise, Coping.Soffit, LevelFoot);
            Ashlar.Snaps(s, m, "bottom", 1f, top - rise);
            Ashlar.Snaps(s, m, "top", -1f, top);
            Ashlar.Snaps(s, m, "top", 1f, top);
        }

        private static void Sloped(Shape s, Mason m, Frame piece, float rise, Band band, float foot)
        {
            Vector2 from = new Vector2(-1f, 0f), to = new Vector2(1f, rise);
            Body(s, m, piece, rise, new Saw(-1f, -Hidden, new Vector3(-rise, 2f, 0f)));
            Coping.Lay(s, m, piece, from, to, Ashlar.Deep(m), band, foot);
            Coping.Boxes(s, piece, from, to, Ashlar.BoxDeep(m), band);
        }

        private static void Peak(Shape s, Mason m, float high)
        {
            Body(s, m, Frame.Identity, high, new Saw(-1f, -Hidden, new Vector3(-high, 1f, 0f)), new Saw(1f, -Hidden, new Vector3(high, 1f, 0f)));
            Vector2 from = new Vector2(-1f, 0f), to = new Vector2(0f, high);
            foreach (Frame half in new[] { Frame.Identity, Frame.Identity.TurnY(180f) })
            {
                Coping.Lay(s, m, half, from, to, Ashlar.Deep(m), Coping.Roof, Foot);
                Coping.Boxes(s, half, from, to, Ashlar.BoxDeep(m), Coping.Roof);
            }
            Apex(s, m, high);
            Ashlar.Snaps(s, m, "bottom", 1f, 0f);
            Ashlar.Snaps(s, m, "bottom", -1f, 0f);
            Ashlar.Snaps(s, m, "top", 0f, high);
        }

        // The stone that sits astride the ridge and covers the joint of the two copings.
        private static void Apex(Shape s, Mason m, float high)
        {
            const float half = 0.2f, fall = 0.1f;
            float deep = Ashlar.Deep(m) * 0.5f + Coping.Roof.Out + 0.03f;
            float bottom = high - 0.16f, top = high + Coping.Roof.Above * Mathf.Sqrt(1f + high * high) + 0.12f;
            if (m.Sawn)
                Ashlar.Block(s, m, Frame.Identity, new Vector3(-half, bottom, -deep), new Vector3(half, top, deep),
                    new Saw(0f, top, new Vector3(fall, half, 0f)), new Saw(0f, top, new Vector3(-fall, half, 0f)));
            else
                m.Block().Scale(half * 2f, top - bottom, deep * 2f).Move(0f, (bottom + top) * 0.5f, 0f).Lay(s);
        }

        // The wall under the slope: courses of sawn blocks, or the big rough slab, a storey at a time.
        private static void Body(Shape s, Mason m, Frame piece, float rise, params Saw[] slopes)
        {
            if (m.Sawn)
            {
                float half = Ashlar.Deep(m) * 0.5f;
                Ashlar.Courses(s, m, piece, new Vector3(-1f, 0f, -half), new Vector3(1f, rise, half), slopes);
                return;
            }
            float mirror = 1f;
            for (float floor = 0f; floor < rise - 0.01f; floor += Storey)
            {
                Hewn block = rise - floor < 1.5f ? m.Long().Move(0f, floor + 0.5f, 0f) : m.Slab().Scale(mirror, 1f, 1f).Move(-1f, floor + 1f, 0f);
                foreach (Saw slope in slopes)
                    block.Cut(slope.At, slope.Off);
                block.Lay(s, piece);
                mirror = -mirror;
            }
        }
    }
}
