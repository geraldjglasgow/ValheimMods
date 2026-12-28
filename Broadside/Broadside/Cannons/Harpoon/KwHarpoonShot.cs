using MannedWeapons;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon in flight, on its projectile. On the game that flies it (the gunner's) what it strikes is handed to its
    /// mount's line (<see cref="KwHarpoonLine.Strike"/>, from the game's own hit callback, after its damage), and the
    /// mount's id is written to the projectile's ZDO as it leaves (<see cref="FromKey"/>), so every screen draws the line
    /// running out behind it from the bow.
    /// </summary>
    public sealed class KwHarpoonShot : MonoBehaviour
    {
        public const string FromKey = "bs_harpoon_from";
        private static readonly System.Collections.Generic.KeyValuePair<int, int> From = ZDO.GetHashZDOID(FromKey);

        private readonly Vector3[] points = new Vector3[KwTrawlLines.Points];
        private ZNetView? view;
        private KwArm? mount;
        private LineRenderer? line;
        private bool looked;

        /// <summary>The projectile prefab made a harpoon's: the game harpoon's own line and sticking taken off, this put on.</summary>
        public static void Fit(GameObject prefab)
        {
            foreach (LineConnect own in prefab.GetComponentsInChildren<LineConnect>(true))
                DestroyImmediate(own);
            foreach (LineRenderer rope in prefab.GetComponentsInChildren<LineRenderer>(true))
                DestroyImmediate(rope);
            Projectile shot = prefab.GetComponent<Projectile>();
            (shot.m_attachToClosestBone, shot.m_attachToRigidBody, shot.m_stayAfterHitDynamic) = (false, false, false);
            (shot.m_rotateVisual, shot.m_rotateVisualY, shot.m_rotateVisualZ) = (0f, 0f, 0f);
            prefab.AddComponent<KwHarpoonShot>();
        }

        // After its launch, so what it was fired from is on it: known there, and written for every other peer.
        private void Start()
        {
            view = GetComponent<ZNetView>();
            FiredFrom? fired = GetComponent<FiredFrom>();
            if (view == null || !view.IsValid() || fired == null || fired.Weapon == null)
                return;
            mount = fired.Weapon.GetComponent<KwArm>();
            if (mount == null || !view.IsOwner())
                return;
            view.GetZDO().Set(From, mount.Net.GetZDO().m_uid);
            GetComponent<Projectile>().m_onHit += Hit;
        }

        private void Hit(Collider collider, Vector3 at, bool water)
        {
            Character? struck = collider != null ? Projectile.FindHitObject(collider).GetComponent<Character>() : null;
            if (struck != null && mount != null)
                Guard.Run("Broadside harpoon strike", () => mount.GetComponent<KwHarpoonLine>()?.Strike(struck));
        }

        private void LateUpdate()
        {
            if (!KwShipBody.Drawn || view == null || !view.IsValid())
                return;
            if (mount == null && !looked)
                Look();
            if (mount == null)
                return;
            line ??= KwCargoModel.Line(transform, "bs_harpoon_line", ZNetScene.instance);
            if (line != null)
                KwTrawlLines.Sagged(line, points, mount.Muzzle.position, transform.position - transform.forward * (KwHarpoonShape.Tail + KwHarpoonShape.Point), 0.3f);
        }

        // On another peer: the mount its ZDO names, once that has come.
        private void Look()
        {
            ZDOID from = view!.GetZDO().GetZDOID(From);
            if (from.IsNone())
                return;
            looked = true;
            GameObject? found = ZNetScene.instance != null ? ZNetScene.instance.FindInstance(from) : null;
            mount = found != null ? found.GetComponent<KwArm>() : null;
        }
    }
}
