using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The rope bridge's post: a gate of two stout logs 2 m apart, a log lashed across their tops and one at their feet
    /// that the first plank lies behind, wound with rope where a bridge's ropes are tied, a coil of rope on a peg. The same
    /// from both sides: a bridge can leave from either. Its origin is on the ground midway between the logs, which go on
    /// 0.9 m into it, so the post also stands at the edge of a drop or through a floor.
    /// </summary>
    public static class BridgePostShape
    {
        /// <summary>How high on the posts a bridge's hand ropes are tied.</summary>
        public const float HandHeight = 1.28f;

        private const float Side = 1f, Under = -0.9f, Top = 2.42f, Thick = 0.165f, Beam = 0.125f, SillDown = -0.03f, SillThick = 0.13f;

        // The game's own log: its bark's radius and half its length.
        private const float LogRadius = 0.265f, LogHalf = 1.109f;

        public static void Build(Shape s)
        {
            Timber(s, new Vector3(-Side, Under, 0f), new Vector3(-Side - 0.02f, Top, 0f), Thick);
            Timber(s, new Vector3(Side, Under, 0f), new Vector3(Side + 0.02f, Top + 0.03f, 0f), Thick * 1.04f);
            Timber(s, new Vector3(-1.42f, Top + 0.02f, 0f), new Vector3(1.42f, Top + 0.05f, 0f), Beam);
            Timber(s, new Vector3(-1.3f, SillDown, 0f), new Vector3(1.3f, SillDown, 0f), SillThick);
            Lashings(s);
            Coil(s, new Vector3(Side, 0.98f, -Thick - 0.02f));
            foreach (float x in new[] { -Side, Side })
                s.Collider(Frame.At(x, (Under + Top) * 0.5f, 0f), new Vector3(Thick * 1.9f, Top - Under, Thick * 1.9f), true);
            s.Collider(Frame.At(0f, Top + 0.035f, 0f), new Vector3(2.8f, Beam * 1.8f, Beam * 1.8f), true);
            s.Collider(Frame.At(0f, SillDown, 0f), new Vector3(2.6f, SillThick * 2f, SillThick * 1.7f), true);
            s.Snap("bottom", 1f, 0f, 0f);
            s.Snap("bottom", -1f, 0f, 0f);
            s.Snap("center", 0f, 0f, 0f);
        }

        /// <summary>What the copy of the game's pole gets: the bridge's use key, its place in the ground, no harm from rain.</summary>
        public static void Dress(GameObject post)
        {
            post.AddComponent<BridgePost>();
            post.GetComponent<Piece>().m_clipEverything = true;
            WearNTear wear = post.GetComponent<WearNTear>();
            (wear.m_noRoofWear, wear.m_autoCreateFragments) = (false, true);
        }

        /// <summary>The game's core wood log from a to b, this thick (its radius).</summary>
        public static void Timber(Shape s, Vector3 a, Vector3 b, float radius)
        {
            Frame f = Frame.Between(a, b, new Vector3(0f, 0f, 1f));
            Frame along = new Frame(f.Origin, f.X, f.Z * -1f, f.Y);
            s.Borrow("wood_wall_log", "New/log", along, new Vector3(radius / LogRadius, radius / LogRadius, Vector3.Distance(a, b) * 0.5f / LogHalf));
        }

        private static void Lashings(Shape s)
        {
            foreach (float x in new[] { -Side, Side })
            {
                float out_ = Mathf.Sign(x) * 0.012f;
                Ropes.Wind(s, Frame.At(x + out_, HandHeight, 0f), Thick + 0.026f, 0.034f, 4);
                Ropes.Wind(s, Frame.At(x + out_ * 1.6f, Top - 0.2f, 0f), Thick + 0.026f, 0.034f, 3);
                Ropes.Wind(s, Frame.At(x * 0.7f, SillDown, 0f).TurnZ(90f), SillThick + 0.02f, 0.032f, 3);
                foreach (float lean in new[] { -0.13f, 0.13f })
                    Cross(s, x + out_ * 1.6f, lean);
            }
        }

        // A loop over the top log and round the post under it, leaning one way: two make the lashing's cross.
        private static void Cross(Shape s, float x, float lean)
        {
            float top = Top + 0.035f + Beam, low = Top - 0.26f, deep = Thick + 0.035f;
            Vector3[] loop =
            {
                new Vector3(x + lean, top + 0.02f, 0.06f), new Vector3(x + lean, top - 0.06f, Beam + 0.03f), new Vector3(x, Top - 0.1f, deep),
                new Vector3(x - lean, low, deep * 0.8f), new Vector3(x - lean, low, deep * -0.8f), new Vector3(x, Top - 0.1f, -deep),
                new Vector3(x + lean, top - 0.06f, -Beam - 0.03f), new Vector3(x + lean, top + 0.02f, -0.06f),
            };
            Ropes.Lay(s, loop, 0.03f, 5, true);
        }

        // Rope left over, hung on a wooden peg.
        private static void Coil(Shape s, Vector3 at)
        {
            s.Log(at + new Vector3(0f, 0f, 0.06f), at + new Vector3(0f, 0.035f, -0.16f), 0.034f, 0.03f, Swatches.Bark, 6);
            for (int i = 0; i < 3; i++)
            {
                float wide = 0.13f + i * 0.018f + s.Vary(0f, 0.01f), tall = 0.23f + i * 0.02f, z = at.z - 0.035f - i * 0.036f;
                Vector3[] loop = new Vector3[12];
                for (int k = 0; k < loop.Length; k++)
                {
                    float a = k * 2f * Mathf.PI / loop.Length;
                    loop[k] = new Vector3(at.x + Mathf.Sin(a) * wide * (1.15f - 0.35f * Mathf.Cos(a)), at.y + 0.055f - tall + Mathf.Cos(a) * tall, z);
                }
                Ropes.Lay(s, loop, 0.031f, 5, true);
            }
        }
    }
}
