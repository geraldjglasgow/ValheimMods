using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using EliteBuildingPieces.Sets.LogHouse;
using EliteBuildingPieces.Sets.Timberwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// The gateway any grate stands in, 4 m by 4 m round an opening of 3 m by 3 m, its pivot in the middle. In stone it is the
    /// released portcullis' gate. In wood two posts carry a boarded head 1 m high, thick enough to take in a raised grate,
    /// bound with the wood's own metal; core wood lies in whole logs and Timberwood in staves between hewn posts.
    /// </summary>
    public static class GatewayShapes
    {
        private const float Half = 2f, Open = 1.5f, Foot = -2f, Under = 1f, Post = Half - Open, Deep = 0.46f, Beam = 0.22f;

        public static void Stone(Shape s, Mason m)
        {
            CastleGate.Gateway(s, m, m.Tier == Tier.Grausten ? 0.5f : 1f);
            Seat(s);
        }

        public static void Wood(Shape s, Timber t)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                Upright(s, t, side);
                s.Collider(Frame.At(side * (Half - Post * 0.5f), -0.5f, 0f), new Vector3(Post, 3f, Deep), true);
                foreach (float y in new[] { 2f, 0f, -2f })
                    s.Snap(y > 0f ? "top" : y < 0f ? "bottom" : "mid", side * Half, y, 0f);
            }
            if (t.Round)
                LogHead(s, t);
            else if (t.Tier == Tier.Timberwood)
                StaveHead(s);
            else
                BoardHead(s, t);
            s.Collider(Frame.At(0f, 1.5f, 0f), new Vector3(Half * 2f, 1f, Deep));
            Seat(s);
        }

        // Where the grate's feet snap: the corners of the opening, on the gateway's middle line.
        private static void Seat(Shape s)
        {
            s.Snap("bottom", Open, Foot, 0f);
            s.Snap("bottom", -Open, Foot, 0f);
        }

        private static void Upright(Shape s, Timber t, float side)
        {
            float x = side * (Half - Post * 0.5f), head = t.Round ? Under + 0.02f : Half - Beam + 0.01f;
            if (t.Tier == Tier.Timberwood)
                Staves.Post(s, x, Foot, Post, head - Foot, Deep);
            else
                t.Post(s, new Vector3(x, Foot, 0f), new Vector3(x, head, 0f), Post - Joinery.Short * 2f, Deep, 0.03f);
            foreach (float face in new[] { 1f, -1f })
                Brace(s, t, side, face);
            Bind(s, t, x, -1.45f);
            Bind(s, t, x, 0.3f);
        }

        // The knee between post and head, outside the grate's way.
        private static void Brace(Shape s, Timber t, float side, float face)
        {
            Vector3 foot = new Vector3(side * (Open + 0.1f), 0.42f, face * 0.2f), head = new Vector3(side * 0.94f, Under + 0.1f, face * 0.2f);
            if (t.Tier == Tier.Timberwood)
                s.Beam(foot, head, 0.15f, 0.11f, t.Board);
            else
                t.Post(s, foot, head, 0.15f, 0.11f, 0.02f);
        }

        // A band of the wood's metal round a post, with the metal's mark on both faces.
        private static void Bind(Shape s, Timber t, float x, float y)
        {
            Metal metal = t.Tier.Metal;
            float reach = Deep * 0.5f + 0.014f;
            if (t.Round)
            {
                reach = Post * 0.5f + 0.012f;
                s.Lathe(Frame.At(x, y, 0f).TurnY(22.5f), new[] { new Vector2(reach - 0.03f, -0.05f), new Vector2(reach, -0.05f), new Vector2(reach, 0.05f), new Vector2(reach - 0.03f, 0.05f) }, metal.Swatch, 8);
                reach *= 0.93f;
            }
            else
            {
                s.Box(Frame.At(x, y, 0f), new Vector3(Post + 0.024f, 0.1f, reach * 2f), metal.Swatch, 0);
            }
            foreach (float way in new[] { 1f, -1f })
                Smith.Boss(s, metal, Smith.Facing(x, y, way * reach, way), 0.04f);
        }

        // ---- The head ----

        private static void BoardHead(Shape s, Timber t)
        {
            // Deep enough for the longest marks on a grate.
            const float board = 0.435f;
            Joinery.Framed(s, t, Frame.Identity, Frame.At(0f, Half - Beam * 0.5f, 0f), new Vector3((Half - Joinery.Short) * 2f, Beam, Deep + 0.05f), 0);
            Joinery.Framed(s, t, Frame.Identity, Frame.At(0f, Under + Beam * 0.5f, 0f), new Vector3(Open * 2f + 0.06f, Beam, Deep + 0.02f), 0);
            for (float x = -Open; x < Open - 0.01f; x += 0.5f)
            {
                Vector3 size = new Vector3(0.5f, 1f - Beam * 2f + 0.06f, board + s.Vary(-0.008f, 0.008f));
                Joinery.Board(s, Frame.Identity, Frame.At(x + 0.25f, 1.5f, 0f), size, t.Board);
            }
        }

        private static void LogHead(Shape s, Timber t)
        {
            foreach (float y in new[] { 1.25f, 1.75f })
                Logs.Lay(s, Frame.At(0f, y, 0f), -Half + Joinery.Short, Half - Joinery.Short);
            // Behind the groove between the two logs, where a raised grate would show.
            s.Box(Frame.At(0f, 1.5f, 0f), new Vector3((Half - 0.03f) * 2f, 0.24f, 0.43f), t.Board, 0);
        }

        private static void StaveHead(Shape s)
        {
            for (float x = -Half; x < Half - 0.01f; x += 0.5f)
                Staves.Board(s, x + (x == -Half ? Joinery.Short : 0f), x + 0.5f - (x > Half - 0.6f ? Joinery.Short : 0f), Under, Half, 0.4f);
            foreach (float y in new[] { Under + 0.12f, Half - 0.12f })
            {
                foreach (float z in new[] { 1f, -1f })
                    s.Box(Frame.At(0f, y, z * 0.225f), new Vector3((Half - 0.01f) * 2f, Staves.RailHigh, Staves.RailDeep), Swatches.TimberBoard, 0, 0.032f);
            }
        }
    }
}