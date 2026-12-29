using UnityEngine;

namespace EliteBuildingPieces.Sets.Glazing.Greenhouse
{
    /// <summary>
    /// Marks the greenhouse's glass, so the crops below know it: light falls through all of it, and its roofs keep the
    /// climate. Loaded ones are counted, so a world without a greenhouse pays nothing for the question.
    /// </summary>
    public sealed class Glasshouse : MonoBehaviour
    {
        private const float High = 100f;
        private static readonly RaycastHit[] hits = new RaycastHit[32];
        private static int loaded, mask;

        /// <summary>A roof or a ridge; walls only let the light through. Set on the prefab, copied to every piece.</summary>
        public bool m_roof;

        private void OnEnable() => loaded++;

        private void OnDisable() => loaded--;

        /// <summary>
        /// Whether a place has a glass roof over it and nothing else above: asked by the ray, and of the things, by which the
        /// game finds a roof over a crop. The same on every peer that has the place loaded, a dedicated server too.
        /// </summary>
        public static bool Over(Vector3 place)
        {
            if (loaded <= 0)
                return false;
            if (mask == 0)
                mask = LayerMask.GetMask("Default", "static_solid", "piece");
            int count = Physics.RaycastNonAlloc(place, Vector3.up, hits, High, mask);
            bool roof = false;
            for (int i = 0; i < count; i++)
            {
                Glasshouse glass = hits[i].collider.GetComponentInParent<Glasshouse>();
                if (glass == null)
                    return false;
                roof |= glass.m_roof;
            }
            return roof && count < hits.Length;
        }
    }
}
