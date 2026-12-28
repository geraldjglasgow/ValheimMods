using System.Collections.Generic;
using System.Linq;
using EliteEquipment.Core;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// The recipes of the crossbows (one, with levels), the throwing knives (five) and the bolts (twenty), and a forge recipe for
    /// the game's own iron and black metal bolts, which are otherwise the black forge's (<see cref="BoltSets.Forged"/>). Each
    /// sits beside a same-tier game item (<see cref="RecipeBeside"/>), in every database the game builds or copies, enabled
    /// while the Weapons switch is on.
    /// </summary>
    public static class RangedRecipes
    {
        private static readonly Dictionary<string, Recipe> made = new Dictionary<string, Recipe>();

        public static void Install(ObjectDB db)
        {
            if (db == null)
                return;
            foreach (CrossbowSet set in CrossbowSets.All)
                Add(db, set.Prefab, set.Item, set.Beside, set.Cost);
            foreach (KnifeSet set in KnifeSets.All)
                Add(db, set.Prefab, set.Item, set.Beside, set.Cost, KnifeSet.Makes);
            foreach (BoltSet set in BoltSets.All)
                Add(db, set.Prefab, set.Item, set.Beside, set.Cost, BoltSet.Makes);
            foreach ((string bolt, string beside, RecipePart[] cost) in BoltSets.Forged)
                Add(db, "EE_" + bolt + "_forge", db.GetItemPrefab(bolt), beside, cost, BoltSet.Makes);
        }

        private static void Add(ObjectDB db, string name, GameObject item, string besideItem, RecipePart[] cost, int makes = 1)
        {
            Recipe beside = item != null ? RecipeBeside.Find(db, besideItem) : null;
            if (beside == null)
                return;
            if (!made.TryGetValue(name, out Recipe recipe))
            {
                made[name] = recipe = RecipeBeside.Create(item);
                recipe.name = "Recipe_" + name;
                recipe.m_amount = makes;
            }
            RecipeBeside.Install(db, recipe, beside, cost, WeaponsSettings.On);
            // What stacks has no levels: the sword's upgrade kit is nothing to it.
            if (makes > 1)
                recipe.m_resources = recipe.m_resources.Where(part => !part.m_upgraderResource).ToArray();
        }
    }
}
