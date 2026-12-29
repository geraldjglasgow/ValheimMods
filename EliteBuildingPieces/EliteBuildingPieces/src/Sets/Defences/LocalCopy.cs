using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// One of the game's effects on this machine only: every peer that sees a thing happen makes its own, so nothing is sent.
    /// The game's effects are networked objects; their network view is switched off as they wake, as the game does for its
    /// build ghosts.
    /// </summary>
    public static class LocalCopy
    {
        /// <summary>The game's prefab; null where nothing is seen or heard (a dedicated server), or when the game has it no more.</summary>
        public static GameObject Prefab(string name) =>
            ZNet.instance == null || ZNet.instance.IsDedicated() || ZNetScene.instance == null ? null : ZNetScene.instance.GetPrefab(name);

        /// <summary>A copy that goes by itself after so many seconds; null where there is no prefab.</summary>
        public static GameObject Make(string name, Vector3 at, float seconds)
        {
            GameObject source = Prefab(name);
            if (source == null)
                return null;
            bool was = ZNetView.m_forceDisableInit;
            ZNetView.m_forceDisableInit = true;
            try
            {
                GameObject copy = Object.Instantiate(source, at, Quaternion.identity);
                Object.Destroy(copy, seconds);
                return copy;
            }
            finally
            {
                ZNetView.m_forceDisableInit = was;
            }
        }
    }
}