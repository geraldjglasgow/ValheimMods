using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon mount's prefab finished on the bench (after <see cref="KwArmBuild"/>, in place of a cannon's
    /// <see cref="KwCannonBody"/>): its reel under the swivel, its boxes (the plate, the post and one round the swivel and
    /// stock, still while it turns, so hovering it mans it), the placing box and its line (<see cref="KwHarpoonLine"/>).
    /// </summary>
    public static class KwHarpoonBody
    {
        public const string ReelName = "harpoon_reel";

        public static void Fit(GameObject prefab, KwAboardTier tier)
        {
            Transform root = prefab.transform;
            Transform reel = KwCannonBody.Node(root.Find(KwArm.YawName), ReelName, KwHarpoonShape.Reel);
            KwArmMeshes.Child(reel, "flanges", KwHarpoonShape.Flanges, tier.Band);
            KwArmMeshes.Child(reel, "rope", KwHarpoonShape.Rope, KwLook.Linen);
            KwCannonBody.Box(root, new Vector3(0f, 0f, 0.04f), new Vector3(0.48f, 0.48f, 0.08f));
            KwCannonBody.Box(root, new Vector3(0f, 0f, 0.5f), new Vector3(0.2f, 0.2f, 0.9f));
            KwCannonBody.Box(root, new Vector3(0f, 0f, 1.2f), new Vector3(0.6f, 0.34f, 0.5f));
            KwPrefabs.Anchor(root.Find("model").gameObject);
            WearNTear? wear = prefab.GetComponent<WearNTear>();
            if (wear != null)
                (wear.m_supports, wear.m_staticPosition) = (false, false);
            // its plate may touch the railing it stands behind
            prefab.GetComponent<Piece>().m_noClipping = false;
            prefab.AddComponent<KwHarpoonLine>();
        }
    }
}
