using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.LogHouse;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// A railing 2 m wide and 1 m high, standing on its pivot like the game's fences, for floors, walkways, stairheads and
    /// yards. Two posts half a metre in from the ends, so any number run on without a double post; what fills it is its
    /// wood's own: balusters, log rails, crossed braces, banded pales, lying boards or staves.
    /// </summary>
    public static class Railings
    {
        /// <summary>A level railing's height, its hand rail's, and how far in from its ends its posts stand.</summary>
        public const float Top = 1f, Hand = 0.12f, At = 0.5f;

        private const float Foot = -0.02f, Low = 0.2f;

        public static void Railing(Shape s, Timber t)
        {
            if (t.Round)
                Logged(s);
            else
                Framed(s, t);
            s.Collider(Frame.At(0f, Top * 0.5f, 0f), new Vector3(2f, Top, 0.2f), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, Top, 0f);
                s.Snap("bottom", x, 0f, 0f);
            }
        }

        // Three rails let through two stout posts.
        private static void Logged(Shape s)
        {
            foreach (float x in new[] { -At, At })
                LogPost(s, new Vector3(x, Foot, 0f), Top + 0.06f - Foot);
            LogRails(s);
        }

        /// <summary>A core wood post standing on this place, so high.</summary>
        public static void LogPost(Shape s, Vector3 foot, float high) => Logs.Between(s, foot, foot + new Vector3(0f, high, 0f), 0.42f);

        private static void LogRails(Shape s)
        {
            foreach (float y in new[] { 0.24f, 0.56f, 0.88f })
                Logs.Lay(s, Frame.At(0f, y, 0f), -1f, 1f, 0.27f, 0f);
        }

        /// <summary>All of a railing but its posts: the rails and what fills them, 2 m along x.</summary>
        public static void Bars(Shape s, Timber t)
        {
            if (t.Round)
                LogRails(s);
            else
                Rails(s, t);
        }

        /// <summary>How thick a squared wood's posts are.</summary>
        public static float Stout(Timber t) => t.Tier == Tier.Timberwood || t.Tier == Tier.Yggdrasil ? 0.24f : 0.18f;

        private static void Framed(Shape s, Timber t)
        {
            foreach (float x in new[] { -At, At })
                Newel(s, t, new Vector3(x, Foot, 0f), Stout(t), Top + 0.1f - Foot, 0.58f);
            Rails(s, t);
        }

        private static void Rails(Shape s, Timber t)
        {
            float post = Stout(t), end = 1f - Joinery.Short;
            s.Box(Frame.At(0f, Top - Hand * 0.5f, 0f), new Vector3(end * 2f, Hand, 0.17f), Hands(t), 0, 0.03f);
            s.Box(Frame.At(0f, Low, 0f), new Vector3(end * 2f, 0.11f, 0.13f), Hands(t), 0, 0.02f);
            float bottom = Low + 0.05f, top = Top - Hand + 0.01f, inner = At - post * 0.5f;
            foreach ((float left, float right) in new[] { (-1f, -At - post * 0.5f), (-inner, inner), (At + post * 0.5f, 1f) })
                Fill(s, t, left, right, bottom, top);
        }

        private static Swatch Hands(Timber t) => t.Tier == Tier.Darkwood || t.Tier == Tier.Yggdrasil || t.Tier == Tier.Timberwood ? t.Board : t.Frame;

        /// <summary>A post with a pointed head, in Yggdrasil wood banded this far up. Fence gates hang on the same.</summary>
        public static void Newel(Shape s, Timber t, Vector3 foot, float thick, float high, float band) => Newel(s, t, Frame.At(foot), thick, high, band);

        /// <summary>The same post, standing on a turned frame.</summary>
        public static void Newel(Shape s, Timber t, Frame foot, float thick, float high, float band)
        {
            Woodwork.Pointed(s, foot, new Vector3(thick, high, thick), 0.07f, Woodwork.Heavy(t), Mathf.Min(Woodwork.Edge(t), thick * 0.15f), true);
            if (t.Tier == Tier.Yggdrasil)
                Dvergr.Collar(s, foot.Move(0f, band, 0f), thick, thick);
        }

        private static void Fill(Shape s, Timber t, float left, float right, float bottom, float top)
        {
            if (t.Tier == Tier.Darkwood)
                Braces(s, t, left, right, bottom, top);
            else if (t.Tier == Tier.Ashwood)
                Lying(s, t, left, right, bottom, top);
            else if (t.Tier == Tier.Finewood)
                Uprights(s, t, left, right, bottom, top, 0.2f, 0.085f, 0.085f);
            else
                Uprights(s, t, left, right, bottom, top, 0.2f, 0.2f, t.Tier == Tier.Yggdrasil ? 0.11f : 0.08f);
        }

        // Balusters with air between them, or boards side by side.
        private static void Uprights(Shape s, Timber t, float left, float right, float bottom, float top, float pace, float wide, float deep)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt((right - left) / pace));
            float step = (right - left) / count, across = wide >= pace ? step : wide;
            for (int i = 0; i < count; i++)
            {
                Vector3 foot = new Vector3(left + step * (i + 0.5f), bottom, s.Vary(-0.006f, 0.006f));
                s.Beam(foot, new Vector3(foot.x, top, foot.z), across, deep, t.Board, 0.014f);
            }
        }

        // A cross between the posts; half of one in the bays at the ends, which the next railing's completes.
        private static void Braces(Shape s, Timber t, float left, float right, float bottom, float top)
        {
            const float wide = 0.1f, deep = 0.09f;
            float middle = (bottom + top) * 0.5f;
            bool whole = left < 0f && right > 0f;
            float tip = left < -0.9f ? left : right, post = left < -0.9f ? right : left;
            foreach (float way in new[] { 1f, -1f })
            {
                Vector3 a = whole ? new Vector3(left, middle - way * (top - bottom) * 0.5f, 0f) : new Vector3(post, middle - way * (top - bottom) * 0.5f, 0f);
                Vector3 b = whole ? new Vector3(right, middle + way * (top - bottom) * 0.5f, 0f) : new Vector3(tip, middle, 0f);
                s.Beam(a, b, wide, way > 0f ? deep : deep - 0.014f, t.Board, 0.014f);
            }
        }

        private static void Lying(Shape s, Timber t, float left, float right, float bottom, float top)
        {
            const float gap = 0.05f;
            float high = (top - bottom - gap * 3f) * 0.5f;
            foreach (float y in new[] { bottom + gap + high * 0.5f, top - gap - high * 0.5f })
                s.Box(Frame.At((left + right) * 0.5f, y, 0f), new Vector3(right - left + 0.04f, high, 0.08f), t.Board, 0, 0.016f);
        }
    }
}
