using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A stern carving's size and paint as its ZDO and a blueprint keep them (<see cref="Key"/>): "size|colour", its size
    /// against the board as carved (<see cref="Least"/> to <see cref="Most"/>) and its colour's saved name
    /// (<see cref="KwPaint"/>, "" for bare wood). None, or a text that does not read, is the board as carved. Its wood is a
    /// keel's of the tier beside it (<see cref="KwBiomeTiers.Key"/>). Plain data.
    /// </summary>
    public readonly struct KwCarvingSpec
    {
        public const string Key = "bs_carving";
        public const float Least = 0.5f, Most = 2f;
        public static readonly int Hash = Key.GetStableHashCode();
        private readonly float size;

        public KwCarvingSpec(float size, int colour) => (this.size, Colour) = (Mathf.Clamp(size, Least, Most), colour + 1);

        public float Size => size > 0f ? size : 1f;

        // One more than the palette's place, so a spec never set is bare wood.
        private int Colour { get; }

        /// <summary>The colour's place in the palette; -1 for bare wood.</summary>
        public int Paint => Colour - 1;

        public override string ToString() => Size.ToString("0.##", CultureInfo.InvariantCulture) + "|" + (Paint >= 0 ? KwPaint.Names[Paint] : "");

        public static KwCarvingSpec Read(string? text)
        {
            string[] p = (text ?? "").Split('|');
            return p.Length >= 2 && float.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float size) && size > 0f
                ? new KwCarvingSpec(size, KwPaint.IndexOf(p[1])) : default;
        }
    }

    /// <summary>
    /// The stern carvings (CARVINGS.md): boards to hang flat on a stern or a cabin's wall, as the name board is: two dragons
    /// knotted (1.9 m across), a sun wheel in a rope (0.96 m) and a leafed scroll for either quarter (0.9 m long, a piece for
    /// each hand). Fittings of the dock (<see cref="KwFeatures"/>): free there, one wood each on a ship built from the hammer
    /// (<see cref="KwBpCost"/>), saved in blueprints and drawn in a launched ship's look with their size, wood and paint
    /// (<see cref="KwBpMeshSet"/>). A piece's origin is the middle of its back, its front its +z; E on it opens its window
    /// (<see cref="KwCarvingPiece"/>).
    /// </summary>
    public static class KwCarvings
    {
        public const string Prefix = "KW_carving_";
        private const float Thick = 0.06f;

        // Each board: its prefab's end, its name, the carving, whether it is that carving's mirror image, half its width and height.
        private static readonly (string Id, string Label, string Carving, bool Mirrored, Vector2 Half)[] Boards =
        {
            ("dragons", "Carved stern board, dragons", "dragons", false, new Vector2(0.95f, 0.23f)),
            ("sun", "Carved roundel, sun wheel", "sun", false, new Vector2(0.46f, 0.46f)),
            ("scroll_port", "Carved scroll, port quarter", "scroll", false, new Vector2(0.45f, 0.21f)),
            ("scroll_starboard", "Carved scroll, starboard quarter", "scroll", true, new Vector2(0.45f, 0.21f)),
        };

        public static bool Is(string prefab) => prefab.StartsWith(Prefix, StringComparison.Ordinal);

        public static IEnumerable<KwDef> All()
        {
            foreach ((string id, string label, string carving, bool mirrored, Vector2 half) in Boards)
            {
                yield return new KwDef(Prefix + id, label, "fitting")
                {
                    Wood = true, Setup = Setup,
                    Shape = b => Solid.Box(b, new Vector3(0f, -half.x, -half.y), new Vector3(Thick, half.x, half.y)),
                    Model = (scene, piece) => Model(piece, carving, mirrored, half),
                };
            }
        }

        // The carving in Meadows' keel wood, a plain box to aim at and lean on, and the placing box; null without a screen or
        // the carving (then a plain board, Shape).
        private static GameObject? Model(GameObject piece, string name, bool mirrored, Vector2 half)
        {
            KwCarving? carving = KwShipBody.Drawn ? KwCarved.Of(name) : null;
            if (carving == null)
                return null;
            GameObject model = new GameObject("model") { layer = piece.layer };
            model.transform.SetParent(piece.transform, false);
            model.AddComponent<MeshFilter>().sharedMesh = KwCarved.Mesh(mirrored ? carving.Mirrored() : carving, piece.name);
            if (KwBiomeLooks.For(KwPart.Keel, KwBiomeTiers.Meadows) is Material wood)
                model.AddComponent<MeshRenderer>().sharedMaterial = wood;
            else
                model.AddComponent<MeshRenderer>();
            BoxCollider box = model.AddComponent<BoxCollider>();
            (box.center, box.size) = (new Vector3(0f, 0f, Thick / 2f), new Vector3(2f * half.x, 2f * half.y, Thick));
            KwPrefabs.Anchor(model);
            return model;
        }

        private static void Setup(GameObject prefab)
        {
            prefab.AddComponent<KwCarvingPiece>();
            prefab.GetComponent<Piece>().m_description = "Hang it on the stern, its front turned out (the rotate key turns it). E on it sets its size, wood and paint.";
        }

        /// <summary>The look a carving wears: its tier's keel wood, in its paint.</summary>
        public static Material? Look(KwCarvingSpec spec, KwBiomeTier tier)
        {
            Material? wood = KwBiomeLooks.For(KwPart.Keel, tier);
            return spec.Paint >= 0 ? KwPaintLooks.Over(wood, spec.Paint) : wood;
        }

        /// <summary>The look of a blueprint's carving, from its saved values.</summary>
        public static Material? Look(List<KwBpValue> data) => Look(Of(data), KwBiomeTiers.Of(data));

        /// <summary>A blueprint piece's place, a carving's grown to its size.</summary>
        public static Matrix4x4 Placed(KwBpPiece piece, Matrix4x4 at) => Is(piece.Prefab) ? at * Matrix4x4.Scale(Vector3.one * Of(piece.Data).Size) : at;

        private static KwCarvingSpec Of(List<KwBpValue> data) => KwCarvingSpec.Read(KwBpData.Text(data, KwCarvingSpec.Hash));
    }
}
