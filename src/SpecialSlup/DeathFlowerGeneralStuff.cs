using System;
using System.Collections.Generic;
using System.Linq;
using MoreSlugcats;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public class DeathFlowerGeneralStuff
{
	public static void OnEnable()
	{
		On.KarmaFlower.Update += KarmaUpdate;
	}

	private static void KarmaUpdate(On.KarmaFlower.orig_Update orig, KarmaFlower self, bool eu)
	{
		orig(self, eu);
		try
		{
			if (self != null && self.AbstrConsumable != null && self.AbstrConsumable.unrecognizedAttributes != null)
			{
				Color rgb = new HSLColor(11f / 18f, 0.7f, 0.6f).rgb;
				Color rgb2 = new HSLColor(0f, 1f, 0.75f).rgb;
				Color rgb3 = new HSLColor(19f / 72f, 0.2f, 0.6f).rgb;
				string text = self.AbstrConsumable.unrecognizedAttributes[0];
				FlowerAttributes(self, (text == ":Diver") ? rgb : ((text == ":Pyro") ? rgb2 : rgb3));
				FlowerStun(self);
				FlowerRevivalCheck(self);
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from KarmaUpdate:", obj);
		}
	}

	private static void FlowerAttributes(KarmaFlower self, Color color)
	{
		self.canBeHitByWeapons = false;
		self.forbiddenToPlayer = (self.forbiddenToPlayer == 10) ? 10 : 1000;
		self.color = color;
	}

	private static void FlowerStun(KarmaFlower self)
	{
		try
		{
			for (int i = 0; i < self.room.abstractRoom.creatures.Count; i++)
			{
				AbstractCreature abstractCreature = self.room.abstractRoom.creatures[i];
				if (abstractCreature != null && abstractCreature.realizedCreature != null && Custom.DistLess(self.firstChunk.pos, abstractCreature.realizedCreature.mainBodyChunk.pos, 60f) && abstractCreature.creatureTemplate.type != MoreSlugcatsEnums.CreatureTemplateType.SlugNPC && abstractCreature.creatureTemplate.type != CreatureTemplate.Type.Slugcat)
				{
					abstractCreature.realizedCreature.Stun(50);
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from FlowerStun", obj);
		}
	}

	private static void FlowerRevivalCheck(KarmaFlower self)
	{
		try
		{
			if (self.room.abstractRoom.entities.Count <= 0)
			{
				return;
			}
			IEnumerable<KarmaFlower> enumerable = from entity in self.room.abstractRoom.entities.Where(entity =>
            {
					if (entity == self.abstractPhysicalObject || ((AbstractPhysicalObject)entity).type != AbstractPhysicalObject.AbstractObjectType.KarmaFlower)
					{
						return false;
					}
					string[] unrecognizedAttributes = ((AbstractPhysicalObject)entity).unrecognizedAttributes;
					return (unrecognizedAttributes == null || !unrecognizedAttributes.Any(deathName => deathName == ":Diver" || deathName == ":Pyro" || deathName == ":Morti")) && Custom.DistLess(self.abstractPhysicalObject.pos, entity.pos, 3f);
				})
				select (KarmaFlower)((AbstractPhysicalObject)entity).realizedObject;
			if (enumerable != null && enumerable.Count() > 0 && self.room.game.manager.fadeToBlack < 1f)
			{
				if (self.room.game.session is StoryGameSession session && session.saveState.deathPersistentSaveData.karma > 0)
				{
					self.room.AddObject(new Revival(self, enumerable.First(), self.room));
				}
				else if (self.room.game.session is StoryGameSession)
				{
					self.room.game.cameras[0].hud.karmaMeter.blinkRed = true;
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from KarmaUpdate (ReviveUpdate):", obj);
		}
	}
}
