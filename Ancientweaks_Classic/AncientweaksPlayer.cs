using AAModClassic;
using System;
using Terraria;
using Terraria.ModLoader;

namespace Terratweaks.Ancientweaks_Classic
{
	[JITWhenModsEnabled("AAModClassic")]
	public class AncientweaksPlayer : ModPlayer
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("AAModClassic");

		public override void PostUpdateEquips()
		{
			if (Terratweaks.Ancientweaks_Classic.YamataDisablesSI)
			{
				var aaPlr = Player.GetModPlayer<ZAAPlayer>();

				if (aaPlr.YamataGravity || aaPlr.YamataAGravity)
				{
					// Radiant Insignia is handled elsewhere, and Calamity already nerfs SI, so both of those cases need to be accounted for
					if (Player.empressBrooch && !Terratweaks.Config.SIRework && !ModLoader.HasMod("CalamityMod"))
					{
						Player.empressBrooch = false;
						Player.wingTimeMax = (int)Math.Round(Player.wingTimeMax * 1.25f);
						Player.jumpSpeedBoost += 0.5f;
						Player.runAcceleration *= 1.1f;
					}
				}
			}
		}
	}
}