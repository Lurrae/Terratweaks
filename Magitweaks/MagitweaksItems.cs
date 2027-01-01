using MagicStorage.Items;
using Terraria;
using Terraria.ModLoader;

namespace Terratweaks.Magitweaks
{
	[JITWhenModsEnabled("MagicStorage")]
	public class MagitweaksItems : GlobalItem
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("MagicStorage");

		public override void SetDefaults(Item item)
		{
			if (item.ModItem != null && item.ModItem.Mod.Name == "MagicStorage")
			{
				if (Terratweaks.Magitweaks.ReducedResearchCounts)
				{
					// Shadow Diamonds should require 3 to research, down from 10
					if (item.type == ModContent.ItemType<ShadowDiamond>())
						item.ResearchUnlockCount = 3;
					// Other items in the mod should require just 1 to research, down from usually 3 or 10
					else
						item.ResearchUnlockCount = 1;
				}

				// All items that can stack should have 9999 max stack, up from 99
				if (Terratweaks.Magitweaks.IncreasedMaxStack && item.maxStack > 1)
					item.maxStack = 9999;
			}
		}
	}
}