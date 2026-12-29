using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The sundial's and the moon dial's shape: a round table of stone on a hewn foot, 1 m high. The plate on top
    /// (<see cref="Plate"/>) is turned to the world's north however the piece stands, so its hour marks always fit the sun:
    /// each mark lies where the leaning edge of the metal fin throws its shadow at that hour (<see cref="Way"/>). The shadow
    /// itself (<see cref="Shade"/>) is a strip of the same stone in the dark, turned by <see cref="DialFace"/>. The moon
    /// dial has the hours of the night and a ring of eight moons with a pointer (<see cref="Moon"/>).
    /// </summary>
    public static class DialShape
    {
        /// <summary>The moving parts' names; the shadow and the moon's pointer are parts of the plate.</summary>
        public const string Plate = "plate", Shade = "shade", Moon = "moon";

        /// <summary>How many shapes of the moon the ring has.</summary>
        public const int Moons = 8;

        private const float Table = 0.88f, Thick = 0.13f, Raised = 0.035f, Foot = -0.12f, Lean = 30f;
        private const float Radius = 0.36f, ShadeLong = 0.31f;
        private const int Round = 20;

        /// <summary>What the fin and the marks are made of: what stands out on that stone, by that light.</summary>
        public static Metal Of(Tier tier, bool night) => night || tier == Tier.Marble ? Metal.Silver : Metal.Bronze;

        private static readonly Rect dark = Rect.MinMaxRect(0.05f, 0.05f, 0.35f, 0.3f);

        public static void Sundial(Shape s, Mason m) => Dial(s, m, false);

        public static void MoonDial(Shape s, Mason m) => Dial(s, m, true);

        /// <summary>
        /// The way a shadow lies on the plate at an hour (0 to 24), x east and z north: the light goes round an axis that leans
        /// 30 degrees up from the north, as the game's sun does, and the fin's edge lies along that axis. By night the moon
        /// stands where the sun was twelve hours before.
        /// </summary>
        public static Vector3 Way(float hour)
        {
            float a = (hour - 6f) * 15f * Mathf.Deg2Rad, up = Mathf.Sin(a) >= 0f ? 1f : -1f;
            return new Vector3(-Mathf.Cos(a) * up, 0f, Mathf.Sin(a) * up / Mathf.Sin(Lean * Mathf.Deg2Rad)).normalized;
        }

        private static void Dial(Shape s, Mason m, bool night)
        {
            float wide = night ? 0.52f : 0.44f;
            Pedestal(s, m, wide);
            Shape plate = s.Node(Plate, Frame.At(0f, Table + Thick, 0f));
            if (night)
                Ring(plate, m, wide);
            Face(plate, m, Radius, night, Of(m.Tier, night).Swatch);
            s.Snap("bottom", 0f, 0f, 0f);
        }

        // Foot, shaft and round table, all in the stone's own blocks but the table, which is turned.
        private static void Pedestal(Shape s, Mason m, float wide)
        {
            m.Sized(new Vector3(0.72f, 0.18f, 0.72f), 0.035f).Lay(s, Frame.At(0f, 0.08f, 0f));
            m.Sized(new Vector3(0.36f, 0.62f, 0.36f), 0.05f).Lay(s, Frame.At(0f, 0.46f, 0f));
            m.Sized(new Vector3(0.54f, 0.15f, 0.54f), 0.05f).Lay(s, Frame.At(0f, Table - 0.07f, 0f));
            Vector2[] edge = { new Vector2(0f, 0f), new Vector2(wide - 0.05f, 0f), new Vector2(wide, 0.045f), new Vector2(wide, Thick - 0.02f), new Vector2(wide - 0.02f, Thick) };
            s.Lathe(Frame.At(0f, Table, 0f), edge, m.Face, Round);
            s.Disc(Frame.At(0f, Table + Thick, 0f), wide - 0.02f, m.Face, Round);
            s.Collider(Frame.At(0f, 0.085f, 0f), new Vector3(0.72f, 0.17f, 0.72f));
            s.Collider(Frame.At(0f, Table * 0.5f, 0f), new Vector3(0.42f, Table, 0.42f));
            s.Collider(Frame.At(0f, Table + Thick * 0.5f, 0f), new Vector3(wide * 1.7f, Thick, wide * 1.7f));
        }

        // The plate's own frame: north along z, its underside on the table.
        private static void Face(Shape plate, Mason m, float radius, bool night, Swatch metal)
        {
            plate.Lathe(Frame.Identity, new[] { new Vector2(radius, -0.01f), new Vector2(radius, Raised - 0.01f), new Vector2(radius - 0.012f, Raised) }, m.Face, Round);
            plate.Disc(Frame.At(0f, Raised, 0f), radius - 0.012f, m.Face, Round);
            Vector3[] rim = Array.ConvertAll(new float[Round], _ => Vector3.zero);
            for (int i = 0; i < Round; i++)
                rim[i] = new Vector3(Mathf.Cos(i * Mathf.PI * 2f / Round), 0f, Mathf.Sin(i * Mathf.PI * 2f / Round)) * (radius - 0.03f) + new Vector3(0f, Raised, 0f);
            plate.Sweep(rim, _ => 0.008f, metal, 4, true);
            for (int i = 0; i <= 12; i++)
                Mark(plate, metal, (night ? 18f : 6f) + i, radius, i % 3 == 0);
            Fin(plate, metal);
            Shadow(plate, m, radius);
        }

        // Where the shadow crosses the rim at that hour; every third hour's mark is longer.
        private static void Mark(Shape plate, Swatch metal, float hour, float radius, bool main)
        {
            Vector3 way = Way(hour), foot = new Vector3(0f, 0f, Foot);
            float reach = Reach(way, radius - 0.045f), length = main ? 0.085f : 0.05f;
            Vector3 middle = foot + way * (reach - length * 0.5f) + new Vector3(0f, Raised, 0f);
            plate.Box(new Frame(middle, Vector3.Cross(Vector3.up, way), Vector3.up, way), new Vector3(main ? 0.026f : 0.017f, 0.014f, length), metal, 2);
        }

        /// <summary>How far the shadow strip is drawn out to end at the marks: the plate reaches further from the fin's foot to the north.</summary>
        public static float Stretch(Vector3 way) => Reach(way, Radius - 0.045f) / ShadeLong;

        // From the fin's foot along a way to a circle round the plate's middle.
        private static float Reach(Vector3 way, float radius)
        {
            float along = way.z * Foot;
            return -along + Mathf.Sqrt(along * along + radius * radius - Foot * Foot);
        }

        // The fin that throws the shadow: from its foot in the south its edge rises to the north at the axis' lean.
        private static void Fin(Shape plate, Swatch metal)
        {
            const float length = 0.36f, thick = 0.022f;
            float high = length * Mathf.Tan(Lean * Mathf.Deg2Rad);
            Solid fin = Solid.Box(new Vector3(thick, high, length));
            fin.Cut(new Vector3(0f, -high * 0.5f, -length * 0.5f), new Vector3(0f, length, -high));
            fin.Cut(new Vector3(0f, high * 0.5f, length * 0.5f), new Vector3(0f, 0.35f, 1f));
            plate.Add(fin, Frame.At(0f, Raised + high * 0.5f - 0.004f, Foot + length * 0.5f), metal, 2);
            plate.Box(Frame.At(0f, Raised + 0.008f, Foot + length * 0.45f), new Vector3(0.06f, 0.02f, length * 0.8f), metal, 2, 0.006f);
        }

        // A tapering strip just over the stone, from the fin's foot north; turned round that foot.
        private static void Shadow(Shape plate, Mason m, float radius)
        {
            Shape shade = plate.Node(Shade, Frame.At(0f, Raised, Foot));
            const float length = ShadeLong, thick = 0.005f;
            Solid strip = Solid.Box(new Vector3(0.046f, thick, length));
            foreach (float side in new[] { -1f, 1f })
                strip.Cut(new Vector3(side * 0.023f, 0f, -length * 0.5f), new Vector3(side, 0f, 0.045f));
            Swatch stone = Dark(m);
            shade.Add(strip, Frame.At(0f, thick * 0.5f + 0.001f, length * 0.5f), stone, 2);
        }

        private static Swatch Dark(Mason m) =>
            new Swatch(Look.Tinted("ebp_shade_" + m.Tier.Key.ToLowerInvariant(), m.Face.Look, new Color(0.24f, 0.24f, 0.28f), 0f, 0.02f), dark, true, 1.2f, 1.2f);

        // Eight moons round the plate, new in the south and full in the north, and a pointer to tonight's.
        private static void Ring(Shape plate, Mason m, float wide)
        {
            const float at = 0.435f, moon = 0.04f;
            Swatch night = Dark(m);
            plate.Lathe(Frame.Identity, new[] { new Vector2(wide - 0.03f, 0f), new Vector2(wide - 0.036f, 0.007f), new Vector2(0.35f, 0.007f) }, night, Round);
            for (int i = 0; i < Moons; i++)
            {
                Frame place = Frame.At(0f, 0.0085f, 0f).TurnY(180f + i * 360f / Moons).Move(0f, 0f, at);
                Phase(plate, place, moon, (float)i / Moons, night);
            }
            Shape hand = plate.Node(Moon, Frame.At(0f, 0.008f, 0f));
            Solid tip = Solid.Box(new Vector3(0.075f, 0.024f, 0.06f));
            foreach (float side in new[] { -1f, 1f })
                tip.Cut(new Vector3(0f, 0f, 0.03f), new Vector3(side, 0f, 0.62f));
            hand.Add(tip, Frame.At(0f, 0.008f, 0.365f), Metal.Bronze.Swatch, 2);
        }

        // The lit part of the moon as rows of its disc: from its bright edge to the line where the night begins.
        private static void Phase(Shape plate, Frame at, float radius, float age, Swatch night)
        {
            const int rows = 10;
            float line = Mathf.Cos(age * Mathf.PI * 2f);
            MeshPart silver = plate.Part(Metal.Silver.Swatch.Look);
            plate.Sweep(Circle(at, radius), _ => 0.0035f, Metal.Silver.Swatch, 3, true);
            int first = silver.Points.Count;
            for (int i = 0; i <= rows; i++)
            {
                float a = Mathf.PI * i / rows, half = Mathf.Sin(a) * radius, z = Mathf.Cos(a) * radius;
                // Waxing it is lit on the right, waning on the left.
                float from = age <= 0.5f ? half * line : -half, to = age <= 0.5f ? half : -half * line;
                foreach (float x in new[] { from, to })
                    silver.Vertex(at.Point(new Vector3(x, 0.002f, z)), at.Y, new Vector2(x / radius * 0.1f, z / radius * 0.1f));
            }
            for (int i = 0; i < rows; i++)
            {
                silver.Triangle(first + i * 2, first + i * 2 + 1, first + i * 2 + 3);
                silver.Triangle(first + i * 2, first + i * 2 + 3, first + i * 2 + 2);
            }
        }

        private static Vector3[] Circle(Frame at, float radius)
        {
            Vector3[] round = new Vector3[12];
            for (int i = 0; i < round.Length; i++)
                round[i] = at.Point(new Vector3(Mathf.Cos(i * Mathf.PI / 6f) * radius, 0f, Mathf.Sin(i * Mathf.PI / 6f) * radius));
            return round;
        }
    }
}
