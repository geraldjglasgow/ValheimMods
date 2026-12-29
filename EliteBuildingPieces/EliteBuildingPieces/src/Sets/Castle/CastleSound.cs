using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// The game's own sounds for the castle's machinery, played on this machine only: every peer that sees the grate move
    /// plays its own, so nothing is sent. The game's gate sounds are networked objects; here their network view is switched
    /// off as they wake, the way the game makes its build ghosts.
    /// </summary>
    public static class CastleSound
    {
        private const float Longest = 10f;

        public static void Play(string prefab, Vector3 at)
        {
            if (ZNet.instance == null || ZNet.instance.IsDedicated() || ZNetScene.instance == null)
                return;
            GameObject sound = ZNetScene.instance.GetPrefab(prefab);
            if (sound == null)
                return;
            bool was = ZNetView.m_forceDisableInit;
            ZNetView.m_forceDisableInit = true;
            try
            {
                Object.Destroy(Object.Instantiate(sound, at, Quaternion.identity), Longest);
            }
            finally
            {
                ZNetView.m_forceDisableInit = was;
            }
        }
    }
}
