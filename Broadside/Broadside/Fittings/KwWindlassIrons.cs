using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The anchor windlass's ironwork by its tier (<see cref="KwFittedKit"/>), in kit axes, over
    /// <see cref="KwAnchorShapes"/>'s own timber: from the Black Forest on its drum's flanges hooped, a ratchet beside the
    /// port flange with the pawl that holds it, a band and a bearing plate on each cheek and its cranks of metal; straps over
    /// the sleepers from the Swamp, shoes on the rail's ends from the Mountains, caps on the crank handles and bolts round the
    /// bearings from the Plains, an inlaid line along the rail and up the cheeks from the Mistlands, bosses on the cranks from
    /// the Ashlands. The hoops stand 1 cm out of the flanges, well inside the room its cable is led with
    /// (<see cref="KwAnchorRoute.Clear"/>). Its anchor is of the same metal (<see cref="KwFittedLooks"/>).
    /// </summary>
    public static class KwWindlassIrons
    {
        private const float Axle = KwAnchorShapes.Axle, Ratchet = 0.15f;
        private const int Teeth = 14;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Across = new Vector3(0f, 1f, 0f), Up = new Vector3(0f, 0f, 1f);

        public static void Windlass(KwFittedKit k)
        {
            Pawl(k);
            foreach (float s in Sides)
            {
                KwFittedKit.Ring(k.Metal, new Vector3(0f, s * (KwAnchorShapes.FlangeIn + KwAnchorShapes.FlangeOut) / 2f, Axle), Across, KwAnchorShapes.Flange - 0.002f, 0.012f, 14, 4);
                Cheek(k, s);
                Crank(k, s);
                if (k.Rank >= 2)
                    Sleeper(k, s);
                if (k.Rank >= 3)
                    Rail(k, s);
            }
            if (k.Rank >= 5)
                k.Inlay(new Vector3(-0.012f, -0.42f, 0.88f), new Vector3(0.012f, 0.42f, 0.885f));
        }

        // The toothed ring between the port flange and its cheek, and the pawl from under the rail down into it.
        private static void Pawl(KwFittedKit k)
        {
            const float y0 = 0.372f, y1 = 0.394f;
            k.Rod(new Vector3(0f, y0, Axle), new Vector3(0f, y1, Axle), Ratchet, Teeth);
            for (int i = 0; i < Teeth; i++)
            {
                float a = i * 2f * Mathf.PI / Teeth, c = a + 0.16f, d = a + 0.32f;
                KwFittedKit.Bar(k.Metal,
                    On(a, 0.14f, y0), On(d, 0.14f, y0), On(d, 0.155f, y0), On(c, 0.182f, y0),
                    On(a, 0.14f, y1), On(d, 0.14f, y1), On(d, 0.155f, y1), On(c, 0.182f, y1));
            }
            Vector3 hung = new Vector3(0.05f, (y0 + y1) / 2f, 0.80f), bite = On(1.95f, 0.17f, (y0 + y1) / 2f);
            KwFittedKit.Rod(k.Metal, hung, bite, 0.014f, 0.01f, 6);
            k.Rod(hung - Across * 0.02f, hung + Across * 0.02f, 0.022f, 8);
        }

        // A point round the drum's axle: an angle from the bow up, a radius, a place along it.
        private static Vector3 On(float angle, float radius, float y) => new Vector3(radius * Mathf.Cos(angle), y, Axle + radius * Mathf.Sin(angle));

        // A band round the cheek over the axle, a plate round the axle on its outer face, bolted from the Plains on, and a
        // line up it from the Mistlands.
        private static void Cheek(KwFittedKit k, float s)
        {
            k.Plate(new Vector3(-0.121f, s * 0.394f, 0.64f), new Vector3(0.121f, s * 0.526f, 0.69f));
            k.Plate(new Vector3(-0.165f, s * 0.394f, 0.16f), new Vector3(0.165f, s * 0.526f, 0.21f));
            Vector3 at = new Vector3(0f, s * 0.52f, Axle), way = Across * s;
            k.Rod(at, at + way * 0.012f, 0.085f, 12);
            for (int i = 0; i < 6 && k.Rank >= 4; i++)
                k.Stud(On(i * Mathf.PI / 3f, 0.068f, s * 0.532f), way, 0.009f);
            foreach (float x in Sides)
            {
                if (k.Rank >= 5)
                    k.Inlay(new Vector3(x * 0.075f, s * 0.52f, 0.23f), new Vector3(x * 0.09f, s * 0.524f, 0.42f));
            }
        }

        // The crank's arm in metal from the axle to its handle, a cap on the handle's end, a boss on the axle's.
        private static void Crank(KwFittedKit k, float s)
        {
            k.Plate(new Vector3(-0.034f, s * 0.596f, Axle - 0.034f), new Vector3(0.034f, s * 0.644f, Axle + 0.304f));
            k.Rod(new Vector3(0f, s * 0.592f, Axle), new Vector3(0f, s * 0.65f, Axle), 0.055f, 10);
            k.Rod(new Vector3(0f, s * 0.644f, Axle + 0.27f), new Vector3(0f, s * 0.665f, Axle + 0.27f), 0.034f, 8);
            if (k.Rank >= 4)
                k.Rod(new Vector3(0f, s * 0.80f, Axle + 0.27f), new Vector3(0f, s * 0.828f, Axle + 0.27f), 0.032f, 8);
            if (k.Rank >= 6)
                k.Boss(new Vector3(0f, s * 0.65f, Axle), Across * s, 0.04f);
        }

        // Two straps over a sleeper, a bolt in each.
        private static void Sleeper(KwFittedKit k, float s)
        {
            foreach (float x in new[] { -0.28f, 0.28f })
            {
                k.Plate(new Vector3(x - 0.028f, s * 0.374f, 0f), new Vector3(x + 0.028f, s * 0.546f, 0.087f));
                k.Stud(new Vector3(x, s * 0.46f, 0.087f), Up, 0.014f);
            }
        }

        // A shoe over the rail's end, bolted down.
        private static void Rail(KwFittedKit k, float s)
        {
            k.Plate(new Vector3(-0.066f, s * 0.435f, 0.795f), new Vector3(0.066f, s * 0.527f, 0.887f));
            k.Stud(new Vector3(0f, s * 0.48f, 0.887f), Up, 0.014f);
        }
    }
}
