using CalamityMod.Tiles.Furniture.CraftingStations;
using CatalystMod.Tiles.Furniture.CraftingStations;
using MagicStorage.Stations;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;
using ThoriumMod.Tiles;

namespace Terratweaks.Magitweaks
{
	// Actually add the new crafting stations to the respective tiles, otherwise they won't count as the new stations!
	[JITWhenModsEnabled("CalamityMod", "MagicStorage")]
	public class CombinedStationModifications_Calamity : GlobalTile
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CalamityMod") && ModLoader.HasMod("MagicStorage");

		public override int[] AdjTiles(int type)
		{
			List<int> newAdjTiles = base.AdjTiles(type).ToList();

			if (!Terratweaks.Magitweaks.CalamityCSS)
				return newAdjTiles.ToArray();

			if (type == ModContent.TileType<CombinedFurnitureStations2Tile>() || type == ModContent.TileType<CombinedStations4Tile>())
			{
				newAdjTiles.AddRange([ModContent.TileType<AshenAltar>(), ModContent.TileType<PlagueInfuser>(), ModContent.TileType<VoidCondenser>()]);
			}

			if (type == ModContent.TileType<CombinedStations4Tile>())
			{
				newAdjTiles.AddRange([ModContent.TileType<ProfanedCrucible>(), ModContent.TileType<SCalAltar>(), ModContent.TileType<SCalAltarLarge>(), ModContent.TileType<CosmicAnvil>(), ModContent.TileType<DraedonsForge>()]);
			}

			return newAdjTiles.ToArray();
		}
	}

	[JITWhenModsEnabled("CatalystMod", "MagicStorage")]
	public class CombinedStationModifications_Catalyst : GlobalTile
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CatalystMod") && ModLoader.HasMod("MagicStorage");

		public override int[] AdjTiles(int type)
		{
			List<int> newAdjTiles = base.AdjTiles(type).ToList();

			if (!Terratweaks.Magitweaks.CatalystCSS)
				return newAdjTiles.ToArray();

			if (type == ModContent.TileType<CombinedStations4Tile>())
			{
				newAdjTiles.AddRange([ModContent.TileType<AstralTransmogrifier>()]);
			}

			return newAdjTiles.ToArray();
		}
	}

	[JITWhenModsEnabled("ThoriumMod", "MagicStorage")]
	public class CombinedStationModifications_Thorium : GlobalTile
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod") && ModLoader.HasMod("MagicStorage");

		public override int[] AdjTiles(int type)
		{
			List<int> newAdjTiles = base.AdjTiles(type).ToList();

			if (!Terratweaks.Magitweaks.ThoriumCSS)
				return newAdjTiles.ToArray();

			if (type == ModContent.TileType<CombinedStations1Tile>() ||
				type == ModContent.TileType<CombinedStations2Tile>() ||
				type == ModContent.TileType<CombinedStations3Tile>() ||
				type == ModContent.TileType<CombinedStations4Tile>())
			{
				newAdjTiles.AddRange([ModContent.TileType<ThoriumAnvil>(), ModContent.TileType<ArcaneArmorFabricator>()]);
			}

			if (type == ModContent.TileType<CombinedStations3Tile>() || type == ModContent.TileType<CombinedStations4Tile>())
			{
				newAdjTiles.AddRange([ModContent.TileType<SoulForge>(), ModContent.TileType<SoulForgeNew>()]);
			}

			return newAdjTiles.ToArray();
		}
	}
}