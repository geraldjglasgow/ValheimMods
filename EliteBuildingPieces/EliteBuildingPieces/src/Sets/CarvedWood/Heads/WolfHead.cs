using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Heads
{
    /// <summary>Fenrir's kin: ears up, brows drawn down, the teeth bared, a rough mane down the neck.</summary>
    public static class WolfHead
    {
        public static void Carve(Shape s, Timber t)
        {
            BeastParts beast = new BeastParts(s, t);
            beast.Socket();
            Hewn body = beast.Hew(beast.Body);
            Neck(body);
            Jaw(body);
            BeastParts.Both(side => Ear(body, side));
            BeastParts.Ruff(body, new Vector3(0f, 0.41f, 0f), 0.17f, 7, 0.5f, 0.17f, 0.075f);
            body.Lay();
            Hewn bright = beast.Hew(beast.Bright);
            Teeth(bright);
            Mane(bright);
            bright.Lay();
            BeastParts.Both(side => beast.Eye(new Vector3(side * 0.118f, 0.825f, 0.355f), new Vector3(side, 0.5f, 0.6f), new Vector3(side * -0.45f, -0.4f, 1f), 0.03f));
            beast.Solid(0f, 0.45f, 0f, 0.38f, 0.5f, 0.38f);
            beast.Solid(0.38f, 0.72f, 0f, 0.32f, 0.34f, 0.76f);
        }

        private static void Neck(Hewn body) => body.Body(
            new Rib(0f, 0.1f, 90f, 0.19f, 0.19f, 0.19f, 0.86f),
            new Rib(0f, 0.29f, 90f, 0.185f, 0.19f, 0.19f, 0.78f),
            new Rib(0.01f, 0.47f, 78f, 0.17f, 0.18f, 0.175f),
            new Rib(0.065f, 0.63f, 58f, 0.165f, 0.17f, 0.17f),
            new Rib(0.165f, 0.745f, 32f, 0.172f, 0.155f, 0.175f),
            new Rib(0.28f, 0.79f, 8f, 0.172f, 0.13f, 0.16f),
            new Rib(0.375f, 0.785f, -8f, 0.14f, 0.095f, 0.07f),
            new Rib(0.45f, 0.745f, -8f, 0.095f, 0.068f, 0.05f),
            new Rib(0.6f, 0.73f, -4f, 0.082f, 0.06f, 0.045f),
            new Rib(0.72f, 0.73f, 0f, 0.078f, 0.068f, 0.045f, 0.8f),
            new Rib(0.775f, 0.735f, 0f, 0.05f, 0.045f, 0.028f, 0.8f));

        private static void Jaw(Hewn body) => body.Body(
            new Rib(0.22f, 0.68f, -14f, 0.13f, 0.05f, 0.09f),
            new Rib(0.38f, 0.625f, -20f, 0.1f, 0.03f, 0.065f),
            new Rib(0.52f, 0.58f, -12f, 0.074f, 0.026f, 0.05f),
            new Rib(0.65f, 0.565f, 4f, 0.058f, 0.026f, 0.042f),
            new Rib(0.71f, 0.575f, 16f, 0.03f, 0.02f, 0.022f));

        // Hollow in front: a deep foot, the point forward over it.
        private static void Ear(Hewn body, float side)
        {
            Vector3 foot = new Vector3(side * 0.1f, 0.885f, 0.19f), point = new Vector3(side * 0.15f, 1.15f, 0.13f), hollow = new Vector3(side * 0.112f, 0.9f, 0.195f);
            Vector3 outer = foot + new Vector3(side * 0.075f, -0.05f, 0.03f), inner = foot + new Vector3(side * -0.07f, 0.02f, 0.045f), back = foot + new Vector3(0f, -0.01f, -0.09f);
            Vector3 inside = foot + new Vector3(side * 0.01f, 0.05f, -0.02f);
            body.Flat(inside, outer, back, point).Flat(inside, back, inner, point).Flat(inside, inner, hollow, point).Flat(inside, hollow, outer, point);
        }

        private static void Teeth(Hewn bright) => BeastParts.Both(side =>
        {
            BeastParts.Fang(bright, new Vector3(side * 0.05f, 0.7f, 0.715f), 0.03f, -0.115f);
            BeastParts.Fang(bright, new Vector3(side * 0.06f, 0.7f, 0.615f), 0.024f, -0.06f);
            BeastParts.Fang(bright, new Vector3(side * 0.066f, 0.705f, 0.53f), 0.024f, -0.06f);
            BeastParts.Fang(bright, new Vector3(side * 0.04f, 0.58f, 0.655f), 0.028f, 0.095f);
            BeastParts.Fang(bright, new Vector3(side * 0.056f, 0.595f, 0.55f), 0.024f, 0.055f);
        });

        // Locks down the back of the neck, and a ruff behind the cheeks.
        private static void Mane(Hewn bright)
        {
            foreach ((float y, float z, float up) in new[] { (0.88f, 0.05f, 0.5f), (0.78f, -0.045f, 0.15f), (0.64f, -0.115f, -0.15f), (0.49f, -0.165f, -0.35f) })
                BeastParts.Spike(bright, new Vector3(0f, y, z), new Vector3(0.06f, 0f, 0f), new Vector3(0f, 0.07f, 0.02f), new Vector3(0f, y + up * 0.15f, z - 0.17f));
            BeastParts.Both(side =>
            {
                foreach ((float y, float z, float x) in new[] { (0.76f, 0.17f, 0.155f), (0.66f, 0.12f, 0.15f), (0.56f, 0.1f, 0.145f) })
                    BeastParts.Spike(bright, new Vector3(side * x, y, z), new Vector3(0f, 0.055f, 0.035f), new Vector3(side * 0.03f, 0f, 0f), new Vector3(side * (x + 0.055f), y - 0.1f, z - 0.14f));
            });
        }
    }
}