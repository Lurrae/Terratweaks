using Terraria.ModLoader.Config;
using System.ComponentModel;
using Microsoft.Xna.Framework;

namespace Terratweaks.Config
{
	public class TerratweaksConfig_Client : ModConfig
	{
		public override ConfigScope Mode => ConfigScope.ClientSide;

		// Buff Tweaks
		[Header("BuffTweaks")]

		[DefaultValue(false)]
		public bool OverrideSpelunkerGlow { get; set; }

		[ColorNoAlpha]
		[DefaultValue(typeof(Color), "255, 255, 255, 255")]
		public Color TreasureGlowColor { get; set; }

		[DefaultValue(false)]
		public bool OverrideDangerGlow { get; set; }

		[ColorNoAlpha]
		[DefaultValue(typeof(Color), "255, 255, 255, 255")]
		public Color DangerGlowColor { get; set; }

		[DefaultValue(false)]
		public bool OverrideHunterGlow { get; set; }

		[ColorNoAlpha]
		[DefaultValue(typeof(Color), "255, 255, 255, 255")]
		public Color EnemyGlowColor { get; set; }

		[ColorNoAlpha]
		[DefaultValue(typeof(Color), "255, 255, 255, 255")]
		public Color FriendlyGlowColor { get; set; }

		// Misc. Tweaks
		[Header("MiscTweaks")]

		[DefaultValue(NoRandomCritSetting.Off)]
		public NoRandomCritSetting NoRandomCrit { get; set; }

		// Tooltip Tweaks
		[Header("TooltipTweaks")]

		[DefaultValue(true)]
		public bool EstimatedDPS { get; set; }

		[DefaultValue(true)]
		public bool GrammarCorrections { get; set; }

		[DefaultValue(true)]
		public bool HammushTooltip { get; set; }

		[DefaultValue(true)]
		public bool HideFavoritedTips { get; set; }

		[ReloadRequired]
		[DefaultValue(false)]
		public bool HideItemModifiedTips { get; set; }

		[DefaultValue(false)]
		public bool HideMilestoneTips { get; set; }

		[DefaultValue(true)]
		public bool PermBuffTips { get; set; }

		[DefaultValue(true)]
		public bool StatsInTip { get; set; }

		[DefaultValue(true)]
		public bool WingStatsInTip { get; set; }

		[DefaultValue(false)]
		public bool NoOneDropLogo { get; set; }
	}
}
