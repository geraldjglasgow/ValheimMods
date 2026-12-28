using System.Collections.Generic;

namespace Broadside
{
    /// <summary>The lights (plain data): lanterns hung from a ceiling, on a rail, on the stern and on a mast, and a table lamp, all lit from dusk to dawn (<see cref="KwDecoLamp"/>).</summary>
    public static class KwDecoLights
    {
        private const string Dusk = "Lit from dusk to dawn.";

        public static IEnumerable<KwDecoDef> Defs()
        {
            foreach ((string id, string name, KwDecoLook look, string item) in new[]
            {
                ("bronze", "bronze", KwDecoLook.Bronze, "Bronze"), ("iron", "iron", KwDecoLook.Iron, "Iron"), ("silver", "silver", KwDecoLook.Silver, "Silver"), ("gold", "bloodgold", KwDecoLook.Gold, "Gold"),
            })
            {
                yield return Light(new KwDecoDef("lantern_hang_" + id, $"Hanging lantern ({name})", $"A lantern on a chain that swings with the ship. {Dusk}",
                    KwDecoMount.Ceiling, d => KwDecoLampShapes.Hanging(d, look), (item, 2), ("Resin", 2)), 7f, 1.3f, 0.15f, true);
            }
            yield return Rail("bronze", "bronze", KwDecoLook.Bronze, "Bronze");
            yield return Rail("silver", "silver", KwDecoLook.Silver, "Silver");
            yield return Stern("bronze", "bronze", KwDecoLook.Bronze, "Bronze");
            yield return Stern("gold", "bloodgold", KwDecoLook.Gold, "Gold");
            yield return Light(new KwDecoDef("lantern_mast", "Mast lantern", $"An iron bracket strapped to the mast, a lantern swinging at its end. {Dusk}",
                KwDecoMount.Mast, d => KwDecoLampShapes.OnMast(d, KwDecoLook.Iron), ("Iron", 2), ("Resin", 2)), 8f, 1.3f, 0.15f, true);
            yield return Light(new KwDecoDef("lamp_table", "Candle lamp", $"A candle in a bronze dish under a tall glass, for a desk or a table. {Dusk}",
                KwDecoMount.Floor, d => KwDecoLampShapes.Table(d, KwDecoLook.Bronze), ("Bronze", 1), ("Resin", 2)), 5f, 1.1f, 0.1f, false);
        }

        private static KwDecoDef Rail(string id, string name, KwDecoLook look, string item) =>
            Light(new KwDecoDef("lantern_rail_" + id, $"Rail lantern ({name})", $"A lantern clamped to the rail. {Dusk}",
                KwDecoMount.Rail, d => KwDecoLampShapes.OnRail(d, look), (item, 2), ("Resin", 2)), 7f, 1.3f, 0.14f, false);

        private static KwDecoDef Stern(string id, string name, KwDecoLook look, string item) =>
            Light(new KwDecoDef("lantern_stern_" + id, $"Stern lantern ({name})", $"The great lantern of a ship's stern, over a metre high on its turned pillar. {Dusk}",
                KwDecoMount.Rail, d => KwDecoLampShapes.Stern(d, look), (item, 6), ("FineWood", 2), ("Resin", 4)), 11f, 1.7f, 0.28f, false);

        private static KwDecoDef Light(KwDecoDef def, float range, float brightness, float inside, bool swings)
        {
            def.Usage = Piece.UsageTagFlags.Lighting | Piece.UsageTagFlags.Decor;
            def.Fit = (piece, model) => KwDecoLamp.Fit(piece, range, brightness, inside, swings);
            return def;
        }
    }
}
