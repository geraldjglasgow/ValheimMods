using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// Half a wooden floor tile, sawn from corner to corner on the frame of the game's black marble triangle: the tile's middle at
    /// the origin, the right angle at +x +z. Boards, bearers and what holds them lie where they do in each wood's whole
    /// tile, at the wood floors' height.
    /// </summary>
    public static class DiagonalFloors
    {
        private const float Top = 0.081f, Thick = 0.1f, Past = 0.1f;

        /// <summary>The tile's two sides, and the cut.</summary>
        private static readonly (Vector3 At, Vector3 Off)[] tile = Sides(0f);

        // For what lies in or under the boards: its sawn ends just inside theirs, not in one plane with them.
        private static readonly (Vector3 At, Vector3 Off)[] inside = Sides(0.004f);

        private static (Vector3 At, Vector3 Off)[] Sides(float in_) => new[]
        {
            (new Vector3(1f - in_, 0f, 0f), new Vector3(1f, 0f, 0f)), (new Vector3(0f, 0f, 1f - in_), new Vector3(0f, 0f, 1f)), (new Vector3(in_, 0f, in_), new Vector3(-1f, 0f, -1f)),
        };

        public static void Floor(Shape s, Timber t)
        {
            if (t.Tier == Tier.Ashwood)
                Slanted(s, t);
            else
                Straight(s, t, Joints(t));
            foreach (float z in t.Tier == Tier.Finewood || t.Tier == Tier.Yggdrasil ? new[] { -0.62f, 0.62f } : t.Tier == Tier.Timberwood ? new[] { -0.6f, 0.6f } : new[] { 0.05f })
                Bearer(s, t, z);
            Colliders(s, 0.032f, 0.13f, true);
            foreach ((float x, float z) in new[] { (1f, 1f), (1f, -1f), (-1f, 1f) })
                s.Snap("corner", x, 0f, z);
        }

        /// <summary>
        /// The triangle's colliders, their middle at this height: a box along the cut, for the wall that stands on it, and squares
        /// that fill the rest.
        /// </summary>
        public static void Colliders(Shape s, float middle, float high, bool leaky)
        {
            const float strip = 0.3f;
            s.Collider(Along(middle, strip * 0.5f), new Vector3(Diagonal.Half * 2f - strip * 2f, high, strip), leaky);
            foreach ((float x, float z, float wide) in new[] { (0.5f, 0.5f, 1f), (0.75f, -0.25f, 0.5f), (-0.25f, 0.75f, 0.5f), (0.875f, -0.625f, 0.25f), (-0.625f, 0.875f, 0.25f) })
                s.Collider(Frame.At(x, middle, z), new Vector3(wide, high, wide), leaky);
        }

        // Along the cut (x), this far in from it.
        private static Frame Along(float y, float in_) => Frame.At(0f, y, 0f).TurnY(45f).Move(0f, 0f, in_);

        // Where the whole tile's boards meet.
        private static float[] Joints(Timber t)
        {
            if (t.Tier == Tier.Timberwood)
                return new[] { -1f, -0.58f, -0.21f, 0.2f, 0.6f, 1f };
            if (t.Round)
                return new[] { -1f, -0.48f, -0.01f, 0.53f, 1f };
            int count = t.Tier == Tier.Finewood ? 7 : t.Tier == Tier.Yggdrasil ? 5 : 4;
            float[] joints = new float[count + 1];
            for (int i = 0; i <= count; i++)
                joints[i] = 2f * i / count - 1f;
            return joints;
        }

        private static void Straight(Shape s, Timber t, float[] joints)
        {
            for (int i = 0; i + 1 < joints.Length; i++)
            {
                float wide = joints[i + 1] - joints[i], x = joints[i] + wide * 0.5f;
                // The game's plain floors reach a centimetre over their tile: they lie over this one.
                if (t.Tier == Tier.Wood)
                    Plank(s, new Vector3(x, Top - 0.002f - Thick * 0.5f, 0f), new Vector3(wide, Thick, 2f + Past), false);
                else if (t.Round)
                    HalfLog(s, t, x, wide, 0.24f + s.Vary(-0.02f, 0.02f));
                else
                    Board(s, t.Board, Frame.At(x, Top - s.Vary(0f, 0.005f), 0f).TurnX(90f), wide, t.Tier == Tier.Timberwood ? 0.118f : Thick);
            }
        }

        // Its upper face at the frame's origin, its length along the frame's y.
        private static void Board(Shape s, Swatch swatch, Frame at, float wide, float thick)
        {
            Frame middle = at.Move(0f, 0f, thick * 0.5f);
            s.Add(Diagonal.Sawn(middle, new Vector3(wide, 3f + Past, thick), 0.018f, tile), middle, swatch);
        }

        // The ashwood floor's boards lie on the slant: here along the cut.
        private static void Slanted(Shape s, Timber t)
        {
            const float wide = Diagonal.Half / 4f;
            for (int i = 0; i < 4; i++)
            {
                Frame at = Along(Top - s.Vary(0f, 0.005f), wide * (i + 0.5f));
                Board(s, t.Board, new Frame(at.Origin, at.Z * -1f, at.X, at.Y * -1f), wide, Thick);
            }
        }

        // The game's own plank, sawn: past the tile's sides its rounded ends go too, so none leaves a hole. Its thickness lies along its x, its length along its z.
        private static void Plank(Shape s, Vector3 middle, Vector3 size, bool across)
        {
            Hewn plank = Hewn.From("woodwall", "New/high/plank", Looks.Planks)
                .Map(p => middle + (across ? new Vector3(p.z * size.x, p.x * size.y, p.y * size.z) : new Vector3(p.y * size.x, p.x * size.y, p.z * size.z)));
            foreach ((Vector3 at, Vector3 off) in across ? inside : tile)
                plank.Cut(at, off, Swatches.Plank);
            plank.Lay(s);
        }

        // Half a log, flat side up; where the cut goes through it a slice of its pale heart shows.
        private static void HalfLog(Shape s, Timber t, float x, float wide, float deep)
        {
            const float flat = 0.05f, slice = 0.004f;
            Vector3 cut = new Vector3(-1f, 0f, -1f), out_ = new Vector3(slice, 0f, slice), in_ = out_ * 2f;
            Frame top = Frame.At(x, Top - flat * 0.5f, 0f).TurnX(90f), body = Frame.At(x, Top - flat - (deep - flat) * 0.5f + 0.004f, 0f).TurnX(90f);
            s.Add(Diagonal.Sawn(top, new Vector3(wide, 3f, flat), 0.014f, tile), top, t.Board);
            foreach (bool heart in new[] { false, true })
            {
                Solid half = Diagonal.Sawn(body, new Vector3(wide, 3f, deep - flat), 0f, inside[0], inside[1], (heart ? out_ : in_, cut));
                if (heart)
                    half.Cut(Joinery.Into(body, in_ - body.Origin), Joinery.Into(body, cut * -1f));
                foreach (float way in new[] { -1f, 1f })
                {
                    half.Cut(new Vector3(way * wide * 0.5f, 0f, (deep - flat) * -0.1f), new Vector3(way, 0f, 0.55f));
                    half.Cut(new Vector3(way * wide * 0.32f, 0f, (deep - flat) * 0.4f), new Vector3(way * 0.45f, 0f, 1f));
                }
                s.Add(half, body, heart ? t.Frame.End : t.Frame);
            }
        }

        // The beam under the boards, and what is let into them over it.
        private static void Bearer(Shape s, Timber t, float z)
        {
            if (t.Tier == Tier.Wood)
            {
                Plank(s, new Vector3(0f, -0.065f, z), new Vector3(2f + Past, 0.15f, 0.32f), true);
                return;
            }
            if (t.Round)
                return;
            bool dvergr = t.Tier == Tier.Yggdrasil, pale = dvergr || t.Tier == Tier.Timberwood;
            float wide = dvergr || t.Tier == Tier.Darkwood ? 0.34f : t.Tier == Tier.Timberwood ? 0.2f : 0.23f;
            Frame at = Frame.At(0f, Top - Thick - 0.05f, z);
            s.Add(Diagonal.Sawn(at, new Vector3(3f, 0.14f, wide), 0.025f, inside), at, pale ? t.Board : t.Frame, 0);
            if (dvergr || t.Tier == Tier.Finewood)
                Key(s, t, z, dvergr);
            else if (t.Tier == Tier.Timberwood)
                Pegs(s, Joints(t), z, Swatches.DarkTrim, 0.055f, 0.004f);
        }

        // Finewood's oak keys and the dvergr's straps, a hair proud of the boards, as in the whole tiles.
        private static void Key(Shape s, Timber t, float z, bool dvergr)
        {
            const float proud = 0.006f;
            Frame at = Frame.At(0f, Top + proud - 0.02f, z);
            s.Add(Diagonal.Sawn(at, new Vector3(3f, 0.04f, dvergr ? 0.15f : 0.12f), 0f, inside), at, dvergr ? Dvergr.Metal : t.Frame, 0);
            if (!dvergr)
            {
                Pegs(s, Joints(t), z, t.Board, 0.04f, proud);
                return;
            }
            float[] joints = Joints(t);
            for (int i = 0; i + 1 < joints.Length; i++)
            {
                float x = (joints[i] + joints[i + 1]) * 0.5f;
                if (x + z > 0.06f)
                    s.Lathe(Frame.At(x, Top + proud, z), new[] { new Vector2(0.04f, -0.002f), new Vector2(0f, 0.014f) }, Dvergr.Metal, 4);
            }
        }

        // One peg to each board that is long enough to reach there.
        private static void Pegs(Shape s, float[] joints, float z, Swatch swatch, float wide, float proud)
        {
            for (int i = 0; i + 1 < joints.Length; i++)
            {
                float x = (joints[i] + joints[i + 1]) * 0.5f;
                if (x + z > 0.08f)
                    s.Box(Frame.At(x, Top + proud, z), new Vector3(wide, 0.014f, wide), swatch, 0);
            }
        }
    }
}
