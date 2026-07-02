using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace StartingClassWeapons
{
    internal class FinchAndSpawnChanges: ModSystem
    {
        public override void AddRecipes()
        {
            ////////////////////////////////////////////////////////////////////////////////////
            // The following basic recipe makes 999 ExampleItems out of 1 stone block. //
            ////////////////////////////////////////////////////////////////////////////////////

            Recipe recipe = Recipe.Create(ItemID.BabyBirdStaff);
            // This adds a requirement of 1 stone block to the recipe.
            recipe.AddIngredient(ItemID.Wood, 10);
            recipe.AddIngredient(ItemID.Bird);
            recipe.AddTile(TileID.LivingLoom);
            // When you're done, call this to register the recipe.
            recipe.Register();

        }
    }
}
