using System.Collections.Generic;
using BepInEx.Configuration;
using SyncedConfig;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A set of pieces with one switch in the .cfg, on by default (installing the mod is the choice), synced and locked.
    /// The switch only puts the pieces in the hammer or takes them out: the prefabs are always registered, so pieces
    /// already built load and stay.
    /// </summary>
    public sealed class PieceSet
    {
        private readonly string section, key, about;
        private ConfigEntry<bool> enabled;

        public PieceSet(string section, string key, string about, params PieceDef[] pieces)
        {
            (this.section, this.key, this.about, Pieces) = (section, key, about, pieces);
        }

        public IReadOnlyList<PieceDef> Pieces { get; }

        public bool On => enabled != null && enabled.Value;

        public void Bind(SyncedConfiguration synced)
        {
            enabled = synced.Bind(section, key, true, about + " Off: they leave the hammer, pieces already built stay.");
            enabled.SettingChanged += (_, _) => PieceHammer.Refresh();
        }
    }
}
