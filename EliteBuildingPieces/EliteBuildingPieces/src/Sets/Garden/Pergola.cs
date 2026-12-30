using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// A bay of a pergola in every wood, 4 m wide and 2 m along the walk: a post in the middle of each side, a beam along it to
    /// the next bay's, rafters across that hang over, and a vine up the posts and over the top. Bays joined end to end make one
    /// long walk; no roof to the rain.
    /// </summary>
    internal static class Pergola
    {
        private const float Side = 1.85f, Girth = 0.2f, Under = 2.35f, BeamHigh = 0.2f, RafterHigh = 0.17f, Over = 2.24f, Joint = 0.997f;

        // Where the leaves lie, on the rafters.
        private const float Top = Under + BeamHigh + RafterHigh;

        private static readonly Vector3 up = new Vector3(0f, 1f, 0f);

        public static void Bay(Shape s, Timber t)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                float x = side * Side;
                t.Post(s, new Vector3(x, -0.3f, 0f), new Vector3(x, Under + 0.03f, 0f), Girth, Girth, 0.025f);
                t.Post(s, new Vector3(x, Under + BeamHigh * 0.5f, -Joint), new Vector3(x, Under + BeamHigh * 0.5f, Joint), 0.16f, BeamHigh, 0.02f);
                foreach (float z in new[] { -1f, 1f })
                    t.Post(s, new Vector3(x, Under - 0.52f, z * 0.05f), new Vector3(x, Under + 0.05f, z * 0.6f), 0.1f, 0.11f, 0f);
                s.Collider(Frame.At(x, 1.2f, 0f), new Vector3(0.24f, 2.4f, 0.24f));
                foreach (float z in new[] { -1f, 0f, 1f })
                    s.Snap(z == 0f ? "mid" : "bottom", side * 2f, 0f, z);
                foreach (float z in new[] { -1f, 1f })
                    s.Snap("top", side * 2f, Under + BeamHigh, z);
            }
            foreach (float z in new[] { -0.67f, 0f, 0.67f })
            {
                Rafter(s, t, z);
                Draped(s, z);
            }
            s.Collider(Frame.At(0f, Under + 0.24f, 0f), new Vector3(4.3f, 0.4f, 2f), true);
            Overgrown(s);
        }

        // Laid by hand, one end a little higher and further along: beside another bay no two of their faces share a plane.
        private static void Rafter(Shape s, Timber t, float z)
        {
            float y = Under + BeamHigh + RafterHigh * 0.5f - 0.03f;
            Vector3 a = new Vector3(-Over, y - 0.006f, z - 0.014f), b = new Vector3(Over, y + 0.006f, z + 0.014f);
            if (t.Round)
            {
                s.Log(a, b, 0.075f, 0.068f, t.Frame, 7);
                return;
            }
            Vector3 size = new Vector3(0.1f, Vector3.Distance(a, b), RafterHigh);
            Solid rafter = Solid.Box(size).Bevel(size, 0.014f);
            // The ends sawn off slantwise below.
            foreach (float end in new[] { -1f, 1f })
                rafter.Cut(new Vector3(0f, end * size.y * 0.5f, 0.02f), new Vector3(0f, end * 0.6f, -1f));
            s.Add(rafter, Frame.Between(a, b, up), t.Frame);
        }

        // The roof of leaves: between and over the rafters, thicker toward the sides, with gaps the sun comes through.
        private static void Overgrown(Shape s)
        {
            for (int row = 0; row < 6; row++)
            {
                float z = -0.85f + row * 0.34f, y = Top + (row % 2 == 0 ? 0.05f : -0.09f);
                Leafage.Row(s, Sprig.Clump, new Leafage.Growth(0.5f, 0.8f, 26f, 0.08f), 4.3f, t =>
                    (new Vector3(Mathf.Lerp(-2.15f, 2.15f, t), y + s.Vary(-0.04f, 0.09f), z + s.Vary(-0.1f, 0.1f)), up));
            }
            foreach (float side in new[] { -1f, 1f })
            {
                Hanging(s, side);
                Post(s, side);
            }
        }

        // Leaves let down over a rafter's two sides, with a flower here and there.
        private static void Draped(Shape s, float z)
        {
            foreach (float way in new[] { -1f, 1f })
            {
                Vector3 outward = new Vector3(0f, 0.15f, way);
                for (int i = 0; i < 6; i++)
                {
                    Vector3 at = new Vector3(-1.75f + i * 0.7f + s.Vary(-0.3f, 0.3f), Under + s.Vary(0.1f, 0.24f), z + way * 0.075f);
                    Vines.Clump(s, at, outward, s.Vary(0.42f, 0.62f));
                    if (s.Random.Next(3) == 0)
                        Vines.Flower(s, at + new Vector3(s.Vary(-0.12f, 0.12f), s.Vary(-0.14f, 0.02f), way * 0.12f), outward);
                }
            }
        }
        // What hangs over the side beams, out and in, with its flowers.
        private static void Hanging(Shape s, float side)
        {
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3 outward = new Vector3(side * way, 0f, 0f);
                Frame at = Leafage.Facing(new Vector3(side * (way > 0f ? 2.12f : 1.66f), Under + (way > 0f ? 0.1f : 0.06f), s.Vary(-0.08f, 0.08f)), outward + new Vector3(0f, 0.2f, 0f));
                Leafage.Card(s, Sprig.Band, at.TurnY(s.Vary(2f, 4f)), 1f);
                for (int i = 0; i < 4; i++)
                {
                    Vector3 place = at.Origin + new Vector3(0f, s.Vary(-0.12f, 0.16f), -0.75f + i * 0.5f + s.Vary(-0.2f, 0.2f));
                    Vines.Clump(s, place, outward, s.Vary(0.45f, 0.6f));
                    if (i % 2 == 0)
                        Vines.Flower(s, place + outward * 0.13f + new Vector3(0f, s.Vary(-0.1f, 0.1f), s.Vary(-0.1f, 0.1f)), outward + up * 0.3f);
                }
            }
        }

        // The vine up a post: a stem and leaves on each of its four sides, from one foot.
        private static void Post(Shape s, float side)
        {
            float x = side * Side, off = Girth * 0.5f + 0.025f;
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = Frame.Identity.TurnY(i * 90f).Way(new Vector3(0f, 0f, -1f)), foot = new Vector3(x, 0f, 0f) + way * off;
                float low = i % 2 == 0 ? -0.05f : 0.7f;
                Vines.Climb(s, way, 0.07f, i % 2 == 0 ? 0.42f : 0.36f, 0.12f, foot + up * low, foot + up * 1.3f, foot + up * (Under - 0.05f));
            }
        }
    }
}
