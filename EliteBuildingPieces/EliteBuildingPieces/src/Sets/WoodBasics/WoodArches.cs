using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// Half an arch on the darkwood arch's pivot, snap points and colliders: a post, the beam it carries and a brace between
    /// them. Two make a gateway 4 m wide. The brace is what tells the woods apart: planks at angles, a bent rib with struts, a
    /// crooked log, the dvergr's half hexagon, or a solid curved knee as in a stave church.
    /// </summary>
    public static class WoodArches
    {
        private const float High = 2f, Wide = 2f, Thick = 0.4f;

        public static void Arch(Shape s, Timber t)
        {
            Frames(s, t);
            if (t.Round)
                Crooked(s);
            else if (t.Tier == Tier.Yggdrasil)
                Hexagon(s, t);
            else if (t.Tier == Tier.Timberwood)
                Knee(s, t);
            else if (t.Tier == Tier.Finewood)
                Rib(s, t);
            else
                Joints.Bent(s, Joints.Quarter(1.7f, 0.42f, 1.5f, 3), 0.26f, 0.24f, t.Board, 0.03f);
            Colliders(s);
            s.Snap("bottom", 0f, 0f, 0f);
            s.Snap("top edge", Wide, High, 0f);
            s.Snap("top inner", 0f, High, 0f);
        }

        // The post stands on the origin; the beam's middle is 2 m up and runs from over the post to the arch's crown.
        private static void Frames(Shape s, Timber t)
        {
            float thick = t.Tier == Tier.Timberwood ? 0.5f : Thick, half = thick * 0.5f;
            Vector3 foot = new Vector3(0f, 0f, 0f), head = new Vector3(0f, High - half + 0.02f, 0f);
            Vector3 left = new Vector3(t.Round ? -half - 0.08f : -half, High, 0f), right = new Vector3(Wide, High, 0f);
            if (t.Tier == Tier.Finewood)
            {
                Joints.Stopped(s, t, foot, head, thick - 0.02f, thick - 0.02f, 0f);
                Joints.Stopped(s, t, left, right, thick, thick, 0f);
                return;
            }
            float deep = t.Round ? 0.46f : thick;
            Woodwork.Post(s, t, foot, head, deep, deep - 0.02f);
            Woodwork.Post(s, t, left, right, deep, deep);
            if (t.Tier == Tier.Yggdrasil)
            {
                Dvergr.Collar(s, Frame.At(0f, 0.62f, 0f), deep, deep - 0.02f);
                Dvergr.Collar(s, Frame.At(1.5f, High, 0f).TurnZ(-90f), deep, deep);
            }
        }

        // A smooth rib with three struts to the corner behind it.
        private static void Rib(Shape s, Timber t)
        {
            const float x = 1.76f, y = 0.3f, radius = 1.52f;
            Joints.Bent(s, Joints.Quarter(x, y, radius, 6), 0.17f, 0.24f, t.Board, 0.025f);
            foreach (float degrees in new[] { 27f, 45f, 63f })
            {
                float a = degrees * Mathf.Deg2Rad;
                Vector3 way = new Vector3(-Mathf.Cos(a), Mathf.Sin(a), 0f), from = new Vector3(x, y, 0f) + way * (radius + 0.04f);
                float reach = Mathf.Min((from.x - 0.12f) / Mathf.Cos(a), (High - 0.12f - from.y) / Mathf.Sin(a));
                Woodwork.Squared(s, t, from, from + way * reach, 0.09f, 0.12f, t.Frame);
            }
        }

        private static void Crooked(Shape s)
        {
            const float foot = 0.165f, head = 0.135f;
            Vector3[] line = Joints.Quarter(1.72f, 0.34f, 1.5f, 5);
            s.Sweep(line, share => Mathf.Lerp(foot, head, share), Swatches.Bark, 8);
            s.Disc(new Frame(line[0], new Vector3(1f, 0f, 0f), new Vector3(0f, -1f, 0f), new Vector3(0f, 0f, -1f)), foot, Swatches.Bark.End, 8);
            s.Disc(new Frame(line[5], new Vector3(0f, -1f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, 1f)), head, Swatches.Bark.End, 8);
        }

        // Two straight lengths, 60 degrees and then 30 off the level: the sides of the hexagons the dvergr build by.
        private static void Hexagon(Shape s, Timber t)
        {
            Vector3[] line = { new Vector3(0.06f, 0.36f, 0f), new Vector3(0.58f, 1.3f, 0f), new Vector3(1.62f, 1.9f, 0f) };
            Joints.Bent(s, line, 0.26f, 0.3f, t.Board, 0.035f);
        }

        // The whole corner filled, its edge a quarter circle: five upright boards, each sawn to the curve.
        private static void Knee(Shape s, Timber t)
        {
            const float left = 0.2f, right = 1.72f, radius = 1.52f, middleY = 0.3f, top = High - 0.2f, rim = 0.17f;
            const int parts = 5;
            Vector3[] arc = Joints.Quarter(right, middleY, radius, 7);
            for (int i = 0; i < parts; i++)
            {
                float from = left + (right - left) * i / parts, to = left + (right - left) * (i + 1) / parts;
                Solid board = Solid.Box(new Vector3(from, middleY, -0.1f), new Vector3(to, top, 0.1f));
                float low = Curve(from, right, middleY, radius), high = Curve(to, right, middleY, radius);
                board.Cut(new Vector3(from, low, 0f), new Vector3(high - low, from - to, 0f));
                s.Add(board, Frame.Identity, t.Board);
            }
            Joints.Bent(s, new List<Vector3>(arc).ConvertAll(p => p + new Vector3(-0.02f, 0.02f, 0f)).ToArray(), rim, 0.34f, t.Board, 0.03f);
        }

        private static float Curve(float x, float middleX, float middleY, float radius) =>
            middleY + Mathf.Sqrt(Mathf.Max(0f, radius * radius - (middleX - x) * (middleX - x)));

        // The darkwood arch's three boxes.
        private static void Colliders(Shape s)
        {
            s.Collider(Frame.At(0f, 1.1f, 0f), new Vector3(Thick, 2.2f, Thick));
            s.Collider(Frame.At(1.11f, High, 0f), new Vector3(1.78f, Thick, Thick));
            s.Collider(Frame.At(0.675f, 1.36f, 0f).TurnZ(45f), new Vector3(1.8f, 0.4f, 0.24f));
        }
    }
}
