using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// A gable's straight board in stone: blocks end to end between its two cuts. Plain stone's are the game's own rough block,
    /// marble's and grausten's are sawn, with a groove at every joint.
    /// </summary>
    public sealed class VergeStones
    {
        private const float Sawn = 0.75f, Rough = 1.1f, Bevel = 0.022f;

        private readonly Shape shape;
        private readonly Mason mason;
        private readonly float middle;

        /// <summary>Their middle lies so far behind the piece's plane (z).</summary>
        public VergeStones(Shape shape, Mason mason, float middle)
        {
            (this.shape, this.mason, this.middle) = (shape, mason, middle);
        }

        public void Lay(PlankRib from, PlankRib to)
        {
            float whole = to.Along - from.Along, wide = (from.High - from.Low).magnitude;
            int count = Mathf.Max(1, Mathf.RoundToInt(whole / (mason.Sawn ? Sawn : Rough)));
            // Rough ends are uneven: they reach a little into each other.
            float each = whole / count, lap = mason.Sawn ? 0f : 0.012f;
            for (int i = 0; i < count; i++)
            {
                float centre = each * (i + 0.5f);
                mason.Sized(new Vector3(each + lap * 2f, wide, from.Half * 2f), Bevel)
                    .Map(v => Place(from, to, (v.x + centre) / whole, v.y / wide + 0.5f, v.z / from.Half)).Lay(shape);
            }
        }

        // At a share of the way along, from the lower to the upper edge, and of half the thickness behind the middle.
        private Vector3 Place(PlankRib a, PlankRib b, float along, float up, float through)
        {
            Vector2 low = Vector2.LerpUnclamped(a.Low, b.Low, along), at = low + (Vector2.LerpUnclamped(a.High, b.High, along) - low) * up;
            return new Vector3(at.x, at.y, middle + through * Mathf.LerpUnclamped(a.Half, b.Half, along));
        }
    }
}
