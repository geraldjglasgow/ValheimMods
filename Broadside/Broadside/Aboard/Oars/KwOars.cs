using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The rowing bench with its oar (<c>BS_aboard_oar</c>), set by the side when the deck near it is aimed at
    /// (<see cref="KwOarLay"/>). In the world it is <see cref="KwOar"/>. Its parts are made for a standard side and laid to
    /// the ship's own once aboard: the bench (a seat, its two trestles stretched to its height and a stretcher for the
    /// feet) and the oar about its rowlock (its loom inboard, its shaft and blade outboard, stretched to length). Kit axes: x
    /// toward the bow, y to port, z up; the oar's own: x outboard along it.
    /// </summary>
    public sealed class KwOars : IKwAboardSet
    {
        public const string Id = "oar", Label = "Rowing bench";
        public const string Seat = "seat", Legs = "legs", Feet = "stretcher", Oar = "oar", Shaft = "shaft", Rowlock = "rowlock", Attach = "attachpoint";

        /// <summary>The length its shaft is drawn at; where along the loom his fists hold it (inboard of the rowlock), one each side.</summary>
        public const float Drawn = 3.6f, Loom = 1.22f, Grip = 0.95f, Fists = 0.14f;

        private const float SeatThick = 0.05f;

        public int Order => 1;

        public KwAboardDef[] Pieces() => new[]
        {
            new KwAboardDef(Id, Label, Build)
            {
                Description = "A bench and an oar for one of the crew, built by a launched ship's side. Sit down and you row whenever the helmsman rows, or the sails hang empty: " +
                    "each oar makes the ship faster under oars and handier at the turn, for stamina. A small boat needs few, a great ship many.",
                Cost = new[] { ("Wood", 8), ("FineWood", 4), ("LeatherScraps", 2) },
                Health = 300f,
                Snap = KwOarLay.Spot,
            },
        };

        private static void Build(GameObject piece, GameObject model)
        {
            Transform root = piece.transform;
            Transform seat = KwCannonBody.Node(root, Seat, new Vector3(0f, 0f, 0.45f));
            KwArmMeshes.Child(seat, "board", Board, KwLook.FineWood);
            Transform legs = KwCannonBody.Node(root, Legs, Vector3.zero);
            legs.localScale = new Vector3(1f, 0.45f, 1f);
            // the "model" carries the trestles: something of the piece is always there for its icon and its wear
            KwArmMeshes.Child(legs, "trestles", Trestles, KwLook.Planks);
            KwArmMeshes.Child(model.transform, "sole", Sole, KwLook.Planks);
            Transform feet = KwCannonBody.Node(root, Feet, new Vector3(-0.62f, 0f, 0f));
            KwArmMeshes.Child(feet, "bar", Stretcher, KwLook.Planks);
            BoxCollider box = KwCannonBody.Box(root, new Vector3(0f, 0f, 0.22f), new Vector3(0.3f, 0.78f, 0.44f));
            box.isTrigger = false;
            KwCannonBody.Node(seat, Attach, Vector3.zero).localRotation = Quaternion.LookRotation(Vector3.back);
            OarParts(root);
            piece.AddComponent<KwOar>();
        }

        private static void OarParts(Transform root)
        {
            Transform rowlock = KwCannonBody.Node(root, Rowlock, new Vector3(-KwOarLay.Aft, KwOarLay.Inboard, 0.85f));
            KwArmMeshes.Child(rowlock, "thole", Thole, KwLook.FineWood);
            KwArmMeshes.Child(rowlock, "grommet", Grommet, KwLook.Leather);
            Transform oar = KwCannonBody.Node(root, Oar, new Vector3(-KwOarLay.Aft, KwOarLay.Inboard, 0.85f));
            oar.localRotation = Quaternion.LookRotation(new Vector3(-1f, 0f, 0f));
            KwArmMeshes.Child(oar, "loom", LoomShape, KwLook.FineWood);
            KwArmMeshes.Child(oar, "leather", Leather, KwLook.Leather);
            KwArmMeshes.Child(oar, Shaft, ShaftShape, KwLook.FineWood);
        }

        // The seat: a board with its edges eased, its top at the seat's own height.
        private static void Board(MeshBuilder b) => Solid.Hexa(b, new[]
        {
            new Vector3(-0.15f, -0.38f, -SeatThick), new Vector3(0.15f, -0.38f, -SeatThick), new Vector3(0.15f, 0.38f, -SeatThick), new Vector3(-0.15f, 0.38f, -SeatThick),
            new Vector3(-0.135f, -0.365f, 0f), new Vector3(0.135f, -0.365f, 0f), new Vector3(0.135f, 0.365f, 0f), new Vector3(-0.135f, 0.365f, 0f),
        });

        // Two trestles a metre tall under the seat's ends (stretched to its height), splayed at the foot.
        private static void Trestles(MeshBuilder b)
        {
            foreach (float s in new[] { -1f, 1f })
            {
                float y0 = Mathf.Min(s * 0.27f, s * 0.32f), y1 = Mathf.Max(s * 0.27f, s * 0.32f);
                Solid.Hexa(b, new[]
                {
                    new Vector3(-0.17f, y0, 0f), new Vector3(0.17f, y0, 0f), new Vector3(0.17f, y1, 0f), new Vector3(-0.17f, y1, 0f),
                    new Vector3(-0.11f, y0, 0.9f), new Vector3(0.11f, y0, 0.9f), new Vector3(0.11f, y1, 0.9f), new Vector3(-0.11f, y1, 0.9f),
                });
            }
            Solid.Box(b, new Vector3(-0.02f, -0.27f, 0.45f), new Vector3(0.02f, 0.27f, 0.6f));
        }

        // The sleepers the trestles stand on, running aft to the stretcher.
        private static void Sole(MeshBuilder b)
        {
            foreach (float s in new[] { -1f, 1f })
                Solid.Box(b, new Vector3(-0.7f, Mathf.Min(s * 0.26f, s * 0.33f), 0f), new Vector3(0.2f, Mathf.Max(s * 0.26f, s * 0.33f), 0.035f));
        }

        // The bar his feet push against, on two chocks.
        private static void Stretcher(MeshBuilder b)
        {
            Solid.Log(b, new Vector3(0f, -0.34f, 0.12f), new Vector3(0f, 0.34f, 0.12f), 0.035f, 8);
            foreach (float s in new[] { -1f, 1f })
                Solid.Box(b, new Vector3(-0.06f, Mathf.Min(s * 0.26f, s * 0.33f), 0.03f), new Vector3(0.06f, Mathf.Max(s * 0.26f, s * 0.33f), 0.13f));
        }

        // Two thole pins on a block on the side's top, the oar between them.
        private static void Thole(MeshBuilder b)
        {
            Solid.Box(b, new Vector3(-0.13f, -0.04f, -0.09f), new Vector3(0.13f, 0.04f, -0.04f));
            foreach (float s in new[] { -1f, 1f })
                KwRound.Taper(b, new Vector3(s * 0.065f, 0f, -0.05f), new Vector3(s * 0.065f, 0f, 0.1f), 0.018f, 0.013f, 8);
        }

        private static void Grommet(MeshBuilder b) => KwRound.Ring(b, new Vector3(0.045f, 0f, 0f), new Vector3(0f, 1f, 0f), 0.05f, 0.009f, 10, 5);

        // The loom: thick at the rowlock, down to a grip at its end.
        private static void LoomShape(MeshBuilder b)
        {
            KwRound.Taper(b, new Vector3(-Loom, 0f, 0f), new Vector3(-0.72f, 0f, 0f), 0.021f, 0.023f, 8);
            KwRound.Taper(b, new Vector3(-0.72f, 0f, 0f), new Vector3(-0.64f, 0f, 0f), 0.023f, 0.038f, 8);
            KwRound.Taper(b, new Vector3(-0.64f, 0f, 0f), Vector3.zero, 0.038f, 0.04f, 8);
        }

        private static void Leather(MeshBuilder b) => Solid.Log(b, new Vector3(-0.12f, 0f, 0f), new Vector3(0.12f, 0f, 0f), 0.044f, 10);

        // Outboard: the shaft down to its neck, and the blade, broad and flat, upright in the water.
        private static void ShaftShape(MeshBuilder b)
        {
            const float neck = Drawn - 0.95f;
            KwRound.Taper(b, Vector3.zero, new Vector3(neck, 0f, 0f), 0.04f, 0.026f, 8);
            Solid.Hexa(b, new[]
            {
                new Vector3(neck - 0.06f, -0.018f, -0.024f), new Vector3(Drawn - 0.55f, -0.012f, -0.085f), new Vector3(Drawn - 0.55f, 0.012f, -0.085f), new Vector3(neck - 0.06f, 0.018f, -0.024f),
                new Vector3(neck - 0.06f, -0.018f, 0.024f), new Vector3(Drawn - 0.55f, -0.012f, 0.085f), new Vector3(Drawn - 0.55f, 0.012f, 0.085f), new Vector3(neck - 0.06f, 0.018f, 0.024f),
            });
            Solid.Hexa(b, new[]
            {
                new Vector3(Drawn - 0.55f, -0.012f, -0.085f), new Vector3(Drawn, -0.007f, -0.08f), new Vector3(Drawn, 0.007f, -0.08f), new Vector3(Drawn - 0.55f, 0.012f, -0.085f),
                new Vector3(Drawn - 0.55f, -0.012f, 0.085f), new Vector3(Drawn, -0.007f, 0.08f), new Vector3(Drawn, 0.007f, 0.08f), new Vector3(Drawn - 0.55f, 0.012f, 0.085f),
            });
        }
    }
}
