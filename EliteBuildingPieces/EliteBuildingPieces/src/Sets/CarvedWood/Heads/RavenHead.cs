using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Heads
{
    /// <summary>
    /// One of Odin's ravens: a thick neck in rows of hackles, a round brow and a heavy hooked beak, a little open.
    /// </summary>
    public static class RavenHead
    {
        public static void Carve(Shape s, Timber t)
        {
            BeastParts beast = new BeastParts(s, t);
            beast.Socket();
            Hewn body = beast.Hew(beast.Body);
            Neck(body);
            BeastParts.Ruff(body, new Vector3(0f, 0.39f, 0f), 0.165f, 8, 0.5f, 0.15f, 0.045f);
            body.Lay();
            Hewn bright = beast.Hew(beast.Bright);
            Beak(bright);
            BeastParts.Ruff(bright, new Vector3(0f, 0.51f, 0.02f), 0.15f, 8, 0f, 0.16f, 0.05f);
            bright.Lay();
            BeastParts.Both(side => beast.Eye(new Vector3(side * 0.122f, 0.795f, 0.27f), new Vector3(side, 0.3f, 0.3f), new Vector3(0f, 0f, 1f), 0.034f));
            beast.Solid(0f, 0.45f, 0f, 0.36f, 0.5f, 0.38f);
            beast.Solid(0.36f, 0.72f, 0f, 0.27f, 0.28f, 0.7f);
        }

        private static void Neck(Hewn body) => body.Body(
            new Rib(0f, 0.1f, 90f, 0.185f, 0.185f, 0.185f, 0.86f),
            new Rib(-0.005f, 0.28f, 90f, 0.18f, 0.185f, 0.185f, 0.78f),
            new Rib(0f, 0.44f, 82f, 0.16f, 0.17f, 0.175f),
            new Rib(0.04f, 0.6f, 62f, 0.15f, 0.155f, 0.16f),
            new Rib(0.12f, 0.71f, 38f, 0.152f, 0.15f, 0.15f),
            new Rib(0.22f, 0.76f, 12f, 0.15f, 0.13f, 0.14f),
            new Rib(0.32f, 0.755f, -8f, 0.12f, 0.1f, 0.11f),
            new Rib(0.4f, 0.735f, -10f, 0.075f, 0.066f, 0.075f));

        private static void Beak(Hewn bright)
        {
            bright.Body(
                new Rib(0.32f, 0.755f, 0f, 0.104f, 0.098f, 0.035f),
                new Rib(0.44f, 0.755f, -2f, 0.088f, 0.092f, 0.025f),
                new Rib(0.57f, 0.745f, -10f, 0.066f, 0.074f, 0.02f),
                new Rib(0.67f, 0.71f, -38f, 0.04f, 0.044f, 0.02f),
                new Rib(0.71f, 0.62f, -76f, 0.008f, 0.008f, 0.008f));
            bright.Body(
                new Rib(0.32f, 0.7f, -4f, 0.092f, 0.024f, 0.07f),
                new Rib(0.44f, 0.69f, -4f, 0.074f, 0.022f, 0.06f),
                new Rib(0.55f, 0.68f, 0f, 0.05f, 0.02f, 0.042f),
                new Rib(0.62f, 0.68f, 6f, 0.012f, 0.01f, 0.01f));
        }
    }
}