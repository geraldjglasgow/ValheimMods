using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A dock's material (DOCKS.md): the item it costs (and what binds it, for the two whose biome has no wood of its own), how
    /// strong its piece is and the sizes it is made to. Wood: plain plank boards on square timbers and posts in the game's
    /// wood floor planks; core wood: wide split-pine boards on round-log joists, cap beams, pilings and curbs in the core wood
    /// log pieces' look, heavier and harder; fine wood: narrow, tight boards of planed fine wood on square timbers in the fine
    /// wood stack's look; the later biomes' each in a way of its own (<see cref="Style"/>). Plain data; sizes in metres, the
    /// dock's own frame (x across, y up from the deck's top, z along).
    /// </summary>
    public sealed class KwPierKind
    {
        public KwPierKind(string id, string label, string item, float health, bool round)
        {
            (Id, Label, Item, Health, Round) = (id, label, item, health, round);
            (Words, Wear) = (label.ToLowerInvariant(), round ? WearNTear.MaterialType.HardWood : WearNTear.MaterialType.Wood);
        }

        /// <summary>Its id, the end of its prefab's name and what saved texts name it by: <c>wood</c>, <c>corewood</c>, <c>finewood</c>, <c>elderbark</c>, ...</summary>
        public string Id { get; }

        /// <summary>What it is called before "dock": "Wood", "Ancient bark", "Tarred".</summary>
        public string Label { get; }

        /// <summary>What it is called on its own: "core wood", "tarred wood".</summary>
        public string Words { get; set; }

        /// <summary>The item it costs, by the game's prefab name.</summary>
        public string Item { get; }

        /// <summary>What binds it as well, and how many for each of its item (<see cref="KwPierCost"/>); none for most.</summary>
        public (string Item, float Share)[] Bound { get; set; } = new (string Item, float Share)[0];

        public float Health { get; }

        /// <summary>Round-log joists, cap beams, pilings and curbs (core wood); square timbers otherwise.</summary>
        public bool Round { get; }

        /// <summary>The game's support rules for it: core wood is hard wood, as the game's core wood pieces, and so are the later ones; timberwood its own.</summary>
        public WearNTear.MaterialType Wear { get; set; }

        /// <summary>What weather and fire do to it (<see cref="KwPierHardy"/>).</summary>
        public KwPierHardy Hardy { get; set; } = KwPierHardy.Plain;

        /// <summary>How a later material's docks, posts and ladders are built; null for the first three (<see cref="KwPierShape"/>, <see cref="KwPierRough"/>).</summary>
        public KwPierStyle? Style { get; set; }

        public string Prefab => KwPierPrefabs.Prefix + Id;

        /// <summary>Deck boards: width along the dock, the gap between two, thickness, and the longest length before a butt joint.</summary>
        public float Board { get; set; } = 0.25f;
        public float Gap { get; set; } = 0.012f;
        public float Thick { get; set; } = 0.06f;
        public float BoardRun { get; set; } = 3f;

        /// <summary>The joists along the dock under the boards and the cap beam across each pair of pilings (width, height; a log's diameter both).</summary>
        public Vector2 Joist { get; set; } = new Vector2(0.1f, 0.18f);
        public Vector2 Cap { get; set; } = new Vector2(0.16f, 0.18f);

        /// <summary>The low edge timber along each side, on the deck (width, height; a log's diameter both).</summary>
        public Vector2 Curb { get; set; } = new Vector2(0.12f, 0.1f);

        /// <summary>A piling's side, or a round piling's diameter.</summary>
        public float Post { get; set; } = 0.2f;

        /// <summary>The joists' underside (the cap beams' top), and the cap beams' underside, where the pilings start.</summary>
        public float JoistFoot => -Thick - Joist.y;
        public float CapFoot => JoistFoot - Cap.y;

        /// <summary>How far in from a deck edge a piling's centre stands (under the edge, inside the deck's width).</summary>
        public float PostIn => Post * 0.5f + 0.02f;

        /// <summary>Half a dock lantern's post (a pole's or log's radius): all fit the lantern head's 0.306 m cap.</summary>
        public float LanternHalf { get; set; } = 0.13f;
    }
}
