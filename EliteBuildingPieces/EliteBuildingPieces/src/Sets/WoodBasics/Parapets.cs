using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The wooden battlement: a breast wall 1 m high in its wood's own work (<see cref="Stretch"/>) and one merlon a metre
    /// wide in its middle, half a gap at either end, so any number side by side keep the stone battlement's rhythm. As thin
    /// as a wood wall and on its line. Woods with upright boards carry them on up into the merlon; the framed ones close
    /// it between two posts.
    /// </summary>
    public static class Parapets
    {
        private const float Merlon = 0.88f, Half = 0.5f, Deep = 0.3f, Corner = 0.32f;

        /// <summary>2 m wide, 2 m high, its middle at the origin.</summary>
        public static void Straight(Shape s, Timber t)
        {
            Leg(s, t, Frame.Identity, -1f, 1f, -Half, Half);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, -1f, 0f);
                s.Snap("mid", x, 0f, 0f);
            }
        }

        /// <summary>
        /// The corner of a 2 m floor, its middle at the origin: walls along its +z and +x edges and a post where they meet, the
        /// merlon wrapped round the turn.
        /// </summary>
        public static void Turned(Shape s, Timber t)
        {
            const float inside = 1f - Corner * 0.5f + 0.02f;
            Leg(s, t, Frame.At(0f, 0f, 1f), -1f, inside, -Half, inside);
            Leg(s, t, Frame.At(1f, 0f, 0f).TurnY(90f), -inside, 1f, -inside, Half);
            Post(s, t, new Vector3(1f, 0f, 1f));
            foreach ((float x, float z) in new[] { (-1f, 1f), (1f, 1f), (1f, -1f) })
            {
                s.Snap("bottom", x, -1f, z);
                s.Snap("mid", x, 0f, z);
            }
        }

        /// <summary>The corner's weight stands over its walls, not in the middle of the floor inside them.</summary>
        public static void Weigh(GameObject corner) => corner.GetComponent<WearNTear>().m_comOffset = new Vector3(0.9f, -0.6f, 0.9f);

        private static void Leg(Shape s, Timber t, Frame leg, float left, float right, float from, float to)
        {
            if (t.Tier == Tier.Wood || t.Tier == Tier.Yggdrasil || t.Tier == Tier.Timberwood)
                Pales(s, t, leg, left, right, from, to);
            else
                Closed(s, t, leg, left, right, from, to);
            s.Collider(Frame.At((left + right) * 0.5f, -0.5f, 0f).In(leg), new Vector3(right - left, 1f, Stretch.Solid(t)), true);
            s.Collider(Frame.At((from + to) * 0.5f, 0.48f, 0f).In(leg), new Vector3(to - from, 0.96f, Stretch.Solid(t)), true);
        }

        // Upright boards from the foot to the top, those of the merlon a metre longer, tied by their wood's battens.
        private static void Pales(Shape s, Timber t, Frame leg, float left, float right, float from, float to)
        {
            int count = Mathf.RoundToInt((right - left) / (t.Tier == Tier.Timberwood ? 0.25f : 0.5f));
            float wide = (right - left) / count, deep = t.Tier == Tier.Yggdrasil ? Stretch.PaleDeep : t.Tier == Tier.Wood ? 0.27f : 0.212f;
            for (int i = 0; i < count; i++)
            {
                float x = left + wide * (i + 0.5f);
                bool high = x > from && x < to;
                Frame foot = Frame.At(x, -1f + Joinery.Short, s.Vary(-0.01f, 0.01f)).In(leg);
                Pale(s, t, foot, new Vector3(wide, high ? 1f + Merlon + s.Vary(-0.02f, 0.06f) : 1f, deep), high);
            }
            Stretch.Ties(s, t, leg, left, right, -1f, -0.02f);
            if (t.Tier == Tier.Yggdrasil)
                Dvergr.Band(s, leg, from, to, 0.3f, deep + 0.02f);
            else if (t.Tier == Tier.Wood)
                Woodwork.Rail(s, t, leg, from, to, 0.5f, -0.185f, 0.18f, 0.13f, t.Board);
            else
                Crown(s, t, leg, from, to);
        }

        private static void Pale(Shape s, Timber t, Frame foot, Vector3 size, bool high)
        {
            if (t.Tier == Tier.Yggdrasil && high)
                Woodwork.Pointed(s, foot, size, 0.3f, t.Board, 0.035f, true);
            else
                Woodwork.Board(s, t, foot.Move(0f, size.y * 0.5f, 0f), size);
        }

        // Timberwood's merlon: a hewn post through its middle, as in the stave wall, under a gabled board.
        private static void Crown(Shape s, Timber t, Frame leg, float from, float to)
        {
            float middle = (from + to) * 0.5f;
            s.Box(Frame.At(middle, (Merlon - 1f) * 0.5f, 0f).In(leg), new Vector3(0.46f, 1f + Merlon - Joinery.Short * 2f, 0.5f), t.Board, 1, 0.045f);
            s.Box(Frame.At(middle, 0.42f, -0.148f).In(leg), new Vector3(to - from, 0.15f, 0.097f), t.Board, 0, 0.032f);
            Woodwork.Coping(s, t.Board, leg, from - 0.05f, to + 0.05f, Merlon - 0.06f, 0.2f, 0.6f);
        }

        // The breast wall, the merlon's two posts, what closes it between them, and boards that shed the rain.
        private static void Closed(Shape s, Timber t, Frame leg, float left, float right, float from, float to)
        {
            const float post = 0.18f;
            Stretch.Wall(s, t, leg, left, right, -1f, 0f);
            if (t.Round)
            {
                Logged(s, leg, from, to);
                return;
            }
            Stretch.Boards(s, t, leg, from + post * 0.5f, to - post * 0.5f, 0f, Merlon);
            Woodwork.Coping(s, t.Frame, leg, from - 0.06f, to + 0.06f, Merlon, 0.13f, 0.46f);
            // Where a merlon runs into the corner, the corner's post is its own.
            foreach ((float x, float a, float b) in new[] { (from + post * 0.5f, left + Joinery.Short, from), (to - post * 0.5f, to, right - Joinery.Short) })
            {
                if (b - a < 0.1f)
                    continue;
                Woodwork.Post(s, t, leg.Point(new Vector3(x, -1f + Joinery.Short, 0f)), leg.Point(new Vector3(x, Merlon + 0.01f, 0f)), post, Deep + 0.06f, leg.Z);
                Woodwork.Coping(s, t.Frame, leg, a, b, -0.03f, 0.1f, 0.4f);
            }
        }

        // Two short logs on the wall's, held between stout stakes before and behind them.
        private static void Logged(Shape s, Frame leg, float from, float to)
        {
            foreach (float y in new[] { 0.24f, 0.72f })
                Logs.Lay(s, Frame.At(0f, y, 0f).In(leg), from, to, 0.97f, 0f);
            float middle = (from + to) * 0.5f, off = (to - from) * 0.26f;
            foreach (float z in new[] { -0.33f, 0.33f })
            {
                foreach (float x in new[] { middle - off, middle + off })
                    Logs.Between(s, leg.Point(new Vector3(x, -0.97f, z)), leg.Point(new Vector3(x, 0.84f, z)), 0.38f);
            }
        }

        private static void Post(Shape s, Timber t, Vector3 at)
        {
            Vector3 foot = at + new Vector3(0f, -1f + Joinery.Short, 0f), head = at + new Vector3(0f, 1.02f, 0f);
            if (t.Round)
            {
                Logs.Between(s, foot, head, 0.8f);
            }
            else if (t.Tier == Tier.Wood)
            {
                Woodwork.Post(s, t, foot, head, 0.4f, 0.4f);
            }
            else
            {
                Woodwork.Pointed(s, Frame.At(foot), new Vector3(Corner + 0.1f, 2.1f, Corner + 0.1f), t.Tier == Tier.Yggdrasil ? 0.34f : 0.16f, Woodwork.Heavy(t), Woodwork.Edge(t), true);
                if (t.Tier == Tier.Yggdrasil)
                    Dvergr.Collar(s, Frame.At(at + new Vector3(0f, -0.41f, 0f)), Corner + 0.1f, Corner + 0.1f);
            }
            s.Collider(Frame.At(at), new Vector3(Corner, 2f, Corner), true);
        }
    }
}
