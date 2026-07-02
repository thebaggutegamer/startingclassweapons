using System.Collections.Generic;
using Terraria;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace StartingClassWeapons
{
	public class WandOfPlanting : ModItem
	{
		public override void SetDefaults() {
			// DefaultToStaff handles setting various Item values that magic staff weapons use.
			// Hover over DefaultToStaff in Visual Studio to read the documentation!
			// Shoot a black bolt, also known as the projectile shot from the onyx blaster.
			
			Item.width = 30;
			Item.height = 32;
			Item.UseSound = SoundID.Grass;
			Item.shootSpeed = 5f;
			Item.useTime = 24;
			Item.autoReuse = true;
			Item.useAnimation = 24;
			Item.useStyle = 1;
			Item.shoot = ProjectileID.BladeOfGrass;
			Item.noMelee = true;
			Item.mana = 3;
			Item.DamageType = DamageClass.Magic;
            Item.value = 300;
            Item.rare = ItemRarityID.Green;

            // A special method that sets the damage, knockback, and bonus critical strike chance.
            // This weapon has a crit of 32% which is added to the players default crit chance of 4%
            Item.SetWeaponValues(6, 2, 7);

			
		}
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // Here we add a tooltipline that will later be removed, showcasing how to remove tooltips from an item
            if (Item.type == ModContent.ItemType<WandOfPlanting>())
            {
                var line = new TooltipLine(Mod, "Face", "There's a piece of poison ivy infused in the tip.")
                {
                };
                tooltips.Add(line);
            }
        }
        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            ////////////////////////////////////////////////////////////////////////////////////
            // The following basic recipe makes 999 ExampleItems out of 1 stone block. //
            ////////////////////////////////////////////////////////////////////////////////////

            Recipe recipe = Recipe.Create(ModContent.ItemType<WandOfPlanting>());
            // This adds a requirement of 1 stone block to the recipe.
            recipe.AddIngredient(ItemID.Wood, 10);
            // When you're done, call this to register the recipe.
            recipe.Register();

        }


    }
}
