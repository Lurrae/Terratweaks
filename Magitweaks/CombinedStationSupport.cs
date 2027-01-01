using CalamityMod.Items.Placeables.Furniture.CraftingStations;
using CatalystMod.Items.Placeable.Furniture.CraftingStations;
using MagicStorage.Stations;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.Thorium;

namespace Terratweaks.Magitweaks
{
	[JITWhenModsEnabled("CalamityMod", "MagicStorage")]
	public class CombinedStationSupport_Calamity : ModSystem
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CalamityMod") && ModLoader.HasMod("MagicStorage");

		public override void PostAddRecipes()
		{
			// Do nothing if Calamity support isn't enabled ofc
			if (!Terratweaks.Magitweaks.CalamityCSS)
				return;

			// Combined Furniture Stations Tier 2 - Now requires Ashen Altar, Plague Infuser, and Void Condenser
			Recipe comboFurniture2 = Main.recipe.First(r => r.HasResult(ModContent.ItemType<CombinedFurnitureStations2Item>()));
			comboFurniture2
				.AddIngredient(ModContent.ItemType<AshenAltar>())
				.AddIngredient(ModContent.ItemType<PlagueInfuser>())
				.AddIngredient(ModContent.ItemType<VoidCondenser>());

			// Combined Stations Final Tier - Now requires Profaned Crucible and Altar of the Accursed
			// Also requires Draedon's Forge in place of the Ancient Manipulator
			Recipe final = Main.recipe.First(r => r.HasResult(ModContent.ItemType<CombinedStations4Item>()));

			// Remove Ancient Manipulator since it's no longer needed, and remove lava and honey buckets so they appear after the other crafting stations
			final.RemoveIngredient(ItemID.LunarCraftingStation);
			final.RemoveIngredient(ItemID.LavaBucket);
			final.RemoveIngredient(ItemID.HoneyBucket);

			// Now we can actually add stuff!
			final
				.AddIngredient(ModContent.ItemType<DraedonsForge>())
				.AddIngredient(ModContent.ItemType<ProfanedCrucible>())
				.AddIngredient(ModContent.ItemType<AltarOfTheAccursedItem>())
				.AddIngredient(ItemID.LavaBucket, 10)
				.AddIngredient(ItemID.HoneyBucket, 10);
		}
	}

	[JITWhenModsEnabled("CatalystMod", "MagicStorage")]
	public class CombinedStationSupport_Catalyst : ModSystem
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CatalystMod") && ModLoader.HasMod("MagicStorage");

		public override void PostAddRecipes()
		{
			// Do nothing if Catalyst support isn't enabled ofc
			if (!Terratweaks.Magitweaks.CatalystCSS)
				return;

			// Combined Stations Final Tier - Now requires Astral Transmogrifier
			Recipe final = Main.recipe.First(r => r.HasResult(ModContent.ItemType<CombinedStations4Item>()));

			// Remove lava and honey so we can shift them to be placed after the transmogrifier
			final.RemoveIngredient(ItemID.LavaBucket);
			final.RemoveIngredient(ItemID.HoneyBucket);

			// Add the actual items!
			final
				.AddIngredient(ModContent.ItemType<AstralTransmogrifier>())
				.AddIngredient(ItemID.LavaBucket, 10)
				.AddIngredient(ItemID.HoneyBucket, 10);
		}
	}

	[JITWhenModsEnabled("ThoriumMod", "MagicStorage")]
	public class CombinedStationSupport_Thorium : ModSystem
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod") && ModLoader.HasMod("MagicStorage");

		public override void PostAddRecipes()
		{
			// Do nothing if Thorium support isn't enabled ofc
			if (!Terratweaks.Magitweaks.ThoriumCSS)
				return;

			// Combined Stations Tier 1 - Now requires Arcane Armor Fabricator, and Thorium Anvil in place of the Iron/Lead Anvil
			Recipe comboStations1 = Main.recipe.First(r => r.HasResult(ModContent.ItemType<CombinedStations1Item>()));

			// Remove Iron/Lead Anvil since it's no longer needed
			comboStations1.RemoveRecipeGroup(RecipeGroup.recipeGroupIDs["MagicStorage:AnyPreHmAnvil"]);
			comboStations1.RemoveIngredient(ItemID.IronAnvil);
			comboStations1.RemoveIngredient(ItemID.LeadAnvil);

			// Add the new stations
			// The Thorium Anvil won't be placed where the regular anvils are in the recipe, but that's fine
			comboStations1
				.AddIngredient(ModContent.ItemType<ThoriumAnvil>())
				.AddIngredient(ModContent.ItemType<ArcaneArmorFabricator>());

			// Combined Stations Tier 3 - Now requires Soul Forge in place of the Adamantite/Titanium Forge
			Recipe comboStations3 = Main.recipe.First(r => r.HasResult(ModContent.ItemType<CombinedStations3Item>()));

			// Remove Adamantite/Titanium Forge
			comboStations3.RemoveRecipeGroup(RecipeGroup.recipeGroupIDs["MagicStorage:AnyHmFurnace"]);
			comboStations3.RemoveIngredient(ItemID.AdamantiteForge);
			comboStations3.RemoveIngredient(ItemID.TitaniumForge);

			// Add the Soul Forge
			// Like the Thorium Anvil, it'll be in a different spot in the recipe, but that's ok
			comboStations3
				.AddIngredient(ModContent.ItemType<SoulForge>());
		}
	}
}