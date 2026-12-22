# What is Terratweaks?
Terratweaks is a mod for tModLoader on Terraria 1.4.4.9 which adds an enormous number of toggleable changes, or "tweaks", to the base game. Terratweaks also includes sets of toggles for certain popular mods- like Calamitweaks for the Calamity Mod or Thoritweaks for the Thorium Mod.

# What does Terratweaks add?
Terratweaks currently has far too many individual toggles for me to list them all here. I'm hoping to figure out some way to publish a comprehensive list of all the toggles somewhere, maybe on a Github Wiki? For now, though, I'll just list all of the categories that currently exist:
* Terratweaks' main server config file (`TerratweaksConfig`) contains the vast majority of Terratweaks' features. In addition to being able to access cross-mod configuration options from here (more on those below), there are X categories of tweaks:
  * Block and Biome Tweaks - Ex: Making the Dungeon's Cracked Bricks all break at once or configuring how many tombstones are needed to form a Graveyard biome
  * Boss and Event Tweaks - Ex: Giving Deerclops the ability to regenerate health when no players are nearby, cancelling an invasion if players/town NPCs die too many times, or guaranteeing Chippy's Couch drops on the first Skeletron kill
  * Buff Tweaks - Ex: Changing what Dangersense Potions highlight or making station buffs persist after death
  * Enemy Tweaks - Ex: Making all enemies in the Goblin Invasion drop Tattered Cloth or reworking enemies that have invulnerability states (such as Granite Golems/Elementals and Jellyfish in Expert Mode)
  * Expert Mode Accessory Buffs - Ex: Making the Gravity Globe be the Expert drop of Lunatic Cultist instead of it being dropped by Moon Lord, or making certain boss' Expert drops upgrade after defeating certain other bosses
  * Expert Mode Tweaks - Ex: Removing several annoying features of Expert Mode (snow biome chilling water, enemy stat scaling, longer debuff times, and reduced life regeneration) or making the treasure bags of certain bosses drop more weapons
  * For the Worthy Tweaks - Ex: Preventing Sky Crates from dropping items you shouldn't be able to get yet or preventing certain enemies/bosses from destroying blocks with their attacks
  * General Item Tweaks - Ex: Adding more ingredients and effects to certain combination accessories, enabling an "auto-fishing" feature, or reworking weapons, accessories, or pets
  * Joke Tweaks - Ex: Making the Waldo painting appear literally everywhere in the drunk seed or making Paper Airplanes apply the Bleeding debuff to players when thrown and enemies when hit by them
  * Misc. Tweaks - Ex: Making gold critters drop gold coins if they're killed or disabling Fallen Stars' ability to damage enemies
  * Town NPC Tweaks - Ex: Making bound NPCs impervious to harm, making specific NPCs sell extra items, or removing biome-based restrictions on all wares
  * Vanilla Armorset Reworks - Ex: Giving certain Hardmode armor sets (Cobalt, Mythril, Adamantite, Spider, and Spooky) new set bonuses or making Monk Armor provide whip buffs
* Terratweaks also has a client config (`TerratweaksConfig_Client`) which only has three categories at the moment:
  * Buff Tweaks - Ex: Altering the colors of Spelunker and Dangersense Potions' glowing effects
  * Misc. Tweaks - Currently only has one feature, "Consistent Critical Hits", which reworks crits to happen after a specific number of attacks instead of being random, using what would normally be the crit chance to calculate how many attacks between each crit
  * Tooltip Tweaks - Ex: Hiding certain tooltip lines or printing additional stats in items' tooltips
* Within the main config, there are several additional sub-categories. These sub-categories are as follows:
  * Craftable Uncraftables - Contains toggles that enable crafting recipes or Shimmer transmutation recipes for items that normally cannot be crafted
  * Calamitweaks - The first and largest cross-mod subsection, featuring toggles that affect features in the Calamity Mod
  * Thoritweaks - Contains toggles that affect features in the Thorium Mod
  * Alchemitweaks - Contains toggles that affect features in the Alchemist NPC Lite mod. Note that Alchemitweaks' features do NOT apply to the full version of the Alchemist NPC mod!
  * Eternitweaks - Contains toggles that affect features in the Fargo's Souls Mod. This section was removed in Terratweaks v1.6.6.6 due to breaking with the 2.0 update of that mod, but it will be returning soon!
  * Spookitweaks - Contains toggles that affect features in the Spooky Mod. Currently only has one feature: Better Watering Gourd, which allows you to control the exact odds of getting extra seeds and blooms with the Watering Gourd's buff active

# How do I install Terratweaks?
Under normal circumstances, Terratweaks can be installed from tModLoader's Steam Workshop page on Steam, as well as through the in-game Mod Browser. After being installed once, Terratweaks, like any other Terraria mod, will automatically update itself when the game launches.<br/>
However, if for some reason the Steam Workshop is down or the mod isn't updating, or if you need a previous version of Terratweaks for whatever reason, the "releases" page here on GitHub contains all versions from v1.6.6.6 onwards as `.tmod` files. These can be downloaded and installed into Terraria through the following process:
1. Find the version of Terratweaks you want to download. I believe the most recent release will always be at the top, and it will always be labeled as such, making it easy to find the most recent mod version.
2. Download the `Terratweaks.tmod` file. You can also optionally choose to download the mod's source code as a zipped archive if you'd like, but the instructions below are for the `.tmod` file specifically and will not work if you choose the "Source code (zip)" or "Source code (tar.gz)" options.
3. Save the file into the `C:\Users\[your PC user's name]\Documents\My Games\Terraria\tModLoader\ModSources` folder (note: I believe the folder path may be different on Mac/Linux, but as long as you can find your Documents folder you should be fine?)
4. Boot up tModLoader through Steam, and you should now have a new version of Terratweaks!
