
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;


namespace StartingClassWeapons
{
    public class WoodenDagger : ModItem
    {
        public override void SetDefaults()
        {
            // Modders can use Item.DefaultToRangedWeapon to quickly set many common properties, such as: useTime, useAnimation, useStyle, autoReuse, DamageType, shoot, shootSpeed, useAmmo, and noMelee. These are all shown individually here for teaching purposes.
            if (ModContent.TryFind("CalamityMod","GildedDagger", out ModItem GildedDagger))
            {
                Item.CloneDefaults(GildedDagger.Type);
                Item.shoot = ModContent.ProjectileType<WoodenDaggerProj>();
                Item.damage = 7;
                Item.useTime = 30;
                Item.useAnimation = 30;
                Item.useStyle = 1;
                Item.shootSpeed = 15f;
                Item.value = 300;
                

            }
        }
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            // Here we add a tooltipline that will later be removed, showcasing how to remove tooltips from an item
            if (Item.type == ModContent.ItemType<WoodenDagger>())
            {
                var line = new TooltipLine(Mod, "Face", "The sharpest piece of wood you'll ever find")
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

            Recipe recipe = Recipe.Create(ModContent.ItemType<WoodenDagger>());
            // This adds a requirement of 1 stone block to the recipe.
            recipe.AddIngredient(ItemID.Wood, 10);
            // When you're done, call this to register the recipe.
            recipe.Register();

        }
    }
}
    
