using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("Spooky")]
	public class SpookyTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("Spooky");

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
		[Header("ItemTweaks")]
		
		[Slider]
		[Range(1,10)]
		[DefaultValue(7)]
		public int BetterWateringGourd { get; set; }

		// Misc. Tweaks
		//[Header("MiscTweaks")]

		// Town NPC Tweaks
		//[Header("TownNpcTweaks")]
	}
}
