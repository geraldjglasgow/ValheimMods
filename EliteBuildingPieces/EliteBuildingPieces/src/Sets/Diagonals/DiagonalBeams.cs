using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The beams from corner to corner of a tile, each wood's own straight beam, longer, its middle at the origin. Their ends
    /// are eight sided blocks round the corner itself, which close the joint with a straight beam on its outside.
    /// </summary>
    public static class DiagonalBeams
    {
        private const float Thick = 0.4f, Half = Diagonal.Half;

        public static void Beam(Shape s, Timber t)
        {
            float thick = t.Tier == Tier.Timberwood ? 0.7f : t.Round ? 0.55f : Thick;
            Length(s, t, new Vector3(-Half, 0f, 0f), new Vector3(Half, 0f, 0f));
            Ends(s, t, thick);
            s.Collider(Frame.Identity, new Vector3(Half * 2f, Mathf.Min(thick, 0.6f), Mathf.Min(thick, 0.6f)), true);
            s.Snap("edge", -Half, 0f, 0f);
            s.Snap("edge", Half, 0f, 0f);
        }

        private static void Length(Shape s, Timber t, Vector3 a, Vector3 b)
        {
            Vector3 hidden = new Vector3(0.02f, 0f, 0f);
            if (t.Tier == Tier.Yggdrasil)
                Dvergr.Pole(s, t, a, b);
            else if (t.Round)
                Logs.Between(s, a + hidden, b - hidden, 1f);
            else if (t.Tier == Tier.Darkwood)
                s.Borrow("darkwood_beam", "New/default", Frame.At(0f, -0.2565f, 0f), new Vector3((Half - 0.02f), 1f, 1f), Looks.DarkWood);
            else if (t.Tier == Tier.Timberwood)
                s.Borrow("stave_beam_2m", "New/High", new Frame(a + hidden, new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f)), new Vector3(1f, Half - 0.02f, 1f));
            else if (t.Tier == Tier.Finewood)
                s.Add(Joints.Edged(new Vector3(Thick - 0.012f, Half * 2f - 0.4f, Thick - 0.012f), 0.075f), Frame.Between(a, b, new Vector3(0f, 0f, 1f)), t.Frame);
            else
                Woodwork.Post(s, t, a + hidden, b - hidden, Thick, Thick);
        }

        private static void Ends(Shape s, Timber t, float thick)
        {
            float half = thick * 0.5f;
            if (!t.Round)
            {
                Diagonal.Posts(s, -half - 0.006f, half + 0.006f, half + 0.006f, Woodwork.Heavy(t), 0.02f);
                return;
            }
            foreach (float way in new[] { -1f, 1f })
            {
                float radius = way < 0f ? 0.305f : 0.313f;
                s.Log(new Vector3(way * Half, -0.285f, 0f), new Vector3(way * Half, 0.285f, 0f), radius, radius, t.Frame, 9);
            }
        }
    }
}
