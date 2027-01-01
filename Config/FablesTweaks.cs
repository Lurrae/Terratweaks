using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("CalamityFables")]
	public class FablesTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("CalamityFables");

		// Accessory Tweaks
		//[Header("AccTweaks")]

		// Block and Biome Tweaks
		//[Header("BlockBiomeTweaks")]
		
		// Boss and Event Tweaks
		//[Header("BossTweaks")]

		// Enemy Tweaks
		[Header("EnemyTweaks")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool EzFablesBanners { get; set; }

		// Gameplay Tweaks
		//[Header("GameplayTweaks")]

		// General Item Tweaks
		//[Header("ItemTweaks")]

		// Infernum Tweaks
		//[Header("InfernumTweaks")]

		// Misc. tweaks
		//[Header("MiscTweaks")]

		// Town NPC tweaks
		//[Header("TownNpcTweaks")]
	}
}
