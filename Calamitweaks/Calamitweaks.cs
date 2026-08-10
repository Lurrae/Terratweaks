using CalamityMod.Items.Accessories;
using CalamityMod.Items.Materials;
using CalamityMod.Items.Weapons.Melee;
using CalamityMod.NPCs;
using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.ModLoader;

namespace Terratweaks.Calamitweaks
{
	[JITWhenModsEnabled("CalamityMod")]
	public class Calamitweaks : ModSystem
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CalamityMod");

		private static readonly MethodInfo _setPatreonTownNpcName = typeof(CalamityGlobalTownNPC).GetMethod("SetPatreonTownNPCName", BindingFlags.Instance | BindingFlags.Public);
		private static readonly MethodInfo _calGlobalNpcPostAi = typeof(CalamityGlobalNPC).GetMethod("PostAI", BindingFlags.Instance | BindingFlags.Public);
		private static readonly MethodInfo _calGlobalNpcApplyDr = typeof(CalamityGlobalNPC).GetMethod("ApplyDR", BindingFlags.Instance | BindingFlags.NonPublic);
		
		public override void Load()
		{
			MonoModHooks.Add(_setPatreonTownNpcName, DisablePatreonNames);
			
			MonoModHooks.Modify(_calGlobalNpcPostAi, DisableEnemyParticles);
			MonoModHooks.Modify(_calGlobalNpcApplyDr, DisableTimedDR);

			// Add more swords to Zenith profiles
			if (Terratweaks.Calamitweaks.ZenithRecipeOverhaul)
			{
				FieldInfo _zenithProfiles = typeof(FinalFractalHelper).GetField("_fractalProfiles", BindingFlags.Static | BindingFlags.NonPublic);
				Dictionary<int, FinalFractalHelper.FinalFractalProfile> profiles = (Dictionary<int, FinalFractalHelper.FinalFractalProfile>)_zenithProfiles.GetValue(null);
				AddCalamityZenithProfiles(profiles);
			}
		}

		public override void PostSetupContent()
		{
			// Any Calamity summons that have been made consumable need to be updated here
			// We can't do this at the same time we handle vanilla and all other mods because we need to check data only accessible to Calamitweaks
			if (Terratweaks.Calamitweaks.ConsumableCalBossSummons)
			{
				foreach (Item item in ContentSamples.ItemsByType.Values)
				{
					// This method checks the blacklist already, so we just need to filter out vanilla items
					// The method also filters out all modded non-Calamity items, so we don't need to check that here
					if (CalamitweaksItems.IsVanillaOrCalBossSummon(item) && item.ModItem != null)
					{
						item.ResearchUnlockCount = 3;
					}
				}
			}
		}

