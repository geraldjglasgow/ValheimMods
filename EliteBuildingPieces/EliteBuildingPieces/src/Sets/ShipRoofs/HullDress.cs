using System;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// What the ship pieces get besides their shape: the hull pieces are tagged as roofs, so the game knows they carry
    /// a roof and rain does not wear them, and every piece is weighed where its weight lies, not at its pivot. This
    /// runs in the game only, on the prefab.
    /// </summary>
    public static class HullDress
    {
        private const string RoofTag = "roof", LeakyTag = "leaky";

        /// <summary>A piece that is a roof: every collider whose game object is not tagged leaky is tagged roof, rain
        /// does not wear it, and it is weighed at weight.</summary>
        public static Action<GameObject> Roof(Vector3 weight) => piece =>
        {
            foreach (Collider collider in piece.GetComponentsInChildren<Collider>(true))
                if (!collider.gameObject.CompareTag(LeakyTag))
                    collider.gameObject.tag = RoofTag;
            if (piece.TryGetComponent(out WearNTear wear))
            {
                wear.m_noRoofWear = false;
                wear.m_comOffset = weight;
            }
        };

        /// <summary>A piece that is no roof, only weighed: the stem curl, which stands on a stem or a post.</summary>
        public static Action<GameObject> Weighed(Vector3 weight) => piece =>
        {
            if (piece.TryGetComponent(out WearNTear wear))
                wear.m_comOffset = weight;
        };
    }
}