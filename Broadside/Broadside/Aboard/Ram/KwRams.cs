using System.Linq;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The rams (<c>BS_aboard_ram_&lt;biome&gt;</c>): a shod beam on the stem at the waterline, snapped there when the bow is
    /// aimed at (<see cref="Snap"/>; one a ship). In the world it is <see cref="KwRam"/>. Kit axes: x ahead, y to port, z up,
    /// the origin on the stem's face at the waterline.
    /// </summary>
    public sealed class KwRams : IKwAboardSet
    {
        public const string Id = "ram_", StrapLeft = "strap_l", StrapRight = "strap_r";

        /// <summary>How far ahead of the stem its point is; how long its side straps are.</summary>
        public const float Reach = 1.05f, Strap = 1.15f;

        // How near the bow the ship must be aimed at (the piece placed is looked for within 5 m of the aim).
        private const float Near = 4.5f;

        private static readonly float[] Sides = { 1f, -1f };

        public int Order => 0;

        public KwAboardDef[] Pieces() => KwRamTiers.All.Select(Piece).ToArray();

        private static KwAboardDef Piece(KwRamTier tier) => new KwAboardDef(tier.Id, tier.Label, (piece, model) => Build(piece, model, tier))
        {
            Description = "A shod beam for a launched ship's bow, at the waterline. Driven into a creature at speed it strikes hard: harder the faster and heavier the ship. " +
                "It hurts other ships and players only as PvP allows, and spares its own ship the knock. Mend it with the hammer.",
            Cost = tier.Cost,
            Health = tier.Health,
            Snap = Snap,
        };

        // At the stem, on the waterline, facing ahead.
        private static KwAboardSpot Snap(KwShipRiders ship, Vector3 aimed)
        {
            KwShipHydro? hydro = ship.GetComponent<KwShipHydro>();
            KwBpHull? hull = ship.GetComponent<KwShipBody>()?.Hull;
            if (hydro == null || hull == null || KwHullProbe.Stem(ship, hydro.Waterline, hull.Length + 5f) is not float stem)
                return new KwAboardSpot(aimed, Quaternion.identity, "This ship has no stem for a ram");
            Vector3 at = new Vector3(0f, hydro.Waterline, stem);
            if ((at - aimed).magnitude > Near)
                return new KwAboardSpot(aimed, Quaternion.identity, "Aim at the ship's bow: the ram goes on its stem, at the waterline");
            return new KwAboardSpot(at, Quaternion.identity, Has(ship) ? "This ship has a ram already" : null);
        }

        private static bool Has(KwShipRiders ship) => ship.Riders.Any(r => r != null && r.GetComponent<KwRam>() != null);

        private static void Build(GameObject piece, GameObject model, KwRamTier tier)
        {
            KwArmMeshes.Child(model.transform, "beam", Beam, tier.Tier.Wood);
            KwArmMeshes.Child(model.transform, "head", Head, tier.Tier.Tip);
            KwArmMeshes.Child(model.transform, "bands", Bands, tier.Tier.Band);
            foreach ((string name, float side) in new[] { (StrapLeft, 1f), (StrapRight, -1f) })
            {
                Transform strap = KwCannonBody.Node(piece.transform, name, new Vector3(0f, side * 0.06f, 0f));
                strap.localRotation = Turned(side, 20f);
                KwArmMeshes.Child(strap, "wood", b => Wale(b, side), tier.Tier.Wood);
                KwArmMeshes.Child(strap, "band", b => Irons(b, side), tier.Tier.Band);
            }
            KwCannonBody.Box(piece.transform, new Vector3(0.35f, 0f, 0f), new Vector3(1.4f, 0.34f, 0.36f));
            piece.AddComponent<KwRam>();
        }

        /// <summary>A strap swung in along the hull: so many degrees off straight aft, out to its side.</summary>
        public static Quaternion Turned(float side, float degrees) => Quaternion.AngleAxis(side * degrees, Vector3.up);

        // The beam: from inside the stem, tapering ahead to the head.
        private static void Beam(MeshBuilder b) => Solid.Hexa(b, new[]
        {
            new Vector3(-0.4f, -0.16f, -0.18f), new Vector3(0.62f, -0.1f, -0.1f), new Vector3(0.62f, 0.1f, -0.1f), new Vector3(-0.4f, 0.16f, -0.18f),
            new Vector3(-0.4f, -0.16f, 0.18f), new Vector3(0.62f, -0.1f, 0.1f), new Vector3(0.62f, 0.1f, 0.1f), new Vector3(-0.4f, 0.16f, 0.18f),
        });

        // The head: a socket over the beam's end, a blunt wedge, and three fins either side as the old bronze rams have.
        private static void Head(MeshBuilder b)
        {
            Solid.Hexa(b, new[]
            {
                new Vector3(0.42f, -0.135f, -0.14f), new Vector3(0.7f, -0.12f, -0.12f), new Vector3(0.7f, 0.12f, -0.12f), new Vector3(0.42f, 0.135f, -0.14f),
                new Vector3(0.42f, -0.135f, 0.14f), new Vector3(0.7f, -0.12f, 0.12f), new Vector3(0.7f, 0.12f, 0.12f), new Vector3(0.42f, 0.135f, 0.14f),
            });
            Solid.Hexa(b, new[]
            {
                new Vector3(0.7f, -0.05f, -0.17f), new Vector3(Reach, -0.03f, -0.13f), new Vector3(Reach, 0.03f, -0.13f), new Vector3(0.7f, 0.05f, -0.17f),
                new Vector3(0.7f, -0.05f, 0.17f), new Vector3(Reach, -0.03f, 0.13f), new Vector3(Reach, 0.03f, 0.13f), new Vector3(0.7f, 0.05f, 0.17f),
            });
            foreach (float z in new[] { -0.1f, 0f, 0.1f })
                Fin(b, z);
        }

        private static void Fin(MeshBuilder b, float z)
        {
            const float half = 0.022f;
            Solid.Hexa(b, new[]
            {
                new Vector3(0.5f, -0.16f, z - half), new Vector3(Reach - 0.03f, -0.13f, z - half * 0.6f), new Vector3(Reach - 0.03f, 0.13f, z - half * 0.6f), new Vector3(0.5f, 0.16f, z - half),
                new Vector3(0.5f, -0.16f, z + half), new Vector3(Reach - 0.03f, -0.13f, z + half * 0.6f), new Vector3(Reach - 0.03f, 0.13f, z + half * 0.6f), new Vector3(0.5f, 0.16f, z + half),
            });
        }

        // Two bands round the beam ahead of the stem, a bolt's head on each of their sides.
        private static void Bands(MeshBuilder b)
        {
            foreach (float x in new[] { 0.08f, 0.28f })
            {
                float half = Mathf.Lerp(0.16f, 0.1f, (x + 0.4f) / 1.02f) + 0.012f, tall = Mathf.Lerp(0.18f, 0.1f, (x + 0.4f) / 1.02f) + 0.012f;
                Solid.Box(b, new Vector3(x, -half, -tall), new Vector3(x + 0.07f, half, tall));
                foreach (float s in Sides)
                    Solid.Log(b, new Vector3(x + 0.035f, s * half, 0f), new Vector3(x + 0.035f, s * (half + 0.018f), 0f), 0.022f, 6);
            }
        }

        // A timber along the hull from the stem aft, in the strap's own frame, thinner at its after end.
        private static void Wale(MeshBuilder b, float side)
        {
            float a = side * 0.01f, c = side * 0.085f, d = side * 0.045f;
            Solid.Hexa(b, new[]
            {
                new Vector3(-Strap, Mathf.Min(a, d), -0.05f), new Vector3(0.14f, Mathf.Min(a, c), -0.09f), new Vector3(0.14f, Mathf.Max(a, c), -0.09f), new Vector3(-Strap, Mathf.Max(a, d), -0.05f),
                new Vector3(-Strap, Mathf.Min(a, d), 0.05f), new Vector3(0.14f, Mathf.Min(a, c), 0.09f), new Vector3(0.14f, Mathf.Max(a, c), 0.09f), new Vector3(-Strap, Mathf.Max(a, d), 0.05f),
            });
        }

        // Three straps across the timber with a bolt each.
        private static void Irons(MeshBuilder b, float side)
        {
            foreach (float x in new[] { -0.95f, -0.55f, -0.15f })
            {
                float out1 = side * Mathf.Lerp(0.045f, 0.085f, (x + Strap) / (Strap + 0.14f)), tall = Mathf.Lerp(0.05f, 0.09f, (x + Strap) / (Strap + 0.14f)) + 0.025f;
                Solid.Box(b, new Vector3(x - 0.03f, Mathf.Min(0f, out1 + side * 0.01f), -tall), new Vector3(x + 0.03f, Mathf.Max(0f, out1 + side * 0.01f), tall));
                Solid.Log(b, new Vector3(x, out1, 0f), new Vector3(x, out1 + side * 0.026f, 0f), 0.02f, 6);
            }
        }
    }
}
