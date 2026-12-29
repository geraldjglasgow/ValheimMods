using System;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Hearthside
{
    /// <summary>
    /// Lays the game's hearth fire in the firebox: its flames, embers, light, warmth and sound are the hearth's own children,
    /// made smaller and moved in. The hearth's Fireplace goes on doing the work (fuel, state in the ZDO, comfort while it
    /// burns); only what it measures from the hearth's shape is set to the firebox. Once, on the prefab, on every peer.
    /// </summary>
    public static class FireplaceFire
    {
        private const string Low = "_enabled_low", High = "_enabled_high", Always = "_enabled";
        private const float Warmth = 10f;

        public static readonly string[] Kept = { "PlayerBase", Always, Low, High };

        // The hearth's fire is 2.9 m by 1.4 m; the firebox takes a third of that across and rather less height.
        private static readonly Vector3 size = new Vector3(0.36f, 0.55f, 0.36f);

        public static void Lay(GameObject piece)
        {
            foreach (string name in new[] { Always, Low, High })
                MoveIn(piece.transform.Find(name));
            Transform high = piece.transform.Find(High);
            Place(high, "FireBurn", new Vector3(0f, 0.45f, 0f));
            Place(high, "Point light", new Vector3(0f, 0.62f, -0.4f));
            Place(piece.transform.Find(Low), "Point light", new Vector3(0f, 0.5f, -0.35f));
            Warm(high);
            Measure(piece.GetComponent<Fireplace>(), piece.GetComponent<Piece>());
            Vents.Open(FireplaceShape.Height).Cut(piece);
            piece.AddComponent<Draught>().m_room = new Vector3(0f, 0.9f, -1.1f);
        }

        private static void MoveIn(Transform part)
        {
            if (part == null)
                return;
            part.localScale = size;
            part.localPosition = new Vector3(0f, FireplaceShape.Floor - 0.1f, -0.03f);
            foreach (ParticleSystem particles in part.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule main = particles.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                // The hearth's haze would show through the hood; this smoke goes up the flue.
                if (particles.name.StartsWith("smok", StringComparison.OrdinalIgnoreCase))
                    particles.gameObject.SetActive(false);
            }
        }

        // A child's place in the piece's frame, whatever its parent was scaled to.
        private static void Place(Transform parent, string name, Vector3 at)
        {
            Transform child = parent != null ? parent.Find(name) : null;
            if (child == null)
                return;
            Vector3 local = at - parent.localPosition;
            child.localPosition = new Vector3(local.x / size.x, local.y / size.y, local.z / size.z);
        }

        // Out of its parent's scale: the game takes the radius as metres, for the warmth and for creatures that fear fire.
        private static void Warm(Transform high)
        {
            Transform warmth = high != null ? high.Find("FireWarmth") : null;
            if (warmth != null && warmth.TryGetComponent(out SphereCollider sphere))
            {
                warmth.localScale = new Vector3(1f / size.x, 1f / size.y, 1f / size.z);
                sphere.radius = Warmth;
            }
        }

        private static void Measure(Fireplace fire, Piece piece)
        {
            fire.m_name = piece.m_name;
            fire.m_coverCheckOffset = 0.4f;
            fire.m_igniteCapsuleRadius = 0.25f;
            // Upright: the game lays it along the world's axes, not the piece's, and a flat one would reach the wall behind.
            fire.m_igniteCapsuleStart = new Vector3(0f, 0.45f, 0f);
            fire.m_igniteCapsuleEnd = new Vector3(0f, 0.65f, 0f);
        }
    }
}