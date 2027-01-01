using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("AlchemistNPCLite")]
	public class AlchTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("AlchemistNPCLite");

		// Accessory Tweaks
		//[Header("AccTweaks")]

		// Block and Biome Tweaks
		//[Header("BlockBiomeTweaks")]

		// Boss and Event Tweaks
		//[Header("BossTweaks")]

		// Enemy Tweaks
		//[Header("EnemyTweaks")]

		// Gameplay Tweaks
		//[Header("GameplayTweaks")]

		// General Item Tweaks
		//[Header("ItemTweaks")]

		// Misc. Tweaks
		//[Header("MiscTweaks")]

		// Town NPC Tweaks
		[Header("TownNpcTweaks")]

		[ReloadRequired]
		[DefaultValue(false)]
		public bool AntiCheese { get; set; }

		[ReloadRequired]
		[DefaultValue(false)]
		public bool DisableCustomPotions { get; set; }
	}
}