		public static void AddCalamityZenithProfiles(Dictionary<int, FinalFractalHelper.FinalFractalProfile> profiles)
		{
			#region Terratomere crafting tree
			profiles.Add(ModContent.ItemType<Terratomere>(), new FinalFractalHelper.FinalFractalProfile(66f, new Color(80, 222, 122)));
			profiles.Add(ModContent.ItemType<Hellkite>(), new FinalFractalHelper.FinalFractalProfile(84f, new Color(254, 158, 35)));
			profiles.Add(ModContent.ItemType<Floodtide>(), new FinalFractalHelper.FinalFractalProfile(80f, new Color(91, 158, 232)));
			#endregion

			#region Ark of the Cosmos crafting tree
			profiles.Add(ModContent.ItemType<ArkoftheCosmos>(), new FinalFractalHelper.FinalFractalProfile(132f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<ArkoftheElements>(), new FinalFractalHelper.FinalFractalProfile(112f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<TrueArkoftheAncients>(), new FinalFractalHelper.FinalFractalProfile(72f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<FracturedArk>(), new FinalFractalHelper.FinalFractalProfile(60f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<FourSeasonsGalaxia>(), new FinalFractalHelper.FinalFractalProfile(126f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<TrueBiomeBlade>(), new FinalFractalHelper.FinalFractalProfile(68f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<OmegaBiomeBlade>(), new FinalFractalHelper.FinalFractalProfile(86f, new Color(255, 255, 255)));
			profiles.Add(ModContent.ItemType<BrokenBiomeBlade>(), new FinalFractalHelper.FinalFractalProfile(36f, new Color(255, 255, 255)));
			profiles.Add(ItemID.WoodenSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.BorealWoodSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.RichMahoganySword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.PalmWoodSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.EbonwoodSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.ShadewoodSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.PearlwoodSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			profiles.Add(ItemID.AshWoodSword, new FinalFractalHelper.FinalFractalProfile(32f, new Color(255, 255, 255)));
			#endregion

			#region Plague Keeper crafting tree
			profiles.Add(ModContent.ItemType<Virulence>(), new FinalFractalHelper.FinalFractalProfile(62f, new Color(80, 222, 122)));
			#endregion

			#region Swords that are not part of any grand crafting tree
			profiles.Add(ModContent.ItemType<MawOfInfinity>(), new FinalFractalHelper.FinalFractalProfile(78f, new Color(255, 231, 255)));
			profiles.Add(ModContent.ItemType<GalactusBlade>(), new FinalFractalHelper.FinalFractalProfile(60f, new Color(236, 62, 152)));
			profiles.Add(ModContent.ItemType<VoidEdge>(), new FinalFractalHelper.FinalFractalProfile(122f, new Color(62, 0, 66)));
			profiles.Add(ModContent.ItemType<HolyCollider>(), new FinalFractalHelper.FinalFractalProfile(140f, new Color(255, 231, 69)));
			profiles.Add(ModContent.ItemType<Greentide>(), new FinalFractalHelper.FinalFractalProfile(62f, new Color(80, 222, 122)));
			profiles.Add(ModContent.ItemType<BrimstoneSword>(), new FinalFractalHelper.FinalFractalProfile(52f, new Color(237, 28, 36)));
			profiles.Add(ModContent.ItemType<PerfectDark>(), new FinalFractalHelper.FinalFractalProfile(50f, new Color(122, 66, 191)));
			profiles.Add(ModContent.ItemType<VeinBurster>(), new FinalFractalHelper.FinalFractalProfile(52f, new Color(237, 28, 36)));
			profiles.Add(ModContent.ItemType<SeashineSword>(), new FinalFractalHelper.FinalFractalProfile(40f, new Color(91, 158, 232)));
			#endregion
		}

		public static bool CheckNoWormParticles(bool calamityResult) => calamityResult && !Terratweaks.Calamitweaks.NoWormParticles;

		public static bool CheckNoPlantParticles(bool calamityResult) => calamityResult && !Terratweaks.Calamitweaks.NoPlantParticles;

		public static bool CheckNoTimedDR(bool calamityResult) => calamityResult || Terratweaks.Calamitweaks.NoTimedDR;

		private void DisableEnemyParticles(ILContext il)
		{
			var c = new ILCursor(il);

			for (int i = 0; i < 3; i++)
			{
				if (!c.TryGotoNext(i => i.MatchCall("Terraria.Utils", "NextBool")))
				{
					Mod.Logger.Warn($"Calamitweaks IL edit failed when trying to disable {(i == 0 ? "worm" : "plant")} particles! Dumping IL logs...");
					MonoModHooks.DumpIL(Mod, il);
					return;
				}

				c.Index++;
				if (i == 0)
					c.Emit(OpCodes.Call, GetType().GetMethod(nameof(CheckNoWormParticles), BindingFlags.Public | BindingFlags.Static));
				else
					c.Emit(OpCodes.Call, GetType().GetMethod(nameof(CheckNoPlantParticles), BindingFlags.Public | BindingFlags.Static));
			}
		}

		private void DisableTimedDR(ILContext il)
		{
			var c = new ILCursor(il);

			if (!c.TryGotoNext(i => i.MatchLdsfld("CalamityMod.Events.BossRushEvent", "BossRushActive")))
			{
				Mod.Logger.Warn("Calamitweaks IL edit failed when trying to disable timed DR! Dumping IL logs...");
				MonoModHooks.DumpIL(Mod, il);
				return;
			}

			c.Index++;
			c.Emit(OpCodes.Call, GetType().GetMethod(nameof(CheckNoTimedDR), BindingFlags.Public | BindingFlags.Static));
		}

		private static void DisablePatreonNames(Action<CalamityGlobalTownNPC, NPC, Mod> orig, CalamityGlobalTownNPC self, NPC npc, Mod mod)
		{
			// By not calling the original function, it never runs, which should mean no patreon names!
			// This likely won't change the names of NPCs already in the world but-
			if (Terratweaks.Calamitweaks.NoPatreonNPCNames)
				return;

			orig(self, npc, mod);
		}

		private void MoveItemsToEnd(Recipe recipe, params int[] items)
		{
			foreach (int item in items)
			{
				if (recipe.TryGetIngredient(item, out Item ingredient))
				{
					// Get the number of items used in the recipe normally
					// This ensures that any time Calamity updates, I don't need to manually update the quantities of any rebalanced recipes
					int num = ingredient.stack;

					recipe.RemoveIngredient(item);

					recipe.AddIngredient(item, num);
				}
			}
		}

		public override void PostAddRecipes()
		{
			// If none of these configs are active, we don't need to change any recipes
			// This is done for performance reasons- there's no need to iterate over every recipe if we know we won't be changing any
			if (!Terratweaks.Calamitweaks.DeificAmuletBuff && !Terratweaks.Calamitweaks.AsgardsValorBuff && !Terratweaks.Calamitweaks.EarlyGrandGelatin)
				return;

			foreach (Recipe recipe in Main.recipe)
			{
				if (Terratweaks.Calamitweaks.DeificAmuletBuff && recipe.HasResult(ModContent.ItemType<DeificAmulet>()))
				{
					// Add Charm of Myths to the Deific Amulet recipe
					recipe.AddIngredient(ItemID.CharmofMyths);

					// Then, move the Astral Bars to the bottom slot of the recipe
					MoveItemsToEnd(recipe, ModContent.ItemType<AstralBar>());
				}

				if (Terratweaks.Calamitweaks.AsgardsValorBuff && recipe.HasResult(ModContent.ItemType<AsgardsValor>()))
				{
					// Ankh Shield is added first, since it was originally the first item in the recipe when it was originally part of it
					recipe.AddIngredient(ItemID.AnkhShield);

					// Move Ornate Shield so it's after the Ankh Shield
					MoveItemsToEnd(recipe, ModContent.ItemType<OrnateShield>());

					// Then add Shield of the Ocean and Deep Diver, which will now be after Ornate Shield
					recipe.AddIngredient(ModContent.ItemType<ShieldoftheOcean>())
						.AddIngredient(ModContent.ItemType<DeepDiver>());

					// Finally, shift the materials to the end of the recipe
					MoveItemsToEnd(recipe, ModContent.ItemType<CoreofCalamity>(), ItemID.HallowedBar);
				}

				if (Terratweaks.Calamitweaks.EarlyGrandGelatin && recipe.HasResult(ModContent.ItemType<GrandGelatin>()))
				{
					// Remove the souls
					recipe.RemoveIngredient(ItemID.SoulofLight);
					recipe.RemoveIngredient(ItemID.SoulofNight);

					// Add purified gel in their place
					recipe.AddIngredient(ModContent.ItemType<PurifiedGel>(), 5);
				}
			}
		}
	}
}