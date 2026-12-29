using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// The palisade walkway (<see cref="LogHouse.Palisade.Walkway"/>) in the other woods: a deck 2 m up behind a wall, on its snap points and
    /// colliders, on two trestles of a bearer, a post and a brace.
    /// </summary>
    public static class Walkways
    {
        private const float Deck = 2.08f, Back = -2f, Front = -0.16f, Thick = 0.13f, Bearer = Deck - Thick - 0.11f;

        public static void Walkway(Shape s, Timber t)
        {
            Boards(s, t);
            s.Collider(Frame.At(0f, Deck - 0.08f, (Back + Front) * 0.5f), new Vector3(2f, 0.16f, Front - Back), true);
            foreach (float x in new[] { -0.62f, 0.62f })
                Trestle(s, t, x);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, 0f, 0f);
                s.Snap("mid", x, 2f, 0f);
                s.Snap("end", x, 2f, Back);
            }
        }

        // Along the wall, so one runs on into the next walkway's.
        private static void Boards(Shape s, Timber t)
        {
            int count = t.Tier == Tier.Finewood ? 6 : 4;
            float wide = (Front - Back) / count;
            for (int i = 0; i < count; i++)
            {
                float z = Back + wide * (i + 0.5f), y = Deck - Thick * 0.5f - s.Vary(0f, 0.012f);
                Vector3 left = new Vector3(-1f, y, z), right = new Vector3(1f, y, z);
                Woodwork.Squared(s, t, left, right, Thick, wide, t.Board);
            }
        }

        private static void Trestle(Shape s, Timber t, float x)
        {
            const float foot = -0.4f, post = -1.74f;
            float thick = t.Tier == Tier.Timberwood || t.Tier == Tier.Yggdrasil ? 0.3f : 0.24f;
            Woodwork.Post(s, t, new Vector3(x, Bearer, -0.06f), new Vector3(x, Bearer, Back + 0.03f), thick - 0.02f, 0.26f);
            Woodwork.Post(s, t, new Vector3(x, foot, post), new Vector3(x, Bearer + 0.02f, post), thick, thick);
            Vector3 low = new Vector3(x, 0.96f, post + 0.04f), high = new Vector3(x, Bearer, -0.86f), sideways = new Vector3(1f, 0f, 0f);
            Woodwork.Post(s, t, low, high, 0.18f, thick * 0.65f, sideways);
            if (t.Tier == Tier.Yggdrasil)
                Dvergr.Collar(s, Frame.At(x, 0.82f, post), thick, thick);
            s.Collider(Frame.At(x, Bearer, Back * 0.5f), new Vector3(0.26f, 0.26f, 1.9f), true);
            s.Collider(Frame.At(x, (Bearer + foot) * 0.5f, post), new Vector3(0.28f, Bearer - foot, 0.28f), true);
            s.Collider(Frame.Between(low, high, sideways), new Vector3(0.18f, Vector3.Distance(low, high), 0.18f), true);
        }
    }
}
