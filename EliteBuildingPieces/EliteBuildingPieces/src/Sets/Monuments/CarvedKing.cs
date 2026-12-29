using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The Frozen King's bust, built by hand (he has no trophy, and his body is no plain mesh): a hood with nothing in it
    /// but frost, falling into a mantle with a collar of fur, and his two kinked horns.
    /// </summary>
    public static class CarvedKing
    {
        private const float Face = 1.62f;

        // The hood's hoops from its lip to its back: how far back, half width, height over the face's middle.
        private static readonly Vector3[] Outside =
        {
            new Vector3(0.25f, 0.37f, -0.46f), new Vector3(0.3f, 0.44f, -0.45f), new Vector3(0.33f, 0.49f, -0.3f), new Vector3(0.35f, 0.5f, -0.05f), new Vector3(0.33f, 0.43f, 0.2f), new Vector3(0.24f, 0.28f, 0.42f), new Vector3(0.002f, 0.05f, 0.5f),
        };

        private static readonly Vector3[] Inside = { new Vector3(0.25f, 0.37f, -0.46f), new Vector3(0.22f, 0.32f, -0.3f), new Vector3(0.17f, 0.24f, -0.12f), new Vector3(0.02f, 0.03f, -0.06f) };

        public static void Bust(Shape s)
        {
            Hoops(s, Outside, 1f);
            Hoops(s, Inside, -1f);
            // Frost grown up inside it, where a face should be.
            Touches.Shard(s, Frame.At(0f, 1.3f, -0.2f).TurnZ(3f), 0.56f, 0.075f);
            Touches.Shard(s, Frame.At(-0.1f, 1.3f, -0.24f).TurnZ(9f), 0.36f, 0.055f);
            Touches.Shard(s, Frame.At(0.1f, 1.3f, -0.25f).TurnZ(-7f), 0.42f, 0.06f);
            Sculpt.Lump(s, Frame.At(0f, 0.84f, 0.05f), new Vector3(0.53f, 0.6f, 0.45f), Rock.JotunRound, 12);
            Collar(s);
            foreach (float side in new[] { -1f, 1f })
            {
                Sculpt.Horn(s, 0.1f, Rock.JotunRound, 7, 8, new Vector3(side * 0.24f, 1.8f, -0.12f), new Vector3(side * 0.45f, 1.84f, -0.14f), new Vector3(side * 0.56f, 2.02f, -0.12f),
                    new Vector3(side * 0.44f, 2.24f, -0.1f), new Vector3(side * 0.42f, 2.38f, -0.12f), new Vector3(side * 0.52f, 2.66f, -0.18f));
            }
        }

        // One skin of the hood: arches from hoop to hoop, their feet falling straight and spreading into the mantle.
        private static void Hoops(Shape s, Vector3[] hoops, float out_)
        {
            MeshPart part = s.Part(Rock.Jotun.Look);
            int first = part.Points.Count, around = 0;
            foreach (Vector3 hoop in hoops)
            {
                List<Vector2> arch = Arch(hoop.x, hoop.y);
                around = arch.Count;
                for (int i = 0; i < around; i++)
                {
                    Vector2 way = (arch[Mathf.Min(i + 1, around - 1)] - arch[Mathf.Max(i - 1, 0)]).normalized;
                    Vector3 normal = new Vector3(-way.y * out_, way.x * out_, hoop.z < -0.4f && out_ > 0f ? -0.6f : hoop.z * 0.4f * out_);
                    part.Vertex(new Vector3(arch[i].x, arch[i].y, hoop.z), normal, Rock.Jotun.At(arch[i].y - 0.9f, i * 0.09f + hoop.z, new Vector2(1.4f, 1.6f), Vector2.zero));
                }
            }
            for (int h = 0; h + 1 < hoops.Length; h++)
            {
                for (int i = 0; i + 1 < around; i++)
                {
                    int a = first + h * around + i, c = a + around;
                    part.Triangle(a, a + 1, c + 1);
                    part.Triangle(a, c + 1, c);
                }
            }
        }

        // From the left foot over the top to the right foot, slightly peaked.
        private static List<Vector2> Arch(float half, float tall)
        {
            List<Vector2> points = new List<Vector2> { new Vector2(half * -1.28f, 1.05f), new Vector2(half * -1.03f, 1.32f) };
            for (int i = -4; i <= 4; i++)
            {
                float a = i * 22f * Mathf.Deg2Rad;
                points.Add(new Vector2(Mathf.Sin(a) * half, Face + Mathf.Cos(a) * tall + (i == 0 ? tall * 0.07f : 0f)));
            }
            points.Add(new Vector2(half * 1.03f, 1.32f));
            points.Add(new Vector2(half * 1.28f, 1.05f));
            return points;
        }

        // Two rows of fur tufts round the shoulders.
        private static void Collar(Shape s)
        {
            for (int row = 0; row < 2; row++)
            {
                for (int i = 0; i < 9; i++)
                {
                    float degrees = -128f + (i + row * 0.5f) * 30f, a = degrees * Mathf.Deg2Rad;
                    Vector3 at = new Vector3(Mathf.Sin(a) * (0.46f + row * 0.08f), 1.45f - row * 0.13f, 0.02f - Mathf.Cos(a) * (0.4f + row * 0.05f));
                    Sculpt.Plate(s, Frame.At(at).TurnY(-degrees).TurnX(28f).TurnZ(s.Vary(-7f, 7f)), 0.26f, 0.25f, 0.09f, Rock.Jotun);
                }
            }
        }
    }
}
