using UnityEngine;

namespace EliteBuildingPieces.Sets.Furnishing
{
    /// <summary>What the furniture gets beyond the game pieces it copies, once on each prefab.</summary>
    public static class FurnishingDress
    {
        private const string NonSolid = "piece_nonsolid";

        /// <summary>The item stand's own holder goes, its place taken by the rack's six.</summary>
        public static void Rack(GameObject piece)
        {
            ItemStand stand = piece.GetComponent<ItemStand>();
            if (stand != null)
            {
                WeaponRack.Effects = stand.m_effects;
                Object.DestroyImmediate(stand);
            }
            Standing(piece);
            // Walked through, as the weapons on it are, but looked at and used.
            int layer = LayerMask.NameToLayer(NonSolid);
            for (int i = 0; i < WeaponRackShape.Slots; i++)
            {
                Transform slot = piece.transform.Find(WeaponRackShape.SlotName + i);
                foreach (Transform part in slot.GetComponentsInChildren<Transform>(true))
                    part.gameObject.layer = layer;
                slot.gameObject.AddComponent<RackSlot>();
            }
            piece.AddComponent<WeaponRack>();
        }

        // The item stand goes on any wall; furniture stands on a floor, as the armour stand does.
        private static void Standing(GameObject piece)
        {
            Piece own = piece.GetComponent<Piece>();
            (own.m_notOnTiltingSurface, own.m_noClipping, own.m_noInWater) = (true, true, true);
            piece.GetComponent<ZNetView>().m_type = ZDO.ObjectType.Solid;
        }

        public static void Pantry(GameObject piece)
        {
            Chest(piece, 6, 4);
            piece.AddComponent<PantryView>();
        }

        /// <summary>Three barrels hold what three of the game's do.</summary>
        public static void Barrels(GameObject piece) => Chest(piece, 6, 6);

        private static void Chest(GameObject piece, int width, int height)
        {
            Container container = piece.GetComponent<Container>();
            container.m_name = piece.GetComponent<Piece>().m_name;
            (container.m_width, container.m_height) = (width, height);
        }
    }
}
