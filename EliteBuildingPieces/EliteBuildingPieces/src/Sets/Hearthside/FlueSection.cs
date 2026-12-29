using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// A placed piece smoke can pass through: its foot is the piece's origin, its top and vents come from
    /// <see cref="Vents"/>. All placed ones are listed, so a fireplace finds what stands on it without searching the
    /// scene. The placement ghost has no networked view and is never listed.
    /// </summary>
    public sealed class FlueSection : MonoBehaviour
    {
        private const float Reach = 0.2f;
        private static readonly List<FlueSection> placed = new List<FlueSection>();

        /// <summary>The height another section stands on; negative on a cap.</summary>
        public float m_top;

        /// <summary>Where smoke leaves when this is the last section, in the piece's own frame.</summary>
        public Vector3[] m_vents;

        private void Awake()
        {
            ZNetView view = GetComponent<ZNetView>();
            if (view != null && view.IsValid())
                placed.Add(this);
        }

        private void OnDestroy() => placed.Remove(this);

        /// <summary>The section that stands on this one, or null.</summary>
        public FlueSection Above()
        {
            if (m_top < 0f)
                return null;
            Vector3 top = transform.TransformPoint(0f, m_top, 0f);
            foreach (FlueSection section in placed)
            {
                if (section != this && (section.transform.position - top).sqrMagnitude < Reach * Reach)
                    return section;
            }
            return null;
        }
    }
}