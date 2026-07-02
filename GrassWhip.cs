
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace StartingClassWeapons
{
	public class GrassWhip : ModItem
	{
		

		public override void SetDefaults() {
			// This method quickly sets the whip's properties.
			// Mouse over to see its parameters.
			Item.DefaultToWhip(ModContent.ProjectileType<GrassWhipProjectile>(), 7, 2, 4);
			Item.rare = ItemRarityID.Green;
			Item.autoReuse = true;
            Item.value = 300;
            Item.UseSound = SoundID.Grass;
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // Here we add a tooltipline that will later be removed, showcasing how to remove tooltips from an item
            if (Item.type == ModContent.ItemType<GrassWhip>())
            {
                var line = new TooltipLine(Mod, "Face", "It seems to be two sticks roped together with grass ropes.")
                {
                };
                tooltips.Add(line);
            }
        }
        public override void AddRecipes()
        {
            ////////////////////////////////////////////////////////////////////////////////////
            // The following basic recipe makes 999 ExampleItems out of 1 stone block. //
            ////////////////////////////////////////////////////////////////////////////////////

            Recipe recipe = Recipe.Create(ModContent.ItemType<GrassWhip>());
            // This adds a requirement of 1 stone block to the recipe.
            recipe.AddIngredient(ItemID.Wood, 10);
            // When you're done, call this to register the recipe.
            recipe.Register();

        }

        // Makes the whip receive melee prefixes
        public override bool MeleePrefix() {
			return true;
		}
	}
}
