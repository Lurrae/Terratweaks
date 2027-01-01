using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("InfernumMode")]
	public class InfernumTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("InfernumMode");
		
		// Accessory Tweaks
		//[Header("AccTweaks")]

		// Block and Biome Tweaks
		//[Header("BlockBiomeTweaks")]

		// Boss and Event Tweaks
		[Header("BossTweaks")]

		[DefaultValue(false)]
		public bool AllowGamerChairInInfernumScal { get; set; }

		// Enemy Tweaks
		//[Header("EnemyTweaks")]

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
