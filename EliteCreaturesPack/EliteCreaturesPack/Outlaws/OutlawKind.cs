using System.Linq;

namespace EliteCreaturesPack.Outlaws
{
    /// <summary>
    /// The four outlaws in numbers: body, speeds, health and what each does in a fight. Set beside the game's own
    /// creatures: a step under the Black Forest a blow, no less warning than a Skeleton or a Greydwarf, the danger in
    /// their being four (features/outlaws.md).
    /// </summary>
    public sealed class OutlawKind
    {
        /// <summary>The file's name for him, and the prefab's.</summary>
        public string Who = "", Prefab = "";
        public float Health, Radius, Height, Walk, Run, Stagger = 0.4f;

        /// <summary>Metres he notices a player from, and the least seconds between the end of one attack and the next.</summary>
        public float Alert = 12f, Rest = 1.2f;
        public (string item, int least, int most, float chance)[] Drops = new (string, int, int, float)[0];
        public OutlawStrike[] Strikes = new OutlawStrike[0];

        public string Word => "enemy_ecp_outlaw_" + Who;
        public string Corpse => Prefab + "_ragdoll";
        public string Item(OutlawStrike strike) => Prefab + "_" + strike.Clip;

        public static OutlawKind Of(string who) => All.First(k => k.Who == who);

        public static readonly OutlawKind[] All = { Lookout(), Shieldman(), Archer(), Chief() };

        private static OutlawKind Lookout() => new OutlawKind
        {
            Who = "lookout", Prefab = "ECP_OutlawLookout", Health = 40f, Radius = 0.38f, Height = 1.8f, Walk = 1.1f, Run = 4.9f, Alert = 20f, Rest = 0.9f,
            Drops = new[] { ("Coins", 2, 6, 1f), ("LeatherScraps", 1, 2, 0.5f) },
            Strikes = new[]
            {
                new OutlawStrike { Clip = "stab", Donor = "Skeleton", DonorItem = "skeleton_sword", From = 0.47f, When = 0.57f, Warn = 0.85f, Range = 1.15f, Angle = 16f, Height = 1.2f, Ray = 0.25f, Stand = 0.92f, Every = 3f, Pierce = 12f, Force = 20f },
                new OutlawStrike { Clip = "slash", Donor = "Skeleton", DonorItem = "skeleton_sword", From = 0.30f, When = 0.42f, Warn = 0.75f, Range = 0.9f, Angle = 170f, Height = 1.3f, Ray = 0.25f, Stand = 0.75f, Every = 3f, Slash = 10f, Force = 20f },
                new OutlawStrike { Clip = "horn", Donor = "GoblinBrute", DonorItem = "GoblinBrute_Taunt", From = 1.1f, When = 1.1f, Warn = 1.1f, Stand = 30f, StandMin = 5f, Every = 90f, First = true, Calls = true, Sound = "sfx_lox_shout" },
            },
        };

        private static OutlawKind Shieldman() => new OutlawKind
        {
            Who = "shieldman", Prefab = "ECP_OutlawShieldman", Health = 70f, Radius = 0.45f, Height = 1.8f, Walk = 0.9f, Run = 4.1f, Stagger = 0.35f,
            Drops = new[] { ("Coins", 3, 8, 1f), ("LeatherScraps", 1, 3, 0.5f) },
            Strikes = new[]
            {
                new OutlawStrike { Clip = "club", Donor = "Goblin", DonorItem = "GoblinClub", From = 0.56f, When = 0.67f, Warn = 0.9f, Range = 1.35f, Angle = 24f, Height = 1.1f, Ray = 0.25f, Stand = 1.12f, Every = 3f, Blunt = 16f, Force = 40f },
                new OutlawStrike { Clip = "bash", Donor = "Goblin", DonorItem = "GoblinClub", From = 0.40f, When = 0.48f, Warn = 0.8f, Range = 1.1f, Angle = 32f, Height = 1.2f, Ray = 0.35f, Stand = 1f, Every = 8f, Blunt = 8f, Force = 90f },
            },
        };

        private static OutlawKind Archer() => new OutlawKind
        {
            Who = "archer", Prefab = "ECP_OutlawArcher", Health = 45f, Radius = 0.38f, Height = 1.9f, Walk = 1.1f, Run = 4.9f, Rest = 1.5f,
            Drops = new[] { ("Coins", 2, 6, 1f), ("ArrowFlint", 3, 8, 0.5f) },
            Strikes = new[]
            {
                new OutlawStrike { Clip = "shoot", Donor = "Skeleton", DonorItem = "skeleton_bow", From = 1.2f, When = 1.2f, Warn = 1.2f, Stand = 16f, Every = 4.5f, Pierce = 14f, Force = 15f },
                new OutlawStrike { Clip = "kick", Donor = "Goblin", DonorItem = "GoblinClub", From = 0.36f, When = 0.45f, Warn = 0.7f, Range = 0.75f, Angle = 12f, Height = 0.8f, Ray = 0.2f, Stand = 0.6f, Every = 5f, First = true, Blunt = 5f, Force = 70f },
                new OutlawStrike { Clip = "hopback", Donor = "GoblinBrute", DonorItem = "GoblinBrute_Taunt", From = 0.35f, When = 0.35f, Warn = 0.35f, Stand = 4f, StandMin = 0.6f, Every = 7f, First = true, Hop = 2.5f },
            },
        };

        private static OutlawKind Chief() => new OutlawKind
        {
            Who = "chief", Prefab = "ECP_OutlawChief", Health = 200f, Radius = 0.6f, Height = 2.15f, Walk = 1.1f, Run = 4.4f, Stagger = 0.3f, Rest = 0.7f,
            Drops = new[] { ("Coins", 15, 30, 1f), ("LeatherScraps", 2, 5, 1f) },
            Strikes = new[]
            {
                new OutlawStrike { Clip = "cleave", Donor = "Draugr", DonorItem = "draugr_axe", From = 0.74f, When = 0.87f, Warn = 1.15f, Range = 2f, Angle = 200f, Height = 1.2f, Ray = 0.2f, Stand = 1.7f, Every = 5f, Slash = 22f, Force = 60f },
                new OutlawStrike { Clip = "chop", Donor = "Draugr", DonorItem = "draugr_axe", From = 0.94f, When = 1.02f, Warn = 1.4f, Range = 2.2f, Angle = 80f, Height = 1.2f, Ray = 0.2f, Stand = 1.75f, Every = 6f, Slash = 30f, Force = 80f, Upright = true },
                new OutlawStrike { Clip = "rally", Donor = "GoblinBrute", DonorItem = "GoblinBrute_Taunt", From = 1f, When = 1f, Warn = 1f, Stand = 14f, StandMin = 3f, Every = 60f, First = true, Calls = true, Sound = "sfx_goblinking_taunt" },
            },
        };
    }
}
