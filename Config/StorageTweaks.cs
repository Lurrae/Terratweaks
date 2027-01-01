using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("MagicStorage")]
	public class StorageTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("MagicStorage");

		// Accessory Tweaks
		//[Header("AccTweaks")]

		// Block and Biome Tweaks
		//[Header("BlockBiomeTweaks")]

		// Boss and Event Tweaks
		//[Header("BossTweaks")]

		// Combined Station Crossmod Compatibility
		[Header("CombinedStationSupport")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool CalamityCSS { get; set; }

		[ReloadRequired]
		[DefaultValue(true)]
		public bool CatalystCSS { get; set; }

		[ReloadRequired]
		[DefaultValue(true)]
		public bool ThoriumCSS { get; set; }

		// Enemy Tweaks
		//[Header("EnemyTweaks")]

		// Gameplay Tweaks
		//[Header("GameplayTweaks")]

		// General Item Tweaks
		[Header("ItemTweaks")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool ReducedResearchCounts { get; set; }

		[ReloadRequired]
		[DefaultValue(true)]
		public bool IncreasedMaxStack { get; set; }

		[ReloadRequired]
		[Slider]
		[Range(0, 20)]
		[DefaultValue(0)]
		public int RepeatableShadowDiamonds { get; set; }

		// Misc. tweaks
		//[Header("MiscTweaks")]

		// Town NPC tweaks
		//[Header("TownNpcTweaks")]
	}
}
