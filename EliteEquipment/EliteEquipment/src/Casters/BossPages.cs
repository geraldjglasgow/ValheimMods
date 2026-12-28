using System.Collections.Generic;
using UnityEngine;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// Each boss drops its own spell's page (<see cref="Spell.Boss"/>; Eikthyr: Stag's Swiftness, the Elder: Elder's
    /// Volley), one for each player within <see cref="Range"/> of it as it falls, at least one, while the switch is on. Put
    /// in the boss's drop list as it dies (<see cref="CreaturePages"/>, on the boss's owner), not in the boss's own drop
    /// table: the game's one-per-player rows count everybody online wherever they are, and Elite Creatures Reborn multiplies
    /// a boss's own rows by its aspects and loot settings but leaves what another mod put in the list alone. The players are
    /// the server's list and their character ZDOs' positions, which the owner has for everybody near, a dedicated server
    /// included.
    /// </summary>
    public static class BossPages
    {
        public const float Range = 100f;

        public static void Add(Character boss, List<KeyValuePair<GameObject, int>> drops)
        {
            string prefab = Utils.GetPrefabName(boss.gameObject);
            foreach (Spell spell in Spells.All)
            {
                if (spell.Boss != prefab)
                    continue;
                GameObject page = PageDrops.Page(spell);
                if (page != null)
                    drops.Add(new KeyValuePair<GameObject, int>(page, Mathf.Max(1, PlayersNear(boss.transform.position))));
            }
        }

        private static int PlayersNear(Vector3 at)
        {
            if (ZNet.instance == null || ZDOMan.instance == null)
                return 1;
            int count = 0;
            foreach (ZNet.PlayerInfo info in ZNet.instance.GetPlayerList())
            {
                ZDO zdo = info.m_characterID.IsNone() ? null : ZDOMan.instance.GetZDO(info.m_characterID);
                if (zdo != null && (zdo.GetPosition() - at).sqrMagnitude <= Range * Range)
                    count++;
            }
            return count;
        }
    }
}
