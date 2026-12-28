using System.Collections.Generic;
using System.IO;
using System.Linq;
using BlueprintShelf;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship saved as a design, everything built aboard it with it: from the helm (<see cref="KwFitOutWindow"/>) or at
    /// the blueprint table for the ship lying nearest it (<see cref="Beside"/>). The design is the ship's own blueprint as it is
    /// now, its changes made at sea in it and its removed parts gone, never its damage; put back where a dock has it (its keel at
    /// <see cref="KeelHeight"/>, its stern a metre in), so it builds on the dry dock too; its name boards say the ship's name.
    /// The fit-out is every piece riding it with its place and looks (<see cref="KwFitOutKeys"/>), the hammocks last, whose
    /// hooks may be fixed into another piece. Reads only; the file is this player's own.
    /// </summary>
    public static class KwFitOutSave
    {
        private const float Near = 60f, KeelHeight = 0.9f, Stern = 1f;
        private const int NameLimit = 40;

        /// <summary>The launched ship the local player stands on, else the nearest one to him within reach; null when none.</summary>
        public static KwShipBody? Beside()
        {
            Player player = Player.m_localPlayer;
            KwShipBody? best = null;
            float nearest = Near * Near;
            if (player == null)
                return null;
            Ship on = player.GetStandingOnShip();
            foreach (KwShipRiders ship in KwShipRiders.Loaded)
            {
                KwShipBody? body = ship != null ? ship.GetComponent<KwShipBody>() : null;
                if (body == null || body.Blueprint == null)
                    continue;
                float away = on != null && on.gameObject == body.gameObject ? -1f : (body.transform.position - player.transform.position).sqrMagnitude;
                if (away < nearest)
                    (best, nearest) = (body, away);
            }
            return best;
        }

        /// <summary>Asks for a name in the game's text box and saves the ship under it, in this folder of the player's ships.</summary>
        public static void Ask(Player player, KwShipBody? ship, string folder)
        {
            if (ship == null || ship.Blueprint == null)
            {
                Say(player, $"No launched ship within {Near:0} m of you");
                return;
            }
            string name = ship.GetComponent<ZNetView>().GetZDO().GetString(KwShipKeys.NameHash, "ship");
            if (!ShelfPrompt.Ask("Save this ship and its fit-out as", KwBpLibrary.SafeName(name), NameLimit, typed => Guard.Run("Broadside launched ship save", () => Save(player, ship, folder, typed))))
                Say(player, "The game's text box is not ready");
        }

        private static void Save(Player player, KwShipBody ship, string folder, string typed)
        {
            if (ship == null || ship.Blueprint == null)
            {
                Say(player, "The ship is gone");
                return;
            }
            string name = ShelfPaths.Join(folder, KwBpLibrary.SafeName(typed));
            bool replaced = File.Exists(KwBpLibrary.PathOf(name));
            KwBlueprint design = Design(name, ship);
            string? error = KwBpLibrary.Save(design);
            if (error == null)
                KwBpShelf.Changed();
            string fitOut = design.FitOut.Count > 0 ? $" and its fit-out of {KwFitOutWords.Pieces(design.FitOut.Count)}" : ", nothing built aboard";
            Say(player, error != null ? $"{name} could not be saved: {error}"
                : $"Saved {name}{(replaced ? " (replaced)" : "")}: {design.Pieces.Count} parts{fitOut}, in the hammer to build");
        }

        /// <summary>The ship as a design (see the class).</summary>
        public static KwBlueprint Design(string name, KwShipBody ship)
        {
            List<KwBpPiece> parts = ship.Blueprint!.Pieces.FindAll(p => !KwSeaApply.IsGone(p));
            Vector3 dock = OnDock(parts);
            KwBlueprint design = new KwBlueprint(name);
            string board = ship.TryGetComponent(out KwShipName keeper) ? keeper.Name : "";
            foreach (KwBpPiece part in parts)
                design.Pieces.Add(new KwBpPiece(part.Prefab, part.Position + dock, part.Rotation, part.Prefab == KwNameBoard.Prefab ? Named(part.Data, board) : part.Data));
            design.Pieces.Sort((a, b) => a.Position.z.CompareTo(b.Position.z));
            if (ship.TryGetComponent(out KwShipRiders riders))
                design.FitOut.AddRange(KwFitOutStore.Moved(Aboard(riders), dock));
            return design;
        }

        // How far the ship's frame is moved to stand as a design saved on a dock stands: its lowest keel on the blocks, its stern a metre in.
        private static Vector3 OnDock(List<KwBpPiece> parts)
        {
            if (parts.Count == 0)
                return Vector3.zero;
            List<KwBpPiece> keels = parts.FindAll(p => p.Prefab == KwToolPieces.PartPrefix + "keel");
            float low = (keels.Count > 0 ? keels : parts).Min(p => p.Position.y);
            return new Vector3(0f, KeelHeight - low, Stern - parts.Min(p => p.Position.z));
        }

        // A name board's values with the name the ship has now.
        private static List<KwBpValue> Named(List<KwBpValue> data, string name)
        {
            List<KwBpValue> values = data.FindAll(v => v.Hash != KwNameBoard.Hash);
            if (name.Length > 0)
                values.Add(new KwBpValue(KwNameBoard.Hash, name));
            return values;
        }

        /// <summary>Every piece riding the ship on this peer, in the ship's frame, the hammocks last.</summary>
        private static List<KwBpPiece> Aboard(KwShipRiders ship)
        {
            List<KwBpPiece> pieces = new List<KwBpPiece>();
            foreach (KwShipRider rider in ship.Riders)
            {
                ZNetView? view = rider != null ? rider.GetComponent<ZNetView>() : null;
                if (view == null || !view.IsValid() || pieces.Count >= KwBpFile.MostFitOut)
                    continue;
                pieces.Add(new KwBpPiece(Utils.GetPrefabName(view.gameObject), rider!.Local, rider.Turn, KwFitOutKeys.Read(view.GetZDO())));
            }
            return pieces.OrderBy(p => p.Prefab == KwHammocks.Prefab ? 1 : 0).ThenBy(p => p.Position.y).ToList();
        }

        private static void Say(Player player, string text)
        {
            if (player != null)
                player.Message(MessageHud.MessageType.Center, text);
        }
    }
}
