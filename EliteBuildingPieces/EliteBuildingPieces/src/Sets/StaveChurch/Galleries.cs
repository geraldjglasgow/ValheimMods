using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood;
using EliteBuildingPieces.Sets.Roofing;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// The open gallery round a stave church, on the frame of a wall 2 m square: two round arches on turned columns over a breastwork
    /// of St Andrew's crosses. A half column stands at either end, so any number of bays run on; the post is for the corners,
    /// where it takes both halves in, and for a free end. The brace is one great cross alone, to go between two posts.
    /// </summary>
    public static class Galleries
    {
        // Heights over the piece's middle: the breastwork's rail, where the arches spring, and the plate over them.
        internal const float Foot = -1f, Rail = -0.25f, Spring = 0.42f, Plate = 0.85f, Top = 1f;
        internal const float Thick = 0.088f;
        private const float Deep = 0.2f, High = 0.13f, End = 1f + 0.0011f, Behind = 0.0016f, Off = 0.003f;

        // The arches: half their opening, their edge band, and how deep band and panel are.
        internal const float Open = 0.35f;
        private const float Band = 0.065f, BandDeep = 0.17f, PanelDeep = 0.1f;
        private const int Parts = 8;

        public static void Bay(Shape s, Timber t)
        {
            Lying(s, t, Foot + High * 0.5f, High, Deep);
            Lying(s, t, Rail - High * 0.5f, High, Deep + 0.02f);
            Lying(s, t, (Plate + Top) * 0.5f, Top - Plate, Deep + 0.04f);
            Uprights(s, t);
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                Cross(s, t, new Vector3(x, (Foot + Rail) * 0.5f, 0f), new Vector2(0.42f, (Rail - Foot) * 0.5f - High + 0.01f), 0.1f, 0.085f);
                foreach (float side in new[] { 0f, 180f })
                    Arch(s, t, Frame.At(x, 0f, 0f).TurnY(side));
            }
            Collide(s);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, Top, 0f);
                s.Snap("bottom", x, Foot, 0f);
            }
        }

        // The timbers along the bay reach a hair past its ends, what stands between them ends before: an eave over it, or a wall, lies in a
        // plane between them, and no light comes in where two bays meet.
        private static void Lying(Shape s, Timber t, float y, float high, float deep) =>
            s.Add(Joints.Edged(new Vector3(deep, End * 2f, high), 0.02f), Frame.At(0f, y, 0f).TurnZ(90f).TurnY(90f), Heavy(t));

        /// <summary>The wood of the squared timbers; core wood's are hewn from the log.</summary>
        internal static Swatch Heavy(Timber t) => t.Round ? Plain.Under(t) : Woodwork.Heavy(t);

        // The arches' bands stand out from the panels between them.
        private static Swatch Bands(Timber t) => t.Tier == Tier.Timberwood || t.Tier == Tier.Yggdrasil ? Plain.Trim(t) : Heavy(t);

        // Under the rail square, over it turned: one in the middle, a half at either end.
        private static void Uprights(Shape s, Timber t)
        {
            Vector2[] outline = Turned.Column(Spring - Rail, Thick);
            const float low = Foot + High - 0.01f, high = Rail - High + 0.01f, wide = 0.17f;
            s.Add(Joints.Edged(new Vector3(wide, high - low, wide), 0.02f), Frame.At(0f, (low + high) * 0.5f, 0f), Heavy(t));
            Turned.Whole(s, Frame.At(0f, Rail, 0f), outline, t.Board, 10);
            foreach (float turn in new[] { 0f, 180f })
            {
                Frame side = Frame.Identity.TurnY(turn);
                s.Box(side.Move(End - Behind - wide * 0.27f, (low + high) * 0.5f, 0f), new Vector3(wide * 0.54f, high - low, wide), Heavy(t));
                Turned.Half(s, side.Move(End - Behind, Rail, 0f), outline, t.Board, 10);
                float over = Plate - Spring + 0.01f;
                s.Box(side.Move(End - Behind - 0.03f, Spring + over * 0.5f, 0f), new Vector3(0.06f, over, PanelDeep - 0.004f), t.Board);
            }
        }

        /// <summary>Two timbers halved together, a boss over the joint on both sides; reach is half its width and height.</summary>
        private static void Cross(Shape s, Timber t, Vector3 middle, Vector2 reach, float wide, float deep)
        {
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3 to = new Vector3(reach.x, reach.y * way, 0f);
                s.Add(Joints.Edged(new Vector3(wide, to.magnitude * 2f, way > 0f ? deep : deep - 0.012f), wide * 0.15f), Frame.Between(middle - to, middle + to, new Vector3(0f, 0f, 1f)), t.Board);
            }
            s.Box(Frame.At(middle).TurnZ(45f), new Vector3(wide * 0.8f, wide * 0.8f, deep + 0.045f), Plain.Trim(t));
        }

        // One side of an arch, seen from -z: the panel over it, its band standing out, and half its underside.
        internal static void Arch(Shape s, Timber t, Frame at)
        {
            RoofPlane face = new RoofPlane(s, at, 2f);
            Vector2 size = new Vector2(Plate - Spring + 0.01f, 1f), place = t.Board.Place(size.x, size.y, s.Random);
            Vector2 On(Vector3 c) => t.Board.At(c.y - Spring, c.x + 0.5f, size, place);
            void Front(float z, params Vector2[] corners) =>
                face.Face(t.Board.Look, new Vector3(0f, 0f, -1f), On, System.Array.ConvertAll(corners, c => new Vector3(c.x, c.y, -z)));
            foreach (float side in new[] { 1f, -1f })
                Front(PanelDeep * 0.5f, new Vector2(side * 0.5f, Spring), new Vector2(side * 0.5f, Plate + 0.01f), new Vector2(side * (Open + Band * 0.5f), Plate + 0.01f), new Vector2(side * (Open + Band * 0.5f), Spring));
            for (int i = 0; i < Parts; i++)
            {
                (Vector2 a, Vector2 b) = (Round(i), Round(i + 1));
                Vector2 low = a * (Open + Band * 0.5f), next = b * (Open + Band * 0.5f), up = new Vector2(0f, Spring);
                Front(PanelDeep * 0.5f, low + up, next + up, new Vector2(next.x, Plate + 0.01f), new Vector2(low.x, Plate + 0.01f));
                Rim(face, Bands(t), a, b, up, i);
            }
        }

        private static Vector2 Round(int i) => new Vector2(-Mathf.Cos(i * Mathf.PI / Parts), Mathf.Sin(i * Mathf.PI / Parts));

        // One length of the band: its face, the edge over it and its underside as far as the middle.
        private static void Rim(RoofPlane face, Swatch swatch, Vector2 a, Vector2 b, Vector2 middle, int i)
        {
            const float z = BandDeep * -0.5f, outside = Open + Band, pace = 0.14f;
            Vector2 size = new Vector2(pace * Parts, 0.3f), mid = (a + b).normalized;
            Vector3 At(Vector2 way, float radius, float depth) => new Vector3(way.x * radius + middle.x, way.y * radius + middle.y, depth);
            void Lay(Vector3 normal, float at, (float Radius, float Depth) from, (float Radius, float Depth) to)
            {
                float wide = Mathf.Abs(to.Radius - from.Radius) + Mathf.Abs(to.Depth - from.Depth);
                Vector3[] corners = { At(a, from.Radius, from.Depth), At(b, from.Radius, from.Depth), At(b, to.Radius, to.Depth), At(a, to.Radius, to.Depth) };
                Vector2[] map = { swatch.At(i * pace, at, size, Vector2.zero), swatch.At((i + 1) * pace, at, size, Vector2.zero), swatch.At((i + 1) * pace, at + wide, size, Vector2.zero), swatch.At(i * pace, at + wide, size, Vector2.zero) };
                face.Shape.Part(swatch.Look).Polygon(System.Array.ConvertAll(corners, face.At.Point), map, face.At.Way(normal));
            }
            Lay(new Vector3(0f, 0f, -1f), 0f, (Open, z), (outside, z));
            Lay(mid, Band, (outside, z), (outside, PanelDeep * -0.5f));
            Lay(mid * -1f, Band * 2f, (Open, z), (Open, 0f));
        }

        // The breastwork, the columns and the plate: one can look and shoot through the arches.
        private static void Collide(Shape s)
        {
            s.Collider(Frame.At(0f, (Foot + Rail) * 0.5f, 0f), new Vector3(2f, Rail - Foot, Deep), true);
            s.Collider(Frame.At(0f, (Spring + Open + Top) * 0.5f, 0f), new Vector3(2f, Top - Spring - Open, Deep), true);
            foreach (float x in new[] { -1f, 0f, 1f })
                s.Collider(Frame.At(x * 0.94f, (Rail + Spring + Open) * 0.5f, 0f), new Vector3(x == 0f ? 0.24f : 0.12f, Spring + Open - Rail, 0.2f), true);
        }

        /// <summary>The gallery's post, 2 m high: the bays' own column half as thick again between two square blocks.</summary>
        public static void Post(Shape s, Timber t)
        {
            const float wide = 0.3f, thick = Thick * 1.4f, over = 0.004f;
            float low = Rail + 0.03f, high = Spring + 0.1f;
            s.Box(Frame.At(0f, (Foot + Off + low) * 0.5f, 0f), new Vector3(wide, low - Foot - Off, wide), Heavy(t), 1, 0.03f);
            // A hair higher than the plates of the bays, which cross in it.
            s.Box(Frame.At(0f, (high + Top + over) * 0.5f, 0f), new Vector3(wide, Top + over - high, wide), Heavy(t), 1, 0.03f);
            Turned.Whole(s, Frame.At(0f, low, 0f), Turned.Column(high - low, thick), t.Board, 12);
            foreach (float y in new[] { Foot + 0.09f, low - 0.08f, Top - 0.075f })
                s.Box(Frame.At(0f, y, 0f), new Vector3(wide + 0.045f, 0.075f, wide + 0.045f), Plain.Trim(t), 0, 0.015f);
            s.Collider(Frame.Identity, new Vector3(wide, Top - Foot, wide), true);
            s.Snap("top", 0f, Top, 0f);
            s.Snap("bottom", 0f, Foot, 0f);
        }

        /// <summary>One great cross between two posts 2 m apart, 1 m high; its ends stand in the posts.</summary>
        public static void Brace(Shape s, Timber t)
        {
            const float wide = 0.2f, deep = 0.17f;
            Vector2 reach = new Vector2(0.94f, 0.43f);
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3 to = new Vector3(reach.x, reach.y * way, 0f);
                Woodwork.Post(s, t, to * -1f, to, wide, way > 0f ? deep : deep - 0.014f);
                s.Collider(Frame.Between(to * -1f, to, new Vector3(0f, 0f, 1f)), new Vector3(wide, to.magnitude * 2f, deep), true);
            }
            // A turned boss right through the joint, the same from both sides.
            Vector2[] half = { new Vector2(0f, 0.135f), new Vector2(0.07f, 0.115f), new Vector2(0.1f, 0.1f), new Vector2(0.11f, 0.125f), new Vector2(0.145f, 0.125f), new Vector2(0.17f, 0.1f) };
            s.Lathe(Frame.Identity.TurnX(90f), half.Select(p => new Vector2(p.x, -p.y)).Concat(half.Reverse()).ToArray(), Plain.Trim(t), 12);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 0.5f, 0f);
                s.Snap("bottom", x, -0.5f, 0f);
            }
        }
    }
}
