using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>What stands beside a fireplace: an iron basket of split logs with the fire irons hung on its rail.</summary>
    public static class HearthDecor
    {
        private const float Half = 0.42f, Deep = 0.2f;

        /// <summary>0.9 m wide, standing on the floor, its back to the wall.</summary>
        public static void LogBasket(Shape s)
        {
            foreach (float x in new[] { -Half, Half })
            {
                foreach (float z in new[] { -Deep, Deep })
                    s.Beam(new Vector3(x, 0f, z), new Vector3(x, z > 0f ? 0.92f : 0.5f, z), 0.045f, 0.045f, Swatches.Iron, 0.008f);
                s.Beam(new Vector3(x, 0.12f, -Deep), new Vector3(x, 0.12f, Deep), 0.04f, 0.04f, Swatches.Iron, 0f);
                s.Beam(new Vector3(x, 0.47f, -Deep), new Vector3(x, 0.47f, Deep), 0.04f, 0.04f, Swatches.Iron, 0f);
            }
            foreach (float z in new[] { -Deep, Deep })
                s.Beam(new Vector3(-Half, 0.12f, z), new Vector3(Half, 0.12f, z), 0.04f, 0.04f, Swatches.Iron, 0f);
            s.Beam(new Vector3(-Half, 0.9f, Deep), new Vector3(Half, 0.9f, Deep), 0.045f, 0.045f, Swatches.Iron, 0.008f);
            Stack(s);
            Irons(s);
            s.Collider(Frame.At(0f, 0.3f, 0f), new Vector3(Half * 2f + 0.05f, 0.6f, Deep * 2f + 0.05f), true);
            s.Collider(Frame.At(0f, 0.75f, Deep), new Vector3(Half * 2f, 0.32f, 0.08f), true);
            s.Snap("bottom", 0f, 0f, Deep + 0.05f);
        }

        // Three rows of short logs, their sawn ends to the room.
        private static void Stack(Shape s)
        {
            int[] rows = { 4, 3, 4 };
            for (int r = 0; r < rows.Length; r++)
            {
                for (int i = 0; i < rows[r]; i++)
                {
                    float x = (i - (rows[r] - 1) * 0.5f) * 0.19f + s.Vary(-0.01f, 0.01f), y = 0.23f + r * 0.155f, radius = s.Vary(0.082f, 0.096f);
                    s.Log(new Vector3(x, y, -0.27f + s.Vary(-0.02f, 0.02f)), new Vector3(x, y, 0.16f), radius, radius, Swatches.Bark, 7);
                }
            }
        }

        // A poker with its hook and a shovel, hung from the rail.
        private static void Irons(Shape s)
        {
            float z = Deep - 0.05f;
            s.Sweep(new[] { new Vector3(0.18f, 0.96f, z), new Vector3(0.18f, 0.60f, z), new Vector3(0.18f, 0.56f, z), new Vector3(0.24f, 0.57f, z) }, _ => 0.016f, IronFlueShapes.Sheet, 6);
            s.Sweep(new[] { new Vector3(0.18f, 1.06f, z), new Vector3(0.18f, 0.94f, z) }, _ => 0.026f, Swatches.DarkTimber, 6);
            s.Sweep(new[] { new Vector3(-0.2f, 0.96f, z), new Vector3(-0.2f, 0.72f, z) }, _ => 0.016f, IronFlueShapes.Sheet, 6);
            s.Sweep(new[] { new Vector3(-0.2f, 1.06f, z), new Vector3(-0.2f, 0.94f, z) }, _ => 0.026f, Swatches.DarkTimber, 6);
            s.Box(Frame.At(-0.2f, 0.66f, z - 0.01f), new Vector3(0.14f, 0.16f, 0.025f), Swatches.Iron, 1, 0.006f);
        }
    }
}