using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A sea chest that floats free of a wreck with everything in it, on every peer (added to the prefabs whose def
    /// <see cref="KwCrateDef.Floats"/>). As a launched ship is destroyed by damage or sinks, its owner finds each such chest a
    /// spot clear of the others (<see cref="KwChestSpread"/>) and asks the chest's owner (<see cref="FreeRpc"/>) to let it go
    /// there (<see cref="Loose"/>): its ship's record cleared and its place written, afloat as a crate the crane lowers onto
    /// water is, so every screen draws it coming up to the surface and riding the waves there (<see cref="KwCrateLook"/>), to be
    /// opened, lifted or removed. Over ground too shallow to float it, it settles down onto that. A call lost with its owner
    /// leaves the game's next owner an ordinary free crate, which settles or floats by itself (<see cref="KwCrate"/>). Nothing
    /// is taken out of it or put in.
    /// </summary>
    public sealed class KwChestAfloat : MonoBehaviour
    {
        /// <summary>RPC on the chest's view, to its owner: its ship is wrecked, float here (the spot, its height as it stood; its turn).</summary>
        public const string FreeRpc = "BS_Chest_Free";

        private const float Heard = 60f;
        private const string Words = "The sea chests float free of the wreck";
        private ZNetView? view;

        private void Start()
        {
            view = GetComponent<ZNetView>();
            if (view != null && view.GetZDO() != null)
                view.Register<Vector3, float>(FreeRpc, (sender, at, yaw) => Guard.Run("Broadside chest afloat", () => Freed(at, yaw)));
        }

        /// <summary>
        /// On a wrecked ship's owner: every rider of these that floats asked to float free, each at its own spot. Those that do
        /// not are left in the list for the caller.
        /// </summary>
        public static void Loose(List<KwShipRider> riders, Vector3 wreck)
        {
            List<KwChestAfloat> chests = new List<KwChestAfloat>();
            List<(Vector2, float)> stood = new List<(Vector2, float)>();
            for (int i = riders.Count - 1; i >= 0; i--)
            {
                if (riders[i] == null || !riders[i].TryGetComponent(out KwChestAfloat chest) || chest.view == null || !chest.view.IsValid())
                    continue;
                Vector3 at = chest.transform.position;
                Vector3 half = chest.TryGetComponent(out KwCrate crate) ? crate.Half : Vector3.one * 0.5f;
                chests.Add(chest);
                stood.Add((new Vector2(at.x, at.z), new Vector2(half.x, half.z).magnitude));
                riders.RemoveAt(i);
            }
            List<Vector2> spots = KwChestSpread.Of(stood);
            for (int i = 0; i < chests.Count; i++)
                chests[i].Ask(spots[i]);
            if (chests.Count > 0)
                Player.MessageAllInRange(wreck, Heard, MessageHud.MessageType.TopLeft, Words);
        }

        // One nobody owns (its owner just left) is this game's to let go.
        private void Ask(Vector2 spot)
        {
            if (!view!.HasOwner())
                view.ClaimOwnership();
            view.InvokeRPC(FreeRpc, new Vector3(spot.x, transform.position.y, spot.y), transform.eulerAngles.y);
        }

        // On the chest's owner: off its ship (when the ship's own end has not let it go already) and afloat at the spot, or
        // over the ground there; one a crane holds by now stays on its hook.
        private void Freed(Vector3 at, float yaw)
        {
            if (view == null || !view.IsValid() || !view.IsOwner() || !TryGetComponent(out KwCrate crate) || !crate.Crane.IsNone())
                return;
            if (TryGetComponent(out KwShipRider rider) && rider.Ship != 0L)
                rider.Release();
            ZDO zdo = view.GetZDO();
            float? water = KwCargoCast.Water(at, 0f);
            float ground = ZoneSystem.instance != null && ZoneSystem.instance.GetGroundHeight(at, out float height) ? height : float.MinValue;
            bool floats = water.HasValue && Floats(water.Value, ground);
            zdo.Set(KwCargo.AfloatKey, floats);
            zdo.SetPosition(floats ? new Vector3(at.x, water!.Value - KwCrateRest.Draft, at.z) : new Vector3(at.x, Mathf.Max(at.y, ground), at.z));
            zdo.SetRotation(Quaternion.Euler(0f, yaw, 0f));
            if (!floats)
                crate.SettleSoon();
        }

        /// <summary>Whether there is water enough over this ground to float a chest.</summary>
        public static bool Floats(float water, float ground) => water - KwCrateRest.Draft > ground;
    }
}
