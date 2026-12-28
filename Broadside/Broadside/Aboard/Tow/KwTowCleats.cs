using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The tow cleat (<c>BS_aboard_towcleat</c>): a pair of bitts for the after part of a launched ship's deck, a coil of
    /// rope on them. In the world it is <see cref="KwTowCleat"/>. Kit axes: x toward the bow, y to port, z up.
    /// </summary>
    public sealed class KwTowCleats : IKwAboardSet
    {
        public const string Id = "towcleat", Label = "Tow cleat", Coil = "coil";

        /// <summary>Where the rope leaves the bitts, over their foot.</summary>
        public const float Height = 0.42f;

        // How far aft it must stand, a share of the ship's length behind its middle.
        private const float Astern = 0.2f;

        private static readonly float[] Sides = { 1f, -1f };

        public int Order => 2;

        public KwAboardDef[] Pieces() => new[]
        {
            new KwAboardDef(Id, Label, Build)
            {
                Description = "Bitts for a launched ship's stern. With a small boat, a raft or a karve lying near, E makes a rope fast to its bow and it follows in your wake, " +
                    "holding you back a little; E again casts it off. Strained too far, the rope parts.",
                Cost = new[] { ("RoundLog", 2), ("Bronze", 1), ("LeatherScraps", 6) },
                Health = 400f,
                Snap = Spot,
            },
        };

        // Where it is aimed, square on the ship, in the after part of it.
        private static KwAboardSpot Spot(KwShipRiders ship, Vector3 aimed)
        {
            KwBpHull? hull = ship.GetComponent<KwShipBody>()?.Hull;
            return new KwAboardSpot(aimed, Quaternion.identity, hull != null && aimed.z > -Astern * hull.Length ? "Build the tow cleat near the ship's stern" : null);
        }

        private static void Build(GameObject piece, GameObject model)
        {
            KwArmMeshes.Child(model.transform, "bitts", Bitts, KwLook.FineWood);
            KwArmMeshes.Child(model.transform, "irons", Irons, KwLook.Bronze);
            Transform coil = KwCannonBody.Node(piece.transform, Coil, Vector3.zero);
            KwArmMeshes.Child(coil, "turns", Turns, KwLook.Leather);
            KwCannonBody.Box(piece.transform, new Vector3(0f, 0f, 0.29f), new Vector3(0.26f, 0.66f, 0.58f));
            piece.AddComponent<KwTowCleat>();
        }

        // A bedded sole, two posts with eased heads and a bar through them.
        private static void Bitts(MeshBuilder b)
        {
            Solid.Box(b, new Vector3(-0.17f, -0.36f, 0f), new Vector3(0.17f, 0.36f, 0.05f));
            foreach (float s in Sides)
            {
                KwRound.Taper(b, new Vector3(0f, s * 0.19f, 0.05f), new Vector3(0f, s * 0.19f, 0.52f), 0.068f, 0.062f, 10);
                KwRound.Taper(b, new Vector3(0f, s * 0.19f, 0.52f), new Vector3(0f, s * 0.19f, 0.58f), 0.075f, 0.045f, 10);
            }
            Solid.Log(b, new Vector3(0f, -0.33f, Height), new Vector3(0f, 0.33f, Height), 0.04f, 8);
        }

        private static void Irons(MeshBuilder b)
        {
            foreach (float s in Sides)
            {
                Solid.Log(b, new Vector3(0f, s * 0.19f, 0.05f), new Vector3(0f, s * 0.19f, 0.09f), 0.082f, 12);
                Solid.Log(b, new Vector3(0f, s * 0.33f, Height), new Vector3(0f, s * 0.355f, Height), 0.046f, 10);
                KwRound.Taper(b, new Vector3(-0.12f, s * 0.31f, 0.05f), new Vector3(-0.12f, s * 0.31f, 0.065f), 0.022f, 0.014f, 6);
                KwRound.Taper(b, new Vector3(0.12f, s * 0.31f, 0.05f), new Vector3(0.12f, s * 0.31f, 0.065f), 0.022f, 0.014f, 6);
            }
        }

        // The rope's figure-of-eight turns round the posts.
        private static void Turns(MeshBuilder b)
        {
            foreach (float s in Sides)
            {
                for (int i = 0; i < 4; i++)
                    KwRound.Ring(b, new Vector3(0f, s * 0.19f, 0.2f + i * 0.036f), new Vector3(0.12f * s, 0f, 1f), 0.078f, 0.018f, 12, 5);
            }
            Solid.Log(b, new Vector3(0.07f, -0.17f, 0.24f), new Vector3(-0.07f, 0.17f, 0.28f), 0.018f, 6);
            Solid.Log(b, new Vector3(-0.07f, -0.17f, 0.28f), new Vector3(0.07f, 0.17f, 0.24f), 0.018f, 6);
        }
    }
}
