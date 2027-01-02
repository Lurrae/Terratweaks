using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

namespace Terratweaks.Projectiles
{
	public class SpiderWeb : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 75;
			Projectile.height = 75;
			Projectile.tileCollide = false;
			Projectile.timeLeft = Conversions.ToFrames(30); // 30 second lifetime
			Projectile.penetrate = -1;
			Projectile.usesIDStaticNPCImmunity = true;
			Projectile.idStaticNPCHitCooldown = 5;
		}

		public override bool? CanDamage() => false;

		public override void AI()
		{
			// Look for NPCs and hostile projectiles that could be overlapping this web, and slow them down if they are
			// Only checks within a limited range so that enemies that are definitely out of range are excluded
			// This range is based on the NPC's size and the web's size so it won't leave out enemies that are absolutely massive for some reason
			foreach (NPC npc in Main.npc.Where(n => n.active && n.Distance(Projectile.Center) < 100 + n.width + Projectile.width))
			{
				if (Projectile.Colliding(Projectile.getRect(), npc.getRect()))
					npc.AddBuff(BuffID.Webbed, 5); // Apply for 5 frames so that as soon as the enemy is no longer overlapping, it returns to normal speed
			}

			// Ditto, but for projectiles
			foreach (Projectile other in Main.projectile.Where(p => p.active && p.hostile && p.Distance(Projectile.Center) < 100 + p.width + Projectile.width))
			{
				if (Projectile.Colliding(Projectile.getRect(), other.getRect()))
					other.GetGlobalProjectile<TerratweaksGlobalProj>().webbed = true;
			}
		}

		// Modify the scale in drawcode so that the hitbox isn't affected by the spawning/despawning animation
		public override bool PreDraw(ref Color lightColor)
		{
			Texture2D texture = (Texture2D)ModContent.Request<Texture2D>($"Terraria/Images/Extra_32");
			Vector2 pos = Projectile.Center - Main.screenPosition;
			float targetScale = 1f;
			
			// When the projectile first spawns in, and when it is about to despawn, grow and shrink respectively
			if (Projectile.timeLeft > Conversions.ToFrames(30) - 5) // First five frames of life
			{
				// Start at 0% scale and grow by 20% until frame 5
				targetScale = 0.2f * (Conversions.ToFrames(30) - Projectile.timeLeft);
			}
			else if (Projectile.timeLeft <= 5)
			{
				// Start at 100% scale and shrink by 20% until the last frame
				targetScale = 0.2f * Projectile.timeLeft;
			}
			
			Main.EntitySpriteDraw(texture, pos, null, lightColor, Projectile.rotation, new Vector2(Projectile.width / 2, Projectile.height / 2), targetScale, SpriteEffects.None);

			return false;
		}
	}
}