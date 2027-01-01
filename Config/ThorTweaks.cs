using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[JITWhenModsEnabled("ThoriumMod")]
	public class ThorTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("ThoriumMod");

		// Accessory Tweaks
		//[Header("AccTweaks")]

		// Block and Biome Tweaks
		[Header("BlockBiomeTweaks")]

		[DefaultValue(false)]
		public bool BombableADBlocks { get; set; }

		// Boss and Event Tweaks
		//[Header("BossTweaks")]

		// Enemy Tweaks
		//[Header("EnemyTweaks")]

		// Gameplay Tweaks
		//[Header("GameplayTweaks")]

		// General Item Tweaks
		[Header("ItemTweaks")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool ZenithRecipeOverhaul { get; set; }

		// Misc. Tweaks
		[Header("MiscTweaks")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool CombinedStationSupport { get; set; }

		// Town NPC Tweaks
		[Header("TownNpcTweaks")]

		[DefaultValue(false)]
		public bool EatCooksFoodInCombat { get; set; }
	}
}
