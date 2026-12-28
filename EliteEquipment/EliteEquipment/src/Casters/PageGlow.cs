using System;
using LocalEffects;
using UnityEngine;
using UnityEngine.Rendering;

using Object = UnityEngine.Object;

namespace EliteEquipment.Casters
{
    /// <summary>
    /// A spell page lying in the world shines, so nobody walks past one: a thin shaft of light over a turning ring of runes
    /// (<see cref="StageFx.Page"/>), upright however the page fell, and the game's loot chime as it lands. On the page's
    /// prefab (<see cref="SpellItems"/>); drawn by each machine for itself, nothing sent, none on a dedicated server or
    /// while the switch is off.
    /// </summary>
    public sealed class PageGlow : MonoBehaviour
    {
        private const string Chime = "sfx_lootspawn";
        private const double Fresh = 3.0;

        private GameObject glow;

        private void Start()
        {
            if (CastersSettings.On && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null)
                CasterSafe.Run("page glow", Shine);
        }

        private void Shine()
        {
            ZNetView view = GetComponent<ZNetView>();
            if (view == null || !view.IsValid())
                return;
            glow = LocalEffect.Attach(CasterFx.Prepared(StageFx.Page), null, transform.position, endless: true);
            long landed = view.GetZDO().GetLong(ZDOVars.s_spawnTime, 0L);
            if (landed > 0L && (ZNet.instance.GetTime() - new DateTime(landed)).TotalSeconds < Fresh)
                LocalEffect.Sound(ZNetScene.instance?.GetPrefab(Chime), transform.position);
        }

        private void LateUpdate()
        {
            if (glow != null)
                glow.transform.position = transform.position;
        }

        private void OnDestroy()
        {
            if (glow != null)
                Object.Destroy(glow);
        }
    }
}
