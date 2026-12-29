using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// The tar cauldron's shape: the game's own cauldron, twice as big and without its handle, hung by two trunnions in a timber
    /// frame that stands on a wall 1 m thick and leans out over its outer face (+z). A fork at the back tips it. The moving
    /// parts, worked by <see cref="TarPour"/>: the kettle, the tar in it, and the stream, a short length of tar that is stretched
    /// to the ground while it pours.
    /// </summary>
    public static class CauldronShape
    {
        public const string Kettle = "kettle", Tar = "tar", Stream = "stream";

        /// <summary>The trunnions, and where the rim is when the kettle is tipped: there the stream begins.</summary>
        public static readonly Vector3 Pivot = new Vector3(0f, 0.86f, 0.42f), Lip = new Vector3(0f, 0.34f, 0.86f);

        /// <summary>The tar's top over the trunnions in a kettle nearly empty and one full.</summary>
        public const float TarLow = -0.16f, TarHigh = 0.34f;

        /// <summary>How long the stream is as it is made, before it is stretched.</summary>
        public const float Poured = 0.33f;

        private const float Size = 2f, Hang = 0.38f, Side = 0.74f;

        private static readonly Swatch pitch = new Swatch(Look.Of("Tar", "tarlump"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 0.6f, 0.6f, true);
        private static readonly Look pot = Look.Of("piece_cauldron", "fi_village_kitchen_cauldron");

        public static void Build(Shape s)
        {
            foreach (float side in new[] { 1f, -1f })
                Trestle(s, side * Side);
            s.Beam(new Vector3(-Side, 0.24f, -0.3f), new Vector3(Side, 0.24f, -0.3f), 0.13f, 0.14f, Swatches.Plank);
            s.Beam(new Vector3(-Side, 0.08f, 0.38f), new Vector3(Side, 0.08f, 0.38f), 0.13f, 0.14f, Swatches.Plank);
            Hung(s.Node(Kettle, Frame.At(Pivot)));
            Tarred(s.Node(Stream, Frame.At(Lip)));
            foreach (float x in new[] { 1f, -1f })
            {
                foreach (float z in new[] { 0.5f, -0.5f })
                    s.Snap("bottom", x, 0f, z);
            }
            s.Snap("center", 0f, 0f, 0f);
        }

        // One side of the frame: a sill, an upright under the trunnion, a strut behind it and an iron-capped bearing.
        private static void Trestle(Shape s, float x)
        {
            float top = Pivot.y, z = Pivot.z - 0.03f;
            s.Beam(new Vector3(x, 0.08f, -0.5f), new Vector3(x, 0.08f, 0.5f), 0.2f, 0.16f, Swatches.Plank, 0.025f);
            s.Beam(new Vector3(x, 0.08f, z), new Vector3(x, top + 0.1f, z), 0.16f, 0.17f, Swatches.Plank, 0.02f);
            s.Beam(new Vector3(x, 0.1f, -0.4f), new Vector3(x, top - 0.12f, z - 0.04f), 0.13f, 0.14f, Swatches.Plank, 0.02f, new Vector3(1f, 0f, 0f));
            s.Box(Frame.At(x, top, z), new Vector3(0.19f, 0.09f, 0.2f), Swatches.Iron, 0, 0.01f);
            s.Box(Frame.At(x, top + 0.09f, z), new Vector3(0.2f, 0.06f, 0.21f), Swatches.Iron, 0, 0.012f);
            s.Collider(Frame.At(x, 0.08f, 0f), new Vector3(0.2f, 0.16f, 1f));
            s.Collider(Frame.At(x, top * 0.5f + 0.06f, z), new Vector3(0.18f, top + 0.12f, 0.18f));
        }

        // The kettle round its trunnions: the pot, an iron band, the axle's stubs and the fork one pushes up to tip it.
        private static void Hung(Shape s)
        {
            Hewn.From("piece_cauldron", "new/cauldron (1)", pot).Between(1, -9f, 0.443f).Scale(Size, Size, Size).Lay(s, Frame.At(0f, -Hang, 0f));
            s.Lathe(Frame.At(0f, -0.05f, 0f), new[] { new Vector2(0.52f, 0f), new Vector2(0.565f, 0.01f), new Vector2(0.565f, 0.1f), new Vector2(0.52f, 0.11f) }, Swatches.Iron, 14);
            foreach (float side in new[] { 1f, -1f })
            {
                s.Log(new Vector3(side * 0.5f, 0f, 0f), new Vector3(side * (Side + 0.13f), 0f, 0f), 0.05f, 0.045f, Swatches.Iron, 8);
                s.Beam(new Vector3(side * 0.61f, -0.02f, 0.06f), new Vector3(side * 0.61f, 0.3f, -0.86f), 0.045f, 0.075f, Swatches.Iron, 0.008f, new Vector3(1f, 0f, 0f));
            }
            s.Log(new Vector3(-0.7f, 0.295f, -0.84f), new Vector3(0.7f, 0.295f, -0.84f), 0.042f, 0.042f, Swatches.Bark, 8);
            s.Collider(Frame.At(0f, 0.08f, 0f), new Vector3(0.98f, 0.76f, 0.98f));
            Shape tar = s.Node(Tar, Frame.At(0f, TarHigh, 0f));
            tar.Lathe(Frame.Identity, new[] { new Vector2(0.44f, -0.02f), new Vector2(0.3f, 0.012f), new Vector2(0f, 0.02f) }, pitch, 14);
        }

        // Dead straight, thick at the lip and drawn thinner as it falls: any bend would be stretched into spikes with it.
        private static void Tarred(Shape s)
        {
            Vector3[] path = new Vector3[9];
            for (int i = 0; i < path.Length; i++)
                path[i] = new Vector3(0f, -Poured * i / (path.Length - 1f), -0.02f);
            s.Sweep(path, t => Mathf.Lerp(0.15f, 0.085f, Mathf.Sqrt(t)) + 0.012f * Mathf.Sin(t * 21f), pitch, 8);
        }
    }
}
