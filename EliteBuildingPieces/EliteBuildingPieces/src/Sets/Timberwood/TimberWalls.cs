using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// The half and the quarter stave wall: the 2 m stave wall's boards, post and rails at 1 m high, standing on their
    /// pivot like the game's Scalewood half and quarter walls.
    /// </summary>
    public static class TimberWalls
    {
        /// <summary>2 m wide and 1 m high: the stave wall cut in half, its post in the same place.</summary>
        public static void Half(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Staves.Board(s, Mathf.Min(side, side * 0.65f), Mathf.Max(side, side * 0.65f), 0f, 1f);
                Staves.Board(s, Mathf.Min(side * 0.67f, side * 0.31f), Mathf.Max(side * 0.67f, side * 0.31f), 0f, 1f);
                Staves.Rail(s, Mathf.Min(side, side * 0.28f), Mathf.Max(side, side * 0.28f), 0.5f + side * 0.02f);
            }
            Staves.Post(s, 0f, 0.0075f, 0.72f, 1f, 0.7f);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(2f, 1f, Staves.Thick), true);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(0.7f, 1f, 0.67f), true);
            Staves.Corners(s, 1f, 0f, 1f);
        }

        /// <summary>1 m by 1 m, with a post of its own size between two boards.</summary>
        public static void Quarter(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                Staves.Board(s, Mathf.Min(side * 0.5f, side * 0.14f), Mathf.Max(side * 0.5f, side * 0.14f), 0f, 1f);
                Staves.Rail(s, Mathf.Min(side * 0.5f, side * 0.12f), Mathf.Max(side * 0.5f, side * 0.12f), 0.5f + side * 0.02f);
            }
            Staves.Post(s, 0f, 0.0075f, 0.36f, 1f, 0.46f);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(1f, 1f, Staves.Thick), true);
            s.Collider(Frame.At(0f, 0.5f, 0f), new Vector3(0.35f, 1f, 0.45f), true);
            Staves.Corners(s, 0.5f, 0f, 1f);
        }
    }
}