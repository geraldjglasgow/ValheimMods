using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>Stone: big rough slates with broken corners, on flagstones carried by stone ribs.</summary>
    public sealed class RoughSlates : Shingles
    {
        private static readonly Mason mason = Mason.Of(Tier.Stone);

        public override float Highest => Lift + 0.03f;
        protected override (int Low, int Mid, int Steep) Rows => (4, 4, 6);
        protected override float Wide => 0.5f;
        protected override float Thick => 0.09f;
        protected override float Uneven => 0.014f;
        protected override float Ragged => 0.05f;
        protected override float Shifted => 0.22f;
        protected override float Tilted => 0.05f;
        protected override Swatch Skin => mason.Face;
        protected override Swatch Cope => mason.Face;
        public override Mason Stone => mason;
        public override float Rafter => 0.22f;

        // One of the lower corners broken off.
        protected override Vector2[] Edge(RoofPlane p, RoofRow row, float left, float right, float longer, bool flatLeft, bool flatRight)
        {
            if (flatLeft && flatRight)
                return new[] { new Vector2(left, 0f), new Vector2(right, 0f) };
            float broken = p.Shape.Vary(0.05f, 0.12f) - longer, share = (right - left) * p.Shape.Vary(0.2f, 0.4f);
            return flatLeft || (!flatRight && p.Shape.Random.Next(2) == 0)
                ? new[] { new Vector2(left, flatLeft ? 0f : -longer), new Vector2(right - share, flatLeft ? -longer * 0.5f : -longer), new Vector2(right, broken) }
                : new[] { new Vector2(left, broken), new Vector2(left + share, flatRight ? -longer * 0.5f : -longer), new Vector2(right, flatRight ? 0f : -longer) };
        }

        protected override void Under(RoofPlane p) => StoneDeck.Rough(p, mason);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, mason.Face, 0.3f, 0.14f, StoneDeck.RoughEdge);

        public override void Cap(RoofSpine spine) => StoneDeck.Blocks(spine, mason.Face, Lift, Deep + 0.02f, 0.23f, 0.09f, 0.75f, 0.02f);

        public override void Valley(RoofSpine spine) => spine.Carry(mason.Face, spine.Trough(0.2f, Lift - 0.06f, 0.11f), 0f, spine.Length, 0.025f);
    }

    /// <summary>
    /// Black marble: a temple's roof of smooth broad pans, with a ridged cover tile over every joint. The joints run on
    /// from tile to tile; between two tiles the pans meet flush.
    /// </summary>
    public sealed class MarbleTiles : RoofCover
    {
        private const float Thick = 0.06f, Cover = 0.105f, Crown = 0.075f, Apart = 2f / 3f;
        private static readonly Mason mason = Mason.Of(Tier.Marble);
        private static readonly Vector3 up = new Vector3(0f, 1f, 0f), across = new Vector3(1f, 0f, 0f);

        public override float Highest => Lift - 0.02f + Crown;
        protected override (int Low, int Mid, int Steep) Rows => (4, 4, 6);
        protected override Swatch Skin => mason.Face;
        protected override Swatch Cope => mason.Face;
        public override Mason Stone => mason;
        public override float Rafter => 0.22f;

        protected override void Under(RoofPlane p) => StoneDeck.Smooth(p, mason.Face);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, mason.Face, 0.3f, 0.14f, StoneDeck.SmoothEdge);

        public override void Cap(RoofSpine spine) => StoneDeck.Blocks(spine, mason.Face, Lift, RoofSpine.Skirt, 0.2f, 0.1f, Apart, 0f);

        public override void Valley(RoofSpine spine) => spine.Carry(mason.Face, spine.Trough(0.17f, Lift - 0.05f, 0.1f, 0.02f), 0f, spine.Length, 0.025f);

        private float High(RoofRow row, float u) => Lift - 0.02f - Thick / row.Step * (u - row.Front);

        protected override void Row(RoofPlane p, RoofRow row)
        {
            Vector3 At(float x, float u, float more = 0f) => new Vector3(x, u, High(row, u) + more);
            Vector3 out_ = new Vector3(0f, Thick / row.Step, 1f);
            float right = p.Reach, left = -p.Back, apart = p.Even(Apart), first = p.First(apart);
            p.Face(Skin, out_, up, At(left, row.Front), At(right, row.Front), At(right, row.Top), At(left, row.Top));
            p.Face(Skin, up * -1f, across, At(left, row.Front), At(right, row.Front), At(right, row.Front, -Thick), At(left, row.Front, -Thick));
            if (row.Eave)
                p.Face(Skin, new Vector3(0f, -0.3f, -1f), up, At(left, row.Front, -Thick), At(right, row.Front, -Thick), new Vector3(right, p.Low, Bed), new Vector3(left, p.Low, Bed));
            while (first - apart > left)
                first -= apart;
            for (float x = first; x < right; x += apart)
                Joint(p, row, x);
            foreach (float way in new[] { -1f, 1f })
            {
                float x = p.Side(way);
                if (way < 0f ? p.LeftSide : p.RightSide)
                    p.Face(Skin, across * way, up, At(x, row.Front), At(x, row.Shown), new Vector3(x, row.Shown, Bed), new Vector3(x, row.Eave ? p.Low : row.Front, Bed), At(x, row.Front, -Thick));
            }
        }

        // A cover tile: two flanks and a flat crown, its foot over the head of the one below.
        private void Joint(RoofPlane p, RoofRow row, float x)
        {
            const float crown = Cover * 0.45f;
            float front = row.Front - 0.02f, lift = 0.02f;
            Vector3 At(float side, float u, float more) => new Vector3(x + side, u, High(row, u) + more + (u == front ? lift : 0f));
            foreach (float way in new[] { -1f, 1f })
                p.Face(Skin, new Vector3(way * Crown, 0f, Cover - crown), up, At(way * Cover, front, -0.03f), At(way * crown, front, Crown), At(way * crown, row.Top, Crown), At(way * Cover, row.Top, -0.03f));
            p.Face(Skin, new Vector3(0f, Thick / row.Step, 1f), up, At(-crown, front, Crown), At(crown, front, Crown), At(crown, row.Top, Crown), At(-crown, row.Top, Crown));
            p.Face(Skin, up * -1f, across, At(-Cover, front, -0.03f), At(-crown, front, Crown), At(crown, front, Crown), At(Cover, front, -0.03f));
            if (row.Eave)
                p.Face(Skin, new Vector3(0f, 0f, -1f), across, At(-Cover, front, -0.03f), At(Cover, front, -0.03f), At(Cover, row.Front, -0.03f), At(-Cover, row.Front, -0.03f));
        }
    }

    /// <summary>
    /// Grausten: slabs like those of the game's own grausten roof, in its roof slab stone, over the same stepped stone vault,
    /// so the 26 and 67 degree roofs and the ridge go with the game's 45 degree one.
    /// </summary>
    public sealed class GraustenSlabs : Shingles
    {
        private static readonly Mason mason = Mason.Of(Tier.Grausten);
        private static readonly Swatch slab = new Swatch(Look.Of("piece_grausten_roof_45", "Grausten_RoofSlab_mat"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 1.7f, 1.7f, true);

        // The heads of the game's grausten tiles stand higher than those of its other roofs.
        protected override float Lift => 0.29f;
        public override float Highest => Lift + 0.03f;
        protected override (int Low, int Mid, int Steep) Rows => (6, 8, 8);
        protected override float Wide => 0.4f;
        protected override float Uneven => 0.02f;
        protected override float Ragged => 0.06f;
        protected override float Shifted => 0.2f;
        protected override float Tilted => 0.11f;
        protected override Swatch Skin => slab;
        protected override Swatch Cope => slab;
        public override Mason Stone => mason;
        public override float Rafter => 0.22f;

        protected override void Under(RoofPlane p) => StoneDeck.Vault(p, mason.Face);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, mason.Face, 0.34f, spine.Valley ? 0.12f : 0.3f, StoneDeck.VaultEdge);

        public override void Cap(RoofSpine spine) => StoneDeck.Blocks(spine, slab, Lift, Deep + 0.02f, 0.24f, 0.075f, 0.6f, 0.02f);

        public override void Valley(RoofSpine spine) => spine.Carry(mason.Face, spine.Trough(0.2f, Lift - 0.05f, 0.11f), 0f, spine.Length, 0.025f);
    }
}