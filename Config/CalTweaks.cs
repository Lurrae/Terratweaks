using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace Terratweaks.Config
{
	[ExtendsFromMod("CalamityMod")]
	public class CalTweaks : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ServerSide;

		public override bool Autoload(ref string name) => ModLoader.HasMod("CalamityMod");

		// Accessory Tweaks
		[Header("AccTweaks")]

		[ReloadRequired]
		[DefaultValue(false)]
		public bool AsgardsValorBuff { get; set; }

		[ReloadRequired]
		[DefaultValue(false)]
		public bool DeificAmuletBuff { get; set; }

		[ReloadRequired]
		[DefaultValue(true)]
		public bool EarlyGrandGelatin { get; set; }

		[DefaultValue(true)]
		public bool RadiantInsigniaUpgradesFromAscendant { get; set; }

		[DefaultValue(false)]
		public bool SummonerAccBuffs { get; set; }

		// Block and Biome Tweaks
		//[Header("BlockBiomeTweaks")]
		
		// Boss and Event Tweaks
		//[Header("BossTweaks")]

		//[ReloadRequired]
		//[DefaultValue(ProfanedSoulCrystalSetting.Off)]
		//public ProfanedSoulCrystalSetting EnragedProvDropsSoulCrystal { get; set; }

		// Enemy Tweaks
		[Header("EnemyTweaks")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool EzCalBanners { get; set; }

		[DefaultValue(true)]
		public bool NoPlantParticles { get; set; }

		[DefaultValue(true)]
		public bool NoWormParticles { get; set; }

		// Gameplay Tweaks
		[Header("GameplayTweaks")]

		[DefaultValue(false)]
		public bool DRBuffs { get; set; }

		[DefaultValue(false)]
		public bool NoDefenseDamage { get; set; }

		[DefaultValue(false)]
		public bool NoTimedDR { get; set; }

		// General Item Tweaks
		[Header("ItemTweaks")]

		[ReloadRequired]
		[DefaultValue(false)]
		public bool ConsumableCalBossSummons { get; set; }

		[ReloadRequired]
		[DefaultValue(false)]
		public bool OnionMasterMode { get; set; }

		[ReloadRequired]
		[DefaultValue(false)]
		public bool RevertPickSpeedBuffs { get; set; }

		[ReloadRequired]
		[DefaultValue(true)]
		public bool ZenithRecipeOverhaul { get; set; }

		// Misc. tweaks
		[Header("MiscTweaks")]

		[ReloadRequired]
		[DefaultValue(true)]
		public bool CombinedStationSupport { get; set; }

		[DefaultValue(true)]
		public bool NoLifestealCooldown { get; set; }

		[ReloadRequired]
		[DefaultValue(true)]
		public bool CraftableHostileTurrets { get; set; }

		// Town NPC tweaks
		[Header("TownNpcTweaks")]

		[ReloadRequired]
		[DefaultValue(false)]
		public bool NoPatreonNPCNames { get; set; }
	}
}
