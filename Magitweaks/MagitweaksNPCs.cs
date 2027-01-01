using MagicStorage.Items;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;

namespace Terratweaks.Magitweaks
{
	[JITWhenModsEnabled("MagicStorage")]
	public class MagitweaksNPCs : GlobalNPC
	{
		public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("MagicStorage");

		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
		{
			// If Repeatable Shadow Diamonds percentage is set above 0%, there needs to be a chance to drop a Shadow Diamond if the original conditions fail
			// The config is stored as a percentage chance, which means we need to convert it to a 1/X fraction ourselves
			int repeatDropChance = Terratweaks.Magitweaks.RepeatableShadowDiamonds;
			int itemId = ModContent.ItemType<ShadowDiamond>();

			if (repeatDropChance > 0)
			{
				List<IItemDropRule> rules = npcLoot.Get();
				//IItemDropRule newRule = null;
				foreach (var rule in rules)
				{
					if (rule is LeadingConditionRule lrule)
					{
						// Some bosses drop more diamonds in Expert Mode, which changes how the rules are chained
						if (lrule.ChainedRules[0].RuleToChain is DropBasedOnExpertMode emrule)
						{
							if (emrule.ruleForNormalMode is CommonDrop cd && cd.itemId == itemId)
							{
								lrule.OnFailedConditions(new CommonDropNotScalingWithLuck(itemId, repeatDropChance, 1, 1));
								break;
							}
						}
						else if (lrule.ChainedRules[0].RuleToChain is CommonDrop cd && cd.itemId == itemId)
						{
							lrule.OnFailedConditions(new CommonDropNotScalingWithLuck(itemId, repeatDropChance, 1, 1));
							break;
						}
					}
				}
			}
		}
	}
}