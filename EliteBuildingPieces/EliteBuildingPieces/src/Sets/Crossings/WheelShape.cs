using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The waterwheel: a bucketed wheel 4 m across, seen face on, its axle on two log trestles that stand on the bed 0.2 m
    /// under its lowest paddle and go on 1.5 m into it. The wheel (<see cref="Wheel"/>: rims, spokes, buckets, axle and the
    /// peg gear at the bank's end) is a part of its own that <see cref="WaterWheel"/> turns; its colliders are a still ring
    /// of boxes in the piece, so nobody is dragged round and every peer collides with the same thing.
    /// </summary>
    public static class WheelShape
    {
        public const string Wheel = "wheel";

        /// <summary>The axle's height over the piece's foot, and the paddles' reach from it.</summary>
        public const float Axle = 2.2f, Radius = 2f;

        // The windmill's own moving timber, pale and dark, its grain up the texture: the wheel looks made by the same hands.
        private static readonly Look Mill = Look.Of("windmill", "WindmillPopeller_mat");
        private static readonly Swatch Pale = new Swatch(Mill, Rect.MinMaxRect(0.01f, 0.02f, 0.165f, 0.98f), true, 3f, 0.45f);
        private static readonly Swatch Dark = new Swatch(Mill, Rect.MinMaxRect(0.665f, 0.02f, 0.99f, 0.98f), true, 2.6f, 0.85f);

        private const int Parts = 12;
        private const float RimSide = 0.43f, RimMiddle = 1.72f, RimDeep = 0.25f, RimThick = 0.12f, Stand = 0.86f, Foot = -1.5f;

        public static void Build(Shape s)
        {
            foreach (float z in new[] { -Stand, Stand })
                Trestle(s, z);
            foreach (float x in new[] { -0.72f, 0.72f })
                BridgePostShape.Timber(s, new Vector3(x, 0.03f, -Stand - 0.22f), new Vector3(x, 0.03f, Stand + 0.22f), 0.09f);
            Turning(s.Node(Wheel, Frame.At(0f, Axle, 0f)));
            for (int i = 0; i < 4; i++)
                s.Collider(Frame.At(0f, Axle, 0f).TurnZ(45f * i), new Vector3(Radius * 1.84f, Radius * 0.77f, 0.98f), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, 0f, 1f);
                s.Snap("bottom", x, 0f, -1f);
            }
            s.Snap("center", 0f, 0f, 0f);
        }

        // ---- The trestles ----

        private static void Trestle(Shape s, float z)
        {
            float out_ = Mathf.Sign(z);
            foreach (float x in new[] { -1f, 1f })
            {
                Vector3 foot = new Vector3(x * 1.08f, Foot, z), head = new Vector3(x * 0.17f, Axle - 0.1f, z);
                BridgePostShape.Timber(s, foot, head, 0.125f);
                Frame leg = Frame.Between(foot, head, new Vector3(0f, 0f, 1f));
                s.Collider(leg, new Vector3(0.24f, Vector3.Distance(foot, head), 0.24f), true);
            }
            s.Beam(new Vector3(-0.78f, 0.86f, z + out_ * 0.13f), new Vector3(0.78f, 0.9f, z + out_ * 0.13f), 0.17f, 0.09f, Dark);
            BridgePostShape.Timber(s, new Vector3(-1.05f, 0.03f, z), new Vector3(1.05f, 0.03f, z), 0.1f);
            Bearing(s, z);
        }

        // A block the axle lies in, held down by an iron strap.
        private static void Bearing(Shape s, float z)
        {
            s.Box(Frame.At(0f, Axle - 0.05f, z), new Vector3(0.56f, 0.34f, 0.27f), Dark, 0, 0.03f);
            Vector3[] strap = new Vector3[7];
            for (int i = 0; i < strap.Length; i++)
            {
                float a = Mathf.PI * i / (strap.Length - 1);
                strap[i] = new Vector3(Mathf.Cos(a) * 0.17f, Axle + 0.09f + Mathf.Sin(a) * 0.13f, z);
            }
            for (int i = 0; i + 1 < strap.Length; i++)
                s.Beam(strap[i], strap[i + 1], 0.035f, 0.13f, Swatches.Iron, 0f);
            s.Collider(Frame.At(0f, Axle, z), new Vector3(0.56f, 0.44f, 0.27f), true);
        }

        // ---- The wheel, round its own middle, the axle along z ----

        private static void Turning(Shape w)
        {
            foreach (float z in new[] { -RimSide, RimSide })
            {
                for (int i = 0; i < Parts; i++)
                    Felloe(w, Frame.At(0f, 0f, z + w.Vary(-0.008f, 0.008f)).TurnZ(360f / Parts * i));
                for (int i = 0; i < Parts / 2; i++)
                    Spoke(w, Frame.At(0f, 0f, z).TurnZ(720f / Parts * i));
            }
            for (int i = 0; i < Parts; i++)
                Bucket(w, Frame.Identity.TurnZ(360f / Parts * i));
            BridgePostShape.Timber(w, new Vector3(0f, 0f, -1.3f), new Vector3(0f, 0f, 1.12f), 0.12f);
            BridgePostShape.Timber(w, new Vector3(0f, 0f, -0.58f), new Vector3(0f, 0f, 0.58f), 0.29f);
            foreach (float z in new[] { -0.53f, 0.53f })
                Band(w, z);
            Gear(w);
        }

        // One of the curved timbers a rim is made of, mitred to the next.
        private static void Felloe(Shape w, Frame at)
        {
            const float half = 180f / Parts * Mathf.Deg2Rad;
            float deep = RimDeep + w.Vary(-0.012f, 0.012f);
            Vector3 size = new Vector3(2f * (RimMiddle + deep * 0.5f) * Mathf.Tan(half), deep, RimThick);
            Solid timber = Solid.Box(size);
            foreach (float side in new[] { -1f, 1f })
            {
                timber.Cut(new Vector3(0f, -RimMiddle, 0f), new Vector3(side * Mathf.Cos(half), -Mathf.Sin(half), 0f));
                foreach (float up in new[] { -1f, 1f })
                    timber.Cut(new Vector3(0f, up * (deep * 0.5f - 0.02f), side * RimThick * 0.5f), new Vector3(0f, up, side));
            }
            w.Add(timber, at.Move(0f, RimMiddle, 0f), Pale, 0);
        }

        private static void Spoke(Shape w, Frame at) =>
            w.Box(at.Move(0f, 0.9f, 0f), new Vector3(0.15f, 1.5f, 0.1f), Dark, 1, 0.018f);

        // A paddle out past the rims, leaning back to hold the water, and the floor board behind it.
        private static void Bucket(Shape w, Frame at)
        {
            Frame paddle = at.TurnZ(180f / Parts).Move(0f, 1.74f, 0f).TurnZ(16f);
            w.Box(paddle, new Vector3(0.065f, 0.52f + w.Vary(-0.02f, 0.02f), 1.02f + w.Vary(-0.03f, 0.03f)), Dark, 2, 0.014f);
            w.Box(at.Move(0f, 1.57f, 0f), new Vector3(0.83f, 0.055f, 2f * RimSide - 0.04f), Pale, 2);
        }

        private static void Band(Shape w, float z) =>
            w.Lathe(new Frame(new Vector3(0f, 0f, z), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f), new Vector3(0f, -1f, 0f)),
                new[] { new Vector2(0.27f, -0.045f), new Vector2(0.315f, -0.045f), new Vector2(0.315f, 0.045f), new Vector2(0.27f, 0.045f) }, Swatches.Iron, 10);

        // Where a mill's shaft would take the wheel's turning from.
        private static void Gear(Shape w)
        {
            BridgePostShape.Timber(w, new Vector3(0f, 0f, -1.27f), new Vector3(0f, 0f, -1.12f), 0.3f);
            for (int i = 0; i < 8; i++)
                w.Box(Frame.At(0f, 0f, -1.195f).TurnZ(45f * i + 10f).Move(0f, 0.34f, 0f), new Vector3(0.075f, 0.2f, 0.075f), Pale, 1);
        }
    }
}

