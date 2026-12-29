using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// Where a flue section lets smoke go: the height the next section stands on (none on a cap) and the points a puff may
    /// leave from when nothing does. Plain data in the set's list; <see cref="Cut"/> puts it on the prefab as a <see cref="FlueSection"/>.
    /// </summary>
    public sealed class Vents
    {
        // A puff of the game's smoke is a ball of 0.42 m: it starts clear of the stone it leaves.
        private const float Puff = 0.42f;

        private readonly float top;
        private readonly Vector3[] points;

        private Vents(float top, Vector3[] points)
        {
            (this.top, this.points) = (top, points);
        }

        /// <summary>An open top at this height, another section fits on it.</summary>
        public static Vents Open(float top) => new Vents(top, new[] { new Vector3(0f, top + Puff, 0f) });

        /// <summary>Openings on the four sides under a lid of this half width; nothing stands on it.</summary>
        public static Vents Round(float lid, float height)
        {
            float away = lid + Puff - 0.05f;
            return new Vents(-1f, new[] { new Vector3(away, height, 0f), new Vector3(0f, height, away), new Vector3(-away, height, 0f), new Vector3(0f, height, -away) });
        }

        public void Cut(GameObject piece)
        {
            FlueSection section = piece.AddComponent<FlueSection>();
            (section.m_top, section.m_vents) = (top, points);
        }
    }
}