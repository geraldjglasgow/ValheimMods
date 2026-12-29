using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hidden
{
    /// <summary>
    /// The bookcase: 2 m by 2 m on the wood wall's snap points, its books to the user (-z), its boarded back flush with a
    /// wall's. Built once for both pieces: the door lays the plain bookcase's own shape, books and all, on its leaf.
    /// </summary>
    public static class BookcaseShape
    {
        public const string Plain = "EBP_Bookcase";
        public const float Front = -0.3f, Rear = 0.13f, Deep = Rear - Front, Middle = (Front + Rear) * 0.5f;
        private const float Side = 0.12f, Board = 0.07f, Inside = 1f - Side;

        // The shelves' tops, uneven as a joiner without a rule leaves them.
        private static readonly float[] shelves = { -0.88f, -0.36f, 0.13f, 0.56f };

        public static void Bookcase(Shape s)
        {
            Case(s);
            s.Collider(Frame.At(0f, 0f, Middle), new Vector3(2f, 2f, Deep));
            Corners(s);
        }

        /// <summary>The same bookcase on a leaf that opens.</summary>
        public static void Door(Shape s)
        {
            Shape plain = Shape.For(Plain);
            Case(plain);
            Copy(plain, s);
            SecretMaking.Colliders(s, Frame.At(0f, 0f, Middle), Deep);
            Corners(s);
        }

        private static void Case(Shape s)
        {
            Carcass(s);
            float[] tops = { shelves[1] - Board, shelves[2] - Board, shelves[3] - Board, 0.87f };
            BookRow.Fill(s, -Inside, 0.30f, shelves[0], tops[0]);
            BookRow.Lying(s, 0.56f, shelves[0], 3);
            BookRow.Fill(s, -0.47f, Inside, shelves[1], tops[1]);
            Curios.Skull(s, new Vector3(-0.68f, shelves[1], -0.12f));
            BookRow.Fill(s, -Inside, -0.08f, shelves[2], tops[2]);
            Curios.Candle(s, new Vector3(0.12f, shelves[2], -0.16f), 0.2f);
            Curios.Candle(s, new Vector3(0.24f, shelves[2], -0.08f), 0.13f);
            BookRow.Fill(s, 0.40f, Inside, shelves[2], tops[2]);
            Curios.Potion(s, new Vector3(-0.72f, shelves[3], -0.14f), Curios.Red, 1f);
            Curios.Potion(s, new Vector3(-0.50f, shelves[3], -0.10f), Curios.Green, 0.8f);
            BookRow.Fill(s, -0.34f, 0.42f, shelves[3], tops[3]);
            BookRow.Lying(s, 0.65f, shelves[3], 2);
        }

        private static void Carcass(Shape s)
        {
            foreach (float side in new[] { -1f, 1f })
                s.Box(Frame.At(side * (1f - Side * 0.5f), 0f, Middle), new Vector3(Side, 2f, Deep), Swatches.TimberBoard, 1, 0.02f);
            s.Box(Frame.At(0f, 0.93f, Middle - 0.012f), new Vector3(Inside * 2f + 0.07f, 0.14f, Deep - 0.01f), Swatches.DarkTimber, 0, 0.02f);
            s.Box(Frame.At(0f, -0.94f, Middle - 0.012f), new Vector3(Inside * 2f + 0.07f, 0.12f, Deep - 0.01f), Swatches.DarkTimber, 0, 0.02f);
            for (int i = 1; i < shelves.Length; i++)
                s.Box(Frame.At(0f, shelves[i] - Board * 0.5f, Middle + 0.01f).TurnZ(s.Vary(-0.4f, 0.4f)), new Vector3(Inside * 2f + 0.02f, Board, Deep - 0.05f), Swatches.TimberBoard, 0, 0.012f);
            const int boards = 4;
            float wide = Inside * 2f / boards;
            for (int i = 0; i < boards; i++)
                s.Box(Frame.At(-Inside + wide * (i + 0.5f), 0f, Rear - 0.04f + s.Vary(-0.006f, 0.006f)), new Vector3(wide, 1.96f, 0.06f), Swatches.TimberBoard, 1, 0.01f);
        }

        private static void Corners(Shape s)
        {
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("top", x, 1f, 0f);
                s.Snap("bottom", x, -1f, 0f);
            }
        }

        private static void Copy(Shape from, Shape to)
        {
            foreach (MeshPart part in from.Parts)
            {
                MeshPart laid = to.Part(part.Look);
                int first = laid.Points.Count;
                for (int i = 0; i < part.Points.Count; i++)
                    laid.Vertex(part.Points[i], part.Normals[i], part.Uvs[i]);
                for (int i = 0; i + 2 < part.Triangles.Count; i += 3)
                    laid.Triangle(first + part.Triangles[i], first + part.Triangles[i + 1], first + part.Triangles[i + 2]);
            }
        }
    }
}