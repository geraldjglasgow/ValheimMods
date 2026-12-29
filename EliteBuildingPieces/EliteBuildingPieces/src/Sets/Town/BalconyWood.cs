using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The wooden balconies: a floor 2 m by 2 m that stands out from a wall on braced brackets, its deck level with the wood
    /// floors inside. The wall's line is z 0 (the wood walls snap on their middle), the open air is toward -z. The straight
    /// piece has a rail in front and joins the next one at x +-1. The corner has rails in front and on the right and hangs
    /// from its inner corner (-1, 0) alone, the same seen from either wall, so it closes a balcony on the right, turned a
    /// quarter also on the left, and carries one round a house's corner.
    /// </summary>
    public static class BalconyWood
    {
        /// <summary>Where the rail stands, and how far the brackets go down the wall.</summary>
        private const float Edge = -1.9f, Down = 0.95f;

        // How far a wall's face stands out from its line: a log wall is twice as thick as one of boards.
        private static float Face(Timber t) => t.Round ? 0.275f : 0.15f;

        public static void Straight(Shape s, Timber t)
        {
            TownTimber.Deck(s, t, Frame.Identity, -1f, 1f, -2f, 0f);
            t.Post(s, new Vector3(-0.996f, -0.09f, -1.86f), new Vector3(0.996f, -0.09f, -1.86f), 0.14f, 0.13f);
            foreach (float x in new[] { -0.5f, 0.5f })
            {
                Bracket(s, t, new Vector3(x, 0f, 0f), new Vector3(0f, 0f, -1f), 1.93f);
                TownTimber.Post(s, t, Frame.At(x, 0f, Edge), -0.03f, RailUnder);
            }
            TownTimber.Rail(s, t, Frame.At(0f, 0f, Edge), -1f, 1f, new[] { -0.5f, 0.5f });
            Floor(s);
            RailBox(s, Frame.At(0f, 0f, Edge), -1f, 1f);
        }

        public static void Corner(Shape s, Timber t)
        {
            TownTimber.Deck(s, t, Frame.Identity, -1f, 1f, -2f, 0f);
            t.Post(s, new Vector3(-0.996f, -0.09f, -1.86f), new Vector3(0.94f, -0.09f, -1.86f), 0.14f, 0.13f);
            t.Post(s, new Vector3(0.86f, -0.094f, -1.92f), new Vector3(0.86f, -0.094f, -0.004f), 0.13f, 0.14f);
            Vector3 way = new Vector3(1f, 0f, -1f).normalized;
            Bracket(s, t, new Vector3(-1f, 0f, 0f), way, 2.62f);
            Frame side = Frame.At(0.9f, 0f, -1f).TurnY(-90f);
            TownTimber.Post(s, t, Frame.At(0.9f, 0f, Edge), -0.03f, RailUnder + 0.14f, 0.2f);
            TownTimber.Post(s, t, Frame.At(-0.5f, 0f, Edge), -0.03f, RailUnder);
            TownTimber.Post(s, t, side.Move(0.5f, 0f, 0f), -0.03f, RailUnder);
            TownTimber.Rail(s, t, Frame.At(0f, 0f, Edge), -1f, 0.9f, new[] { -0.5f });
            TownTimber.Rail(s, t, side.Move(0f, 0.002f, 0f), -0.9f, 1f, new[] { 0.5f });
            Floor(s);
            RailBox(s, Frame.At(0f, 0f, Edge), -1f, 1f);
            RailBox(s, side, -1f, 1f);
        }

        private const float RailUnder = TownTimber.RailTop - 0.1f;

        // A bracket out of the wall at a point of its line: a plate down the wall, an arm under the deck and a brace between.
        private static void Bracket(Shape s, Timber t, Vector3 at, Vector3 way, float length)
        {
            bool aslant = Mathf.Abs(way.x) > 0.1f;
            float face = Face(t) * (aslant ? 1.41f : 1f), plate = face + 0.075f;
            Vector3 P(float along, float y) => at + way * along + new Vector3(0f, y, 0f);
            t.Post(s, P(0.02f, -0.1f), P(length, -0.1f), 0.16f, 0.16f);
            s.Beam(P(plate, -Down), P(plate, -0.03f), 0.17f, 0.16f, t.Frame, 0.022f, way);
            t.Post(s, P(plate + 0.02f, -Down + 0.12f), P(Mathf.Min(1.45f, length * 0.72f), -0.13f), 0.13f, 0.13f);
            s.Beam(P(plate + 0.002f, -Down * 0.52f - 0.05f), P(plate + 0.002f, -Down * 0.52f + 0.05f), 0.2f, 0.19f, t.Iron, 0.006f, way);
            Frame along = Frame.Between(P(0f, -0.1f), P(length, -0.1f), new Vector3(0f, 1f, 0f));
            s.Collider(along, new Vector3(0.16f, length, 0.16f));
            s.Collider(Frame.Between(P(plate, -Down), P(plate, -0.1f), way), new Vector3(0.17f, Down - 0.1f, 0.16f));
            s.Collider(Frame.Between(P(plate + 0.02f, -Down + 0.12f), P(Mathf.Min(1.45f, length * 0.72f), -0.13f), way), new Vector3(0.13f, 1.2f, 0.13f));
        }

        // Rain gets past it as past the game's floors.
        private static void Floor(Shape s)
        {
            s.Collider(Frame.At(0f, 0.032f, -1f), new Vector3(2f, 0.13f, 2f), true);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("corner", x, 0f, 0f);
                s.Snap("corner", x, 0f, -2f);
            }
        }

        private static void RailBox(Shape s, Frame at, float left, float right) =>
            s.Collider(at.Move((left + right) * 0.5f, TownTimber.RailTop * 0.5f + 0.03f, 0f), new Vector3(right - left, TownTimber.RailTop - 0.06f, 0.14f), true);

        /// <summary>
        /// Weighed on the wall's line, where the wall is, so nothing but the wall has to hold it: from its middle it would hang
        /// a metre further out.
        /// </summary>
        public static Action<GameObject> Weight(bool corner) => CastleStone.Weight(corner ? -1f : 0f, -0.3f, 0f);
    }
}
