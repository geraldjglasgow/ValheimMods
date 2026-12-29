using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.LogHouse
{
    /// <summary>
    /// The way up behind a palisade: a deck of split logs 2 m above the ground on the stakewall's own snap points, and a
    /// log ladder to it. The defender's side is -z, where the stakewall has its braces.
    /// </summary>
    public static class Palisade
    {
        private const float Deck = 2.08f, Back = -2f;

        /// <summary>
        /// Snaps to the wall's points (its foot and 2 m up); its back edge takes floors, the ladder and the game's own
        /// ladder. From the deck a player looks over the stakes' points.
        /// </summary>
        public static void Walkway(Shape s)
        {
            float z = Back;
            foreach (float wide in new[] { 0.46f, 0.44f, 0.5f, 0.44f })
            {
                SplitLogs.Lay(s, Frame.At(0f, Deck, z + wide * 0.5f), -1f, 1f, wide, 0.17f);
                z += wide;
            }
            s.Collider(Frame.At(0f, Deck - 0.08f, (Back + z) * 0.5f), new Vector3(2f, 0.16f, z - Back), true);
            foreach (float x in new[] { -0.62f, 0.62f })
                Trestle(s, x);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, 0f, 0f);
                s.Snap("mid", x, 2f, 0f);
                s.Snap("end", x, 2f, Back);
            }
        }

        /// <summary>The walkway's weight hangs over its middle, not in the wall's line: the game weighs what holds it by this.</summary>
        public static void Weigh(GameObject walkway) => walkway.GetComponent<WearNTear>().m_comOffset = new Vector3(0f, 1.7f, Back * 0.5f);

        // A bearer from the wall to the back edge, its post into the ground and the brace between them.
        private static void Trestle(Shape s, float x)
        {
            const float bearer = 1.83f, foot = -0.4f, post = -1.72f;
            Logs.Between(s, new Vector3(x, bearer, -0.04f), new Vector3(x, bearer, Back + 0.05f), 0.5f);
            Logs.Between(s, new Vector3(x, foot, post), new Vector3(x, bearer, post), 0.55f);
            Vector3 low = new Vector3(x, 1.02f, post + 0.03f), high = new Vector3(x, bearer - 0.02f, -0.95f);
            Logs.Between(s, low, high, 0.36f);
            s.Collider(Frame.At(x, bearer, Back * 0.5f), new Vector3(0.26f, 0.26f, 1.9f), true);
            s.Collider(Frame.At(x, (bearer + foot) * 0.5f, post), new Vector3(0.28f, bearer - foot, 0.28f), true);
            s.Collider(Frame.Between(low, high, new Vector3(1f, 0f, 0f)), new Vector3(0.18f, Vector3.Distance(low, high), 0.18f), true);
        }

        /// <summary>
        /// The game's ladder in logs: its steps stand where the wood ladder's do and its jump triggers are kept, so it is
        /// climbed the same way, up toward -z.
        /// </summary>
        public static void Ladder(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Vector3 low = new Vector3(side * 0.42f, -0.02f, 0.98f), high = new Vector3(side * 0.42f, 1.98f, -0.98f);
                Logs.Between(s, low, high, 0.4f);
                // As thin as the wood ladder's, and as far apart, for a player to pass between.
                Vector3 out_ = new Vector3(side * 0.03f, 0f, 0f);
                s.Collider(Frame.Between(low + out_, high + out_, new Vector3(1f, 0f, 0f)), new Vector3(0.2f, Vector3.Distance(low, high), 0.1f), true);
            }
            Step(s, 0.05f, 0.85f, 0.3f);
            Step(s, 0.71f, 0.342f, 0.6f);
            Step(s, 1.37f, -0.32f, 0.6f);
            Step(s, 2.05f, -0.85f, 0.3f);
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                s.Snap("bottom", x, 0f, 1f);
                s.Snap("top", x, 2f, -1f);
            }
        }

        private static void Step(Shape s, float top, float z, float wide)
        {
            SplitLogs.Lay(s, Frame.At(0f, top, z), -0.47f, 0.47f, wide, 0.15f);
            s.Collider(Frame.At(0f, top - 0.05f, z), new Vector3(0.9f, 0.1f, wide), true);
        }
    }
}
