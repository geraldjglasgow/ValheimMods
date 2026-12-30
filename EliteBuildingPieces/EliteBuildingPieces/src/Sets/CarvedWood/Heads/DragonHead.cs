using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Heads
{
    /// <summary>
    /// The dragon of a longship's stem: a neck in a swan's bend with a comb along its back, horns laid back, the mouth open on
    /// its fangs, a curling tongue.
    /// </summary>
    public static class DragonHead
    {
        public static void Carve(Shape s, Timber t)
        {
            BeastParts beast = new BeastParts(s, t);
            beast.Socket();
            Hewn body = beast.Hew(beast.Body);
            Neck(body);
            Jaws(body);
            BeastParts.Both(side => Horn(body, side));
            body.Lay();
            Hewn bright = beast.Hew(beast.Bright, 20f);
            Comb(bright);
            Fangs(bright);
            Tongue(bright);
            bright.Lay();
            BeastParts.Both(side => beast.Eye(new Vector3(side * 0.128f, 1.055f, 0.40f), new Vector3(side, 0.35f, 0.25f), new Vector3(0f, 0.25f, 1f), 0.036f));
            beast.Solid(0f, 0.5f, 0f, 0.32f, 0.6f, 0.34f);
            beast.Solid(0.4f, 0.93f, 0f, 0.3f, 0.32f, 0.84f);
        }

        private static void Neck(Hewn body) => body.Body(
            new Rib(0f, 0.1f, 90f, 0.185f, 0.185f, 0.185f, 0.86f),
            new Rib(-0.01f, 0.3f, 90f, 0.165f, 0.18f, 0.17f, 0.8f),
            new Rib(-0.01f, 0.52f, 82f, 0.145f, 0.17f, 0.15f),
            new Rib(0.045f, 0.73f, 64f, 0.14f, 0.165f, 0.15f),
            new Rib(0.15f, 0.89f, 40f, 0.15f, 0.16f, 0.17f),
            new Rib(0.28f, 0.965f, 14f, 0.168f, 0.135f, 0.17f),
            new Rib(0.41f, 0.995f, 4f, 0.15f, 0.11f, 0.075f),
            new Rib(0.53f, 0.99f, 0f, 0.105f, 0.07f, 0.05f),
            new Rib(0.68f, 0.995f, 10f, 0.09f, 0.062f, 0.045f),
            new Rib(0.79f, 1.03f, 26f, 0.092f, 0.085f, 0.05f, 0.8f),
            new Rib(0.86f, 1.06f, 32f, 0.055f, 0.045f, 0.035f, 0.8f));

        private static void Jaws(Hewn body) => body.Body(
            new Rib(0.22f, 0.86f, -12f, 0.13f, 0.05f, 0.09f),
            new Rib(0.4f, 0.8f, -16f, 0.108f, 0.035f, 0.07f),
            new Rib(0.57f, 0.755f, -8f, 0.078f, 0.028f, 0.05f),
            new Rib(0.69f, 0.755f, 12f, 0.06f, 0.028f, 0.045f),
            new Rib(0.76f, 0.785f, 34f, 0.03f, 0.02f, 0.025f));

        // Laid back from behind the eye, its point turned up.
        private static void Horn(Hewn body, float side) => body.Body(
            new Rib(0.31f, 1.07f, 160f, 0.05f, 0.05f, 0.05f, 0.74f, side * 0.09f),
            new Rib(0.17f, 1.13f, 164f, 0.045f, 0.05f, 0.045f, 0.74f, side * 0.13f),
            new Rib(0.02f, 1.16f, 160f, 0.034f, 0.038f, 0.034f, 0.74f, side * 0.165f),
            new Rib(-0.1f, 1.225f, 140f, 0.004f, 0.004f, 0.004f, 0.74f, side * 0.18f));

        // Along the back of the neck, each lock over the next one below.
        private static void Comb(Hewn bright)
        {
            Vector3[] feet = { new Vector3(0f, 0.36f, -0.16f), new Vector3(0f, 0.52f, -0.16f), new Vector3(0f, 0.68f, -0.13f), new Vector3(0f, 0.83f, -0.06f), new Vector3(0f, 0.95f, 0.04f) };
            Vector3[] ways = { new Vector3(0f, -0.35f, -1f), new Vector3(0f, -0.2f, -1f), new Vector3(0f, 0f, -1f), new Vector3(0f, 0.3f, -1f), new Vector3(0f, 0.65f, -1f) };
            for (int i = 0; i < feet.Length; i++)
            {
                Vector3 way = ways[i].normalized, along = new Vector3(0f, -way.z, way.y);
                BeastParts.Spike(bright, feet[i], along * 0.085f, new Vector3(0.042f, 0f, 0f), feet[i] + way * 0.16f - along * 0.05f);
            }
        }

        private static void Fangs(Hewn bright) => BeastParts.Both(side =>
        {
            BeastParts.Fang(bright, new Vector3(side * 0.058f, 0.995f, 0.775f), 0.03f, -0.12f);
            BeastParts.Fang(bright, new Vector3(side * 0.066f, 0.955f, 0.655f), 0.028f, -0.085f);
            BeastParts.Fang(bright, new Vector3(side * 0.072f, 0.95f, 0.54f), 0.026f, -0.07f);
            BeastParts.Fang(bright, new Vector3(side * 0.04f, 0.77f, 0.7f), 0.028f, 0.1f);
            BeastParts.Fang(bright, new Vector3(side * 0.056f, 0.77f, 0.58f), 0.026f, 0.075f);
        });

        private static void Tongue(Hewn bright) => bright.Body(
            new Rib(0.36f, 0.855f, 0f, 0.05f, 0.022f, 0.022f),
            new Rib(0.56f, 0.865f, 6f, 0.046f, 0.022f, 0.022f),
            new Rib(0.76f, 0.885f, 4f, 0.042f, 0.02f, 0.02f),
            new Rib(0.88f, 0.87f, -28f, 0.036f, 0.018f, 0.018f),
            new Rib(0.95f, 0.8f, -60f, 0.006f, 0.005f, 0.005f));
    }
}