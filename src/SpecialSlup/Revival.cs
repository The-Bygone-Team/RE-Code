using System;
using System.Collections.Generic;
using System.Linq;
using Noise;
using ReclaimingEntropy.SpecialSlup.CWTs;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public class Revival : UpdatableAndDeletable
{
	private static KarmaFlower df;

	private static KarmaFlower kf;

	private static MoreSlugcats.GhostPing ping;

	private static LightSource kfLight;

	private static string phase = "empty";

	private static float kfLtarg;

	private static bool del = false;

	private static int counter = 0;

	public Revival(KarmaFlower death, KarmaFlower karma, Room room)
	{
		try
		{
			del = false;
			base.room = room;
			kf = karma;
			df = death;
			ping = new MoreSlugcats.GhostPing(room);
            kfLight = new(kf.firstChunk.pos, environmentalLight: true, RainWorld.SaturatedGold, kf)
            {
                rad = 30f
            };
            ReviveUpdate(room);
			SlupAbilities.RevivesInProg.Add(this);
			On.MoreSlugcats.GhostPing.Update += GhostPing_Update;
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from Revival init: ", obj);
		}
	}

	private void GhostPing_Update(On.MoreSlugcats.GhostPing.orig_Update orig, MoreSlugcats.GhostPing self, bool eu)
	{
		orig(self, eu);
		if (SlupAbilities.RevivesInProg.Any(x => x.room == self.room))
		{
			if (self.prog > 0.3f && phase == "WAIT")
			{
				phase = "anim";
			}
			if (self.prog >= 1f && self.lastProg >= 1f)
			{
				self.Destroy();
			}
		}
	}

	public override void Update(bool eu)
	{
		base.Update(eu);
		ReviveUpdate(room);
		counter++;
		if (kfLight != null)
		{
			kfLight.pos = kf.firstChunk.pos;
			Mathf.Lerp(kfLight.rad, kfLtarg, kfLight.rad / 350f * 2f);
		}
		if (del)
		{
			kfLight?.Destroy();
			SlupAbilities.RevivesInProg.Remove(this);
			try
			{
				On.MoreSlugcats.GhostPing.Update -= GhostPing_Update;
			}catch (Exception e)
			{
				Debug.LogException(e);
			}
			Destroy();
		}
	}

	public static void ReviveUpdate(Room room)
	{
		try
		{
			bool flag = false;
			if (counter > 10000)
			{
				phase = "logic";
			}
			if (!del && df != null && kf != null && (phase != "WAIT" || phase == "anim"))
			{
				if (phase == "empty")
				{
					kf.CollideWithObjects = false;
					df.CollideWithObjects = false;
					kf.SetLocalGravity(0f);
					df.SetLocalGravity(0f);
					kf.Forbid();
					room.AddObject(kfLight);
					kfLtarg = 60f;
					kf.forbiddenToPlayer = ((kf.forbiddenToPlayer == 10) ? 10 : 1000);
					try
					{
						AbstractRoom abstractRoom = room.world.GetAbstractRoom(df.room.world.firstRoomIndex);
						for (int i = 0; i < room.abstractRoom.creatures.Count; i++)
						{
							if (df != null && !(df.room.abstractRoom.creatures[i].creatureTemplate.TopAncestor().type == MoreSlugcats.MoreSlugcatsEnums.CreatureTemplateType.SlugNPC) && !(df.room.abstractRoom.creatures[i].creatureTemplate.TopAncestor().type == CreatureTemplate.Type.Slugcat))
							{
								room.abstractRoom.creatures[i].realizedCreature.Stun(200);
							}
						}
					}
					catch (Exception obj)
					{
						Plugin.Log("Exception from ReviveUpdate (SideCreatureHandling):", obj);
					}
					phase = "ping set";
				}
				if (phase == "ping set")
				{
					ping.speed = 0.0095f;
					ping.go = true;
					room.AddObject(ping);
					phase = "WAIT";
				}
				if (phase == "anim")
				{
					try
					{
						if (kf.grabbedBy.Count > 0)
						{
							for (int j = 0; j < kf.grabbedBy.Count; j++)
							{
								kf.grabbedBy[j].Release();
							}
						}
						List<Vector2> list = new();
						for (int k = 0; k < 4; k++)
						{
							list.Add(df.firstChunk.pos);
							list.Add(Custom.fourDirections[k].ToVector2() + df.firstChunk.pos);
						}
						if (!list.Contains(kf.firstChunk.pos))
						{
							kfLtarg = 50f;
							kf.firstChunk.setPos = new Vector2(Mathf.Lerp(kf.firstChunk.pos.x, df.firstChunk.pos.x, 0.7f), Mathf.Lerp(kf.firstChunk.pos.y, df.firstChunk.pos.y, 0.4f));
						}
						else
						{
							df.room.AddObject(new ExplosionSpikes(df.room, df.firstChunk.pos, UnityEngine.Random.Range(14, 17), 16f, 40f, 4f, 100f, ((PlayerCarryableItem)df).color));
							df.room.PlaySound(SoundID.MENU_Karma_Ladder_Increase_Bump_Charge, df.firstChunk.pos, UnityEngine.Random.Range(0.8f, 1.1f), UnityEngine.Random.Range(0.9f, 1f));
							df.room.InGameNoise(new InGameNoise(df.firstChunk.pos, 8000f, df, 1f));
							kf.abstractPhysicalObject.pos = df.abstractPhysicalObject.pos;
							Plugin.Log("1 end");
							phase = "logic";
						}
					}
					catch (Exception obj2)
					{
						Plugin.Log("Exception from ReviveUpdate (PosChange):", obj2);
					}
				}
				if (phase == "logic")
				{
					try
					{
						AbstractCreature abstractCreature = new(pos: df.abstractPhysicalObject.pos, world: room.world, creatureTemplate: StaticWorld.GetCreatureTemplate(MoreSlugcats.MoreSlugcatsEnums.CreatureTemplateType.SlugNPC), realizedCreature: null, ID: new EntityID(-1, 5630));
						AbstrCreatureExtensions.PupAbstract pupAbstract2 = abstractCreature.TryGetPupAbstr();
						pupAbstract2.Variant ??= Revivee();
						string[] unrecognizedAttributes = df.abstractPhysicalObject.unrecognizedAttributes;
						int karma = ((StoryGameSession)df.room.game.session).saveState.deathPersistentSaveData.karma;
						((StoryGameSession)df.room.game.session).saveState.deathPersistentSaveData.karma = ((karma <= 1) ? (karma - 1) : (karma - 2));
						df.room.game.cameras[0].hud.karmaMeter.reinforceAnimation = 1;
						room.abstractRoom.AddEntity(abstractCreature);
						if (abstractCreature.Room.realizedRoom != null)
						{
							abstractCreature.RealizeInRoom();
						}
						if (((StoryGameSession)df.room.game.session).saveState.deathPersistentSaveData.karma <= 0 && ((Player)abstractCreature.realizedCreature).playerState is MoreSlugcats.PlayerNPCState)
						{
							(((Player)abstractCreature.realizedCreature).playerState as MoreSlugcats.PlayerNPCState).Malnourished = true;
						}
						((Player)abstractCreature.realizedCreature).slugcatStats.name = Revivee();
						string[] unrecognizedAttributes2 = df.abstractPhysicalObject.unrecognizedAttributes;
						if (unrecognizedAttributes2.IndexOf(":Morti") != -1)
						{
							SlupAbilities.mortiFlowerValues = null;
						}
						if (unrecognizedAttributes2.IndexOf(":Pyro") != -1)
						{
							SlupAbilities.pyroFlowerValues = null;
						}
						if (unrecognizedAttributes2.IndexOf(":Diver") != -1)
						{
							SlupAbilities.diverFlowerValues = null;
						}
						flag = true;
					}
					catch (Exception obj3)
					{
						Plugin.Log("Exception from ReviveUpdate (Revival):", obj3);
					}
				}
			}
			if (!del & flag)
			{
				df.Destroy();
				kf.Destroy();
				del = true;
			}
		}
		catch (Exception obj4)
		{
			Plugin.Log("Exception from ReviveUpdate (General):", obj4);
		}
	}

	public static SlugcatStats.Name Revivee()
	{
		string[] unrecognizedAttributes = df.abstractPhysicalObject.unrecognizedAttributes;
		if (unrecognizedAttributes.IndexOf(":Diver") != -1)
		{
			return SlupRegister.Diver;
		}
		if (unrecognizedAttributes.IndexOf(":Pyro") != -1)
		{
			return SlupRegister.Pyro;
		}
		if (unrecognizedAttributes.IndexOf(":Morti") != -1)
		{
			return SlupRegister.Morti;
		}
		return null;
	}
}
