using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// What a round roof has of the game's roofs whatever it is made of: its colliders carry their tag, and rain does not
    /// wear it (a roof has none over itself). It is weighed just over the wall it lies on, so that a high tower still
    /// carries it.
    /// </summary>
    public static class RoofDress
    {
        private const string Roof = "roof";

        /// <summary>On the prefab, once, on every peer. Heavy snow breaks no shingle roof of the game's darkwood; the others keep their material's rule.</summary>
        public static void Fit(GameObject piece, bool shingled)
        {
            foreach (Collider collider in piece.GetComponentsInChildren<Collider>(true))
                collider.gameObject.tag = Roof;
            WearNTear wear = piece.GetComponent<WearNTear>();
            (wear.m_noRoofWear, wear.m_comOffset) = (false, new Vector3(0f, 0.15f, 0f));
            wear.m_snowDamageImmune |= shingled;
        }
    }
}