using System;
using UnityEngine;

namespace ReclaimingEntropy.Critobs.normalfish;

public sealed class nfHooks
{
	public static void OnEnable()
	{
		On.JetFishGraphics.InitiateSprites += JetFishGraphics_InitiateSprites;
		On.JetFishGraphics.DrawSprites += JetFishGraphics_DrawSprites;
		On.JetFish.ctor += JetFish_ctor;
	}

	private static void JetFish_ctor(On.JetFish.orig_ctor orig, JetFish self, AbstractCreature abstractCreature, World world)
	{
		orig(self, abstractCreature, world);
		if (self.Template.type == CreatureTemplateType.normalfish)
		{
			self.albino = false;
		}
	}

	private static void JetFishGraphics_DrawSprites(On.JetFishGraphics.orig_DrawSprites orig, JetFishGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
	{
		try
		{
			orig(self, sLeaser, rCam, timeStacker, camPos);
			if (!(self.fish.Template.type == CreatureTemplateType.normalfish))
			{
				return;
			}
			FSprite fSprite = sLeaser.sprites[sLeaser.sprites.Length - 1];
			Vector2 vector = Vector2.Lerp(Vector2.Lerp(self.fish.bodyChunks[0].lastPos, self.fish.bodyChunks[0].pos, timeStacker), Vector2.Lerp(self.fish.bodyChunks[1].lastPos, self.fish.bodyChunks[1].pos, timeStacker), 0.3f);
			fSprite.x = vector.x - camPos.x;
			fSprite.y = vector.y - camPos.y;
			fSprite.scale = 1.5f;
			if (!self.fish.dead)
			{
				if (self.fish.bodyChunks[0].vel.x < 0f)
				{
					fSprite.scaleX = 1.7f;
				}
				else if (self.fish.bodyChunks[0].vel.x > 0f)
				{
					fSprite.scaleX = -1.7f;
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("exc from normalfish drawsprites", obj);
		}
	}

	private static void JetFishGraphics_InitiateSprites(On.JetFishGraphics.orig_InitiateSprites orig, JetFishGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
	{
		try
		{
			orig(self, sLeaser, rCam);
			if (self != null && self.fish != null && self.fish.Template.type == CreatureTemplateType.normalfish)
			{
				FSprite[] array = new FSprite[sLeaser.sprites.Length + 1];
				array[sLeaser.sprites.Length] = new FSprite("atlases/normalfish");
				for (int i = 0; i < sLeaser.sprites.Length; i++)
				{
					array[i] = sLeaser.sprites[i];
					array[i].alpha = 0f;
				}
				sLeaser.sprites = array;
				self.AddToContainer(sLeaser, rCam, null);
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("exception from graphicsinit ", obj);
		}
	}
}
