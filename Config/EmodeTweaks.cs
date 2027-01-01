using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("FargowiltasSouls")]
	public class EmodeTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("FargowiltasSouls");

		// Accessory Tweaks
		//[Header("AccTweaks")]

		// Block and Biome Tweaks
		//[Header("BlockBiomeTweaks")]

		//[DefaultValue(false)]
		//public bool NoEnvironmentalDebuffs { get; set; }

		// Boss and Event Tweaks
		//[Header("BossTweaks")]

		//[DefaultValue(false)]
		//public bool NoClassSealDebuffs { get; set; }

		//[ReloadRequired]
		//[DefaultValue(false)]
		//public bool EternalEnergyAccessibility { get; set; }

		// Enemy Tweaks
		//[Header("EnemyTweaks")]

		// Gameplay Tweaks
		[Header("GameplayTweaks")]

		[DefaultValue(true)]
		public bool EmodeLightningBuff { get; set; }

		// General Item Tweaks
		//[Header("ItemTweaks")]

		// Misc. Tweaks
		//[Header("MiscTweaks")]

		// Town NPC Tweaks
		//[Header("TownNpcTweaks")]
	}
}
