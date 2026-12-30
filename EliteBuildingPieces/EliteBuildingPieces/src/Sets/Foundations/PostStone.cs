using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Foundations
{
    /// <summary>
    /// The footing stone under a post: one big flat boulder, a metre across, on a short column of small ones that goes a
    /// metre into the ground. Its top stands as high as the footings' and a post stands on its middle.
    /// </summary>
    public static class PostStone
    {
        private const float Flat = 0.36f;
        private static readonly (float High, float Wide, float Reach, int Round)[] Rings =
            { (0.4f, 0.55f, 0.27f, 5), (0.34f, 0.5f, 0.25f, 5), (0.3f, 0.48f, 0.23f, 4), (0.22f, 0.44f, 0.22f, 4) };

        public static void Stone(Shape s)
        {
            Laying lay = new Laying(s);
            float y = Footings.Foot, turn = 0f;
            foreach ((float high, float wide, float reach, int round) in Rings)
            {
                Ring(s, lay, y + high * 0.5f, high, wide, reach, round, turn);
                (y, turn) = (y + high, turn + 41f);
            }
            lay.Core(new Vector3(-0.2f, Footings.Foot + 0.05f, -0.2f), new Vector3(0.2f, 0.22f, 0.2f));
            float top = Footings.Top;
            lay.Put(Frame.At(0f, top - Flat * 0.3f, 0f).TurnY(s.Vary(0f, 90f)), new Vector3(1.08f, Flat, 1.06f),
                new Vector3(-1f, -10f, -1f), new Vector3(1f, top, 1f));
            s.Collider(Frame.At(0f, -0.4f, 0f), new Vector3(0.8f, 1.2f, 0.8f));
            s.Collider(Frame.At(0f, top - 0.15f, 0f), new Vector3(0.96f, 0.3f, 0.96f));
            s.Snap("top", 0f, top, 0f);
            s.Snap("bottom", 0f, Footings.Foot, 0f);
        }

        private static void Ring(Shape s, Laying lay, float y, float high, float wide, float reach, int round, float turn)
        {
            for (int i = 0; i < round; i++)
            {
                float angle = (turn + i * 360f / round + s.Vary(-14f, 14f)) * Mathf.Deg2Rad;
                Vector3 out_ = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                Vector3 at = out_ * (reach + s.Vary(-0.04f, 0.05f));
                at.y = y + s.Vary(-0.09f, 0.08f);
                Frame face = Laying.Facing(at, out_).TurnZ(s.Vary(-16f, 16f)).TurnY(s.Vary(-14f, 14f)).TurnX(s.Vary(-8f, 8f));
                lay.Put(face, new Vector3(wide * s.Vary(0.8f, 1.2f), high * s.Vary(1.1f, 1.6f), 0.46f * s.Vary(0.85f, 1.1f)));
            }
        }
    }
}