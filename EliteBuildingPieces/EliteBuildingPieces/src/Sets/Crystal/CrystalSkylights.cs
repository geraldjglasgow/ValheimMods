using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// The skylights: one roof tile of the game's (2 m wide, 26 or 45 degrees, on the same pivot, slope and snap points)
    /// with a crystal window in a raised curb, in the stuff of the roof it goes with (<see cref="SkylightStuff"/>). The
    /// tiles above and below lap about 60 cm into its place, so the window lies between them and its own covering closes
    /// the rest. Its collider is the roof tile's own, so it keeps the rain out like one.
    /// </summary>
    public static class CrystalSkylights
    {
        private const float Curb = RoofOpening.Half, Wide = 0.14f, Under = -0.13f, Over = 0.19f, Lie = 0.06f;

        private static readonly RoofOpening low = new RoofOpening(26.565f, 0.5f, 1.118f, -0.6f, 0.52f, -1.48f);
        private static readonly RoofOpening steep = new RoofOpening(45f, 0f, 1.414f, -0.84f, 0.6f, -1.79f);

        public static void Low26(Shape s, SkylightStuff stuff)
        {
            Build(s, low, stuff, 2);
            RoofOpening.Snaps(s, 0f);
        }

        public static void Steep45(Shape s, SkylightStuff stuff)
        {
            Build(s, steep, stuff, 3);
            RoofOpening.Snaps(s, -1f);
        }

        public static void Dress26(GameObject piece) => Dress(piece, low);

        public static void Dress45(GameObject piece) => Dress(piece, steep);

        private static void Dress(GameObject piece, RoofOpening tile)
        {
            DressRoof(piece);
            RainCover.Add(piece, new[]
            {
                tile.At.Point(new Vector3(-Curb, tile.Low, 0.05f)), tile.At.Point(new Vector3(-Curb, tile.High, 0.05f)),
                tile.At.Point(new Vector3(Curb, tile.High, 0.05f)), tile.At.Point(new Vector3(Curb, tile.Low, 0.05f)),
            }, tile.At.Z);
        }

        /// <summary>
        /// A window that is a piece of the roof: light in, its colliders tagged as the game's own roof tiles are. Neither rain
        /// nor heavy snow wears it, as they do not wear those: else it would fall out of a roof that stands.
        /// </summary>
        public static void DressRoof(GameObject piece)
        {
            CrystalSet.Framed(piece);
            WearNTear wear = piece.GetComponent<WearNTear>();
            (wear.m_snowDamageImmune, wear.m_noRoofWear) = (true, false);
            RainCover.Roof(piece);
        }

        private static void Build(Shape s, RoofOpening tile, SkylightStuff stuff, int rows)
        {
            const float inner = Curb - Wide * 0.5f;
            tile.Deck(s, stuff);
            Frames(s, tile, stuff);
            Rect clear = Rect.MinMaxRect(-inner, tile.Low + Wide * 0.5f, inner, tile.High - Wide * 0.5f);
            Frame glass = tile.At.Move(0f, 0f, Lie);
            Fretwork.Lattice(s, glass, clear, 2, rows, stuff.Bars,
                pane => CrystalPanes.Pane(s, glass.Move(0f, 0f, s.Vary(-0.01f, 0.01f)), pane.xMin, pane.xMax, pane.yMin, pane.yMax));
            tile.Covering(s, stuff, Wide);
            s.Collider(tile.At.Move(0f, 0f, 0.02f), new Vector3(2f, tile.Top * 2f + 0.03f, 0.15f));
        }

        // The curb: its head and foot reach across the tile under the boards, like the game's cross beam.
        private static void Frames(Shape s, RoofOpening tile, SkylightStuff stuff)
        {
            const float inner = (Curb - Wide * 0.5f) * 2f, rise = (Over + Under) * 0.5f;
            float middle = (tile.Low + tile.High) * 0.5f, length = tile.High - tile.Low;
            foreach (float side in new[] { -1f, 1f })
                s.Add(TimberCasing.Plank(new Vector3(Wide, length + Wide, Over - Under), 1, 0.02f), tile.At.Move(side * Curb, middle, rise), stuff.Curb);
            foreach (float y in new[] { tile.Low, tile.High })
            {
                s.Add(TimberCasing.Plank(new Vector3(inner + 0.05f, Wide, Over - Under - 0.02f), 0, 0.02f), tile.At.Move(0f, y, rise), stuff.Curb, 0);
                s.Add(TimberCasing.Plank(new Vector3(1.98f, Wide - 0.03f, 0.13f), 0, 0.02f), tile.At.Move(0f, y, -0.11f), stuff.Beam, 0);
            }
        }
    }
}
