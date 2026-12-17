using System;
using System.Collections.Generic;
using MoreSlugcats;
using ReclaimingEntropy.Critobs;
using ReclaimingEntropy.Extensions;
using ReclaimingEntropy.SpecialSlup.CWTs;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public class MortiCraft
{
	public class PhyObjWithBool(PhysicalObject pobj, bool bol = false)
    {
		public PhysicalObject obj = pobj;

		public bool spec = bol;
    }

    private class ObjResultsNew
	{
		public List<AbstractPhysicalObject.AbstractObjectType> objlist = new();

		public List<int> objspecial = new();

		public List<CreatureTemplate.Type> critlist = new();

		public static Dictionary<Type, AbstractPhysicalObject.AbstractObjectType[]> dict = new()
        {
			{
				typeof(Fly),
				new AbstractPhysicalObject.AbstractObjectType[1] { AbstractPhysicalObject.AbstractObjectType.Rock }
			},
			{
				typeof(TubeWorm),
				new AbstractPhysicalObject.AbstractObjectType[1] { DLCSharedEnums.AbstractObjectType.GooieDuck }
			},
			{
				typeof(DropBug),
				new AbstractPhysicalObject.AbstractObjectType[2]
				{
					AbstractPhysicalObject.AbstractObjectType.Spear,
					AbstractPhysicalObject.AbstractObjectType.SporePlant
				}
			},
			{
				typeof(Snail),
				new AbstractPhysicalObject.AbstractObjectType[1] { AbstractPhysicalObject.AbstractObjectType.ScavengerBomb }
			},
			{
				typeof(Hazer),
				new AbstractPhysicalObject.AbstractObjectType[1] { AbstractPhysicalObject.AbstractObjectType.FlareBomb }
			},
			{
				typeof(VultureGrub),
				new AbstractPhysicalObject.AbstractObjectType[1] { DLCSharedEnums.AbstractObjectType.DandelionPeach }
			},
			{
				typeof(MirosBird),
				new AbstractPhysicalObject.AbstractObjectType[2]
				{
					AbstractPhysicalObject.AbstractObjectType.FlareBomb,
					DLCSharedEnums.AbstractObjectType.SingularityBomb
				}
			},
			{
				typeof(Deer),
				new AbstractPhysicalObject.AbstractObjectType[4]
				{
					AbstractPhysicalObject.AbstractObjectType.VultureMask,
					AbstractPhysicalObject.AbstractObjectType.DataPearl,
					AbstractPhysicalObject.AbstractObjectType.DataPearl,
					AbstractPhysicalObject.AbstractObjectType.Spear
				}
			},
			{
				typeof(BigEel),
				new AbstractPhysicalObject.AbstractObjectType[2]
				{
					MoreSlugcatsEnums.AbstractObjectType.MoonCloak,
					MoreSlugcatsEnums.AbstractObjectType.EnergyCell
				}
			},
			{
				typeof(TempleGuard),
				new AbstractPhysicalObject.AbstractObjectType[2]
				{
					AbstractPhysicalObject.AbstractObjectType.KarmaFlower,
					MoreSlugcatsEnums.AbstractObjectType.JokeRifle
				}
			},
			{
				typeof(Vulture),
				new AbstractPhysicalObject.AbstractObjectType[1] { AbstractPhysicalObject.AbstractObjectType.ScavengerBomb }
			}
		};

		private void PickAnObject(AbstractPhysicalObject.AbstractObjectType a1, AbstractPhysicalObject.AbstractObjectType a2, AbstractPhysicalObject.AbstractObjectType a3 = null)
		{
			switch (UnityEngine.Random.Range(1, (a3 == null) ? 3 : 4))
			{
			case 1:
				AddObjToList(a1);
				return;
			case 2:
				AddObjToList(a2);
				return;
			}
			if (a3 != null)
			{
				AddObjToList(a3);
			}
		}

		private void AddObjToList(AbstractPhysicalObject.AbstractObjectType type, string special = null)
		{
			objlist.Add(type);
			int item = 0;
			if (special != null)
			{
				if (special == "expl")
				{
					item = 1;
				}
				if (special == "elec")
				{
					item = 2;
				}
				if (special == "fire")
				{
					item = 3;
				}
				if (special == "hunter")
				{
					item = 4;
				}
				if (special == "inspect")
				{
					item = 5;
				}
			}
			objspecial.Add(item);
		}

		public void CraftResults(Creature crit)
		{
			if (dict.ContainsKey(crit.GetType()))
			{
				AbstractPhysicalObject.AbstractObjectType[] array = dict[crit.GetType()];
				for (int i = 0; i < array.Length; i++)
				{
					AddObjToList(array[i]);
				}
			}
			if (crit is not Lizard)
			{
				if (crit is not Centipede)
				{
					if (crit is not BigSpider)
					{
						if (crit is not Cicada)
						{
							if (crit is not JetFish)
							{
								if (crit is not Player)
								{
									if (crit is not LanternMouse)
									{
										if (crit is not EggBug)
										{
											if (crit is not NeedleWorm)
											{
												if (crit is not Scavenger)
												{
													if (crit is not Vulture)
													{
														if (crit is not Yeek)
														{
															if (crit is DaddyLongLegs)
															{
																if (crit.Template.type == CreatureTemplate.Type.BrotherLongLegs)
																{
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.SSOracleSwarmer);
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.ScavengerBomb);
																}
																if (crit.Template.type == CreatureTemplate.Type.DaddyLongLegs)
																{
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.SSOracleSwarmer);
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.ScavengerBomb);
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.OverseerCarcass, "inspect");
																}
																if (crit.Template.type == DLCSharedEnums.CreatureTemplateType.TerrorLongLegs)
																{
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.OverseerCarcass, "inspect");
																	AddObjToList(DLCSharedEnums.AbstractObjectType.SingularityBomb);
																}
																if (crit.Template.type == MoreSlugcatsEnums.CreatureTemplateType.HunterDaddy)
																{
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.KarmaFlower);
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.NSHSwarmer);
																	AddObjToList(AbstractPhysicalObject.AbstractObjectType.DataPearl, "hunter");
																}
															}
														}
														else
														{
															critlist.Add(CreatureTemplate.Type.TubeWorm);
														}
													}
													else
													{
														critlist.Add(CreatureTemplate.Type.VultureGrub);
														if ((crit as Vulture).IsKing)
														{
															AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear, "fire");
														}
														if ((crit as Vulture).IsMiros)
														{
															AddObjToList(DLCSharedEnums.AbstractObjectType.SingularityBomb, "expl");
														}
													}
												}
												else
												{
													if (!(crit as Scavenger).Elite && (crit as Scavenger).King)
													{
														AddObjToList(AbstractPhysicalObject.AbstractObjectType.DataPearl);
													}
													if ((crit as Scavenger).Elite)
													{
														AddObjToList(AbstractPhysicalObject.AbstractObjectType.OverseerCarcass);
													}
													if ((crit as Scavenger).King)
													{
														AddObjToList(AbstractPhysicalObject.AbstractObjectType.KarmaFlower);
														AddObjToList(AbstractPhysicalObject.AbstractObjectType.DataPearl);
														AddObjToList(AbstractPhysicalObject.AbstractObjectType.DataPearl);
														AddObjToList(AbstractPhysicalObject.AbstractObjectType.DataPearl);
													}
												}
											}
											else
											{
												AddObjToList(DLCSharedEnums.AbstractObjectType.LillyPuck);
												if (!(crit as NeedleWorm).small)
												{
													AddObjToList(AbstractPhysicalObject.AbstractObjectType.NeedleEgg);
												}
											}
										}
										else
										{
											PickAnObject(AbstractPhysicalObject.AbstractObjectType.DataPearl, AbstractPhysicalObject.AbstractObjectType.SporePlant);
											if ((crit as EggBug).FireBug)
											{
												AddObjToList(AbstractPhysicalObject.AbstractObjectType.KarmaFlower);
											}
										}
									}
									else
									{
										PickAnObject(AbstractPhysicalObject.AbstractObjectType.Lantern, DLCSharedEnums.AbstractObjectType.LillyPuck, AbstractPhysicalObject.AbstractObjectType.SlimeMold);
									}
								}
								else if (UnityEngine.Random.Range(1, 4) == 1)
								{
									critlist.Add(CreatureTemplate.Type.Fly);
								}
								else
								{
									PickAnObject(AbstractPhysicalObject.AbstractObjectType.KarmaFlower, AbstractPhysicalObject.AbstractObjectType.DataPearl);
								}
							}
							else
							{
								AddObjToList(AbstractPhysicalObject.AbstractObjectType.BubbleGrass);
								PickAnObject(AbstractPhysicalObject.AbstractObjectType.Mushroom, DLCSharedEnums.AbstractObjectType.LillyPuck);
							}
						}
						else
						{
							PickAnObject(AbstractPhysicalObject.AbstractObjectType.FlyLure, AbstractPhysicalObject.AbstractObjectType.PuffBall);
						}
					}
					else
					{
						if (!(crit as BigSpider).mother && !(crit as BigSpider).spitter)
						{
							AddObjToList(AbstractPhysicalObject.AbstractObjectType.PuffBall);
						}
						if ((crit as BigSpider).spitter)
						{
							PickAnObject(AbstractPhysicalObject.AbstractObjectType.SporePlant, AbstractPhysicalObject.AbstractObjectType.PuffBall);
						}
						if ((crit as BigSpider).mother)
						{
							AddObjToList(AbstractPhysicalObject.AbstractObjectType.SporePlant);
							AddObjToList(AbstractPhysicalObject.AbstractObjectType.PuffBall);
						}
					}
				}
				else if ((crit as Centipede).Small)
				{
					PickAnObject(AbstractPhysicalObject.AbstractObjectType.FlyLure, AbstractPhysicalObject.AbstractObjectType.FirecrackerPlant);
				}
				else if ((crit as Centipede).Red)
				{
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear, "elec");
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.ScavengerBomb);
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.ScavengerBomb);
				}
				else if ((crit as Centipede).Centiwing)
				{
					PickAnObject(AbstractPhysicalObject.AbstractObjectType.Mushroom, AbstractPhysicalObject.AbstractObjectType.JellyFish, AbstractPhysicalObject.AbstractObjectType.ScavengerBomb);
				}
				else if ((crit as Centipede).AquaCenti)
				{
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear, "elec");
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.BubbleGrass);
				}
				else
				{
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.ScavengerBomb);
				}
				return;
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.PinkLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.GreenLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.BlueLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Rock);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.YellowLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Lantern);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.BlackLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.FlareBomb);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.WhiteLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				if (UnityEngine.Random.Range(1, 3) == 1)
				{
					critlist.Add(CreatureTemplate.Type.Hazer);
				}
				else
				{
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.Mushroom);
				}
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.CyanLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				if (UnityEngine.Random.Range(1, 3) == 1)
				{
					critlist.Add(DLCSharedEnums.CreatureTemplateType.Yeek);
				}
				else
				{
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.Mushroom);
				}
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.RedLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear, "expl");
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear, "expl");
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplate.Type.Salamander)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.BubbleGrass);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == DLCSharedEnums.CreatureTemplateType.SpitLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				if (UnityEngine.Random.Range(1, 3) == 1)
				{
					critlist.Add(DLCSharedEnums.CreatureTemplateType.Yeek);
				}
				else
				{
					AddObjToList(AbstractPhysicalObject.AbstractObjectType.FlyLure);
				}
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == DLCSharedEnums.CreatureTemplateType.ZoopLizard)
			{
				critlist.Add(CreatureTemplate.Type.TubeWorm);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == MoreSlugcatsEnums.CreatureTemplateType.TrainLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear, "elec");
				AddObjToList(DLCSharedEnums.AbstractObjectType.SingularityBomb);
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == DLCSharedEnums.CreatureTemplateType.EelLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.Spear);
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.BubbleGrass);
				if (UnityEngine.Random.Range(1, 3) == 1)
				{
					critlist.Add(CreatureTemplate.Type.Hazer);
				}
				else
				{
					AddObjToList(DLCSharedEnums.AbstractObjectType.GooieDuck);
				}
			}
			if ((crit as Lizard).abstractCreature.creatureTemplate.type == CreatureTemplateType.SillyLizard)
			{
				AddObjToList(AbstractPhysicalObject.AbstractObjectType.DataPearl);
				critlist.Add(MoreSlugcatsEnums.CreatureTemplateType.SlugNPC);
			}
		}
	}

	private static List<Creature> NOMOREMASKSFORYOU = new();

	public static void EatAnim(Player self, int grasp)
	{
		try
		{
			if (self.grasps[grasp] == null || self.grasps[grasp].grabbed == null || self.grasps[grasp].grabbed is not Creature || self.grasps[grasp].grabbed.firstChunk == null)
			{
				return;
			}
			_ = self.grasps[grasp].grabbed.firstChunk.pos;
			_ = self.grasps[grasp].grabbed.firstChunk.mass;
			if (self.GetVal().count <= 20)
			{
				return;
			}
			self.swallowAndRegurgitateCounter = 0;
			PhysicalObject grabbed = self.grasps[grasp].grabbed;
			if (self.graphicsModule != null && self.graphicsModule is PlayerGraphics)
			{
				(self.graphicsModule as PlayerGraphics).LookAtObject(grabbed);
				if (self.GetVal().count > 35)
				{
					(self.graphicsModule as PlayerGraphics).BiteStruggle(grasp);
				}
			}
			self.standing = false;
			self.Blink(5);
			if (self.GetVal().count % 5 == 0)
			{
				self.GetVal().secondCount++;
				Vector2 vector = Custom.RNV() * 3f;
				self.mainBodyChunk.pos += vector;
				self.mainBodyChunk.vel += vector;
				if (self.GetVal().secondCount > 9 && self.GetVal().count > 40)
				{
					CraftEnd(self, grasp);
				}
			}
			if (self == null || !(self.grasps[grasp]?.grabbed?.firstChunk?.pos).HasValue || self == null)
			{
				return;
			}
			Creature.Grasp obj = self.grasps[grasp];
			if (obj == null)
			{
				return;
			}
			PhysicalObject grabbed2 = obj.grabbed;
			if (grabbed2 == null)
			{
				return;
			}
			BodyChunk firstChunk = grabbed2.firstChunk;
			if (firstChunk == null)
			{
				return;
			}
			Vector2 p = self.grasps[grasp].grabbed.firstChunk.pos * self.grasps[grasp].grabbed.firstChunk.mass;
			float num = self.grasps[grasp].grabbedChunk.mass;
			for (int i = 0; i < self.grasps[grasp].grabbed.bodyChunkConnections.Length; i++)
			{
				if (self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk1 == self.grasps[grasp].grabbedChunk)
				{
					p += self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk2.pos * self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk2.mass;
					num += self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk2.mass;
				}
				else if (self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk2 == self.grasps[grasp].grabbedChunk)
				{
					p += self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk1.pos * self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk1.mass;
					num += self.grasps[grasp].grabbed.bodyChunkConnections[i].chunk1.mass;
				}
			}
			p /= num;
			self.mainBodyChunk.vel += Custom.DirVec(self.mainBodyChunk.pos, p) * 0.5f;
			self.bodyChunks[1].vel -= Custom.DirVec(self.mainBodyChunk.pos, p) * 0.6f;
		}
		catch (Exception obj2)
		{
			Plugin.Log("Exception from eatanim: ", obj2);
		}
	}

	private static void CraftEnd(Player self, int grasp)
	{
		self.room.PlaySound(SoundID.Slugcat_Eat_Meat_B, self.mainBodyChunk);
		for (int i = 0; i < (self.grasps[grasp].grabbed as Creature).State.meatLeft; i++)
		{
			self.AddFood(1);
		}
		(self.grasps[grasp].grabbed as Creature).State.meatLeft = 0;
		SpawnInCraftResult(self.grasps[grasp].grabbed as Creature, self.room.ToWorldCoordinate(self.grasps[grasp].grabbed.firstChunk.pos));
	}

	public static PhyObjWithBool SpecialSpawning(string type, AbstractPhysicalObject abstrobj)
	{
		try
		{
			if (type == "JellyFish")
			{
				return new PhyObjWithBool(new JellyFish(abstrobj));
			}
			return null;
		}
		catch (Exception obj)
		{
			Plugin.Log("exception from specialspawning in morticraft: ", obj);
			return null;
		}
	}

	private static void SpawnInCraftResult(Creature crit, WorldCoordinate pos)
	{
		try
		{
			ObjResultsNew objResultsNew = new();
			objResultsNew.CraftResults(crit);
			for (int i = 0; i < objResultsNew.objlist.Count; i++)
			{
				AbstractPhysicalObject abstractPhysicalObject = crit.room.CreateNewObj(objResultsNew.objlist[i], pos, objResultsNew.objspecial[i]);
				if ((crit is Scavenger && ((crit as Scavenger).Elite || (crit as Scavenger).King) && !(crit as Scavenger).readyToReleaseMask) || (crit is Vulture && crit.State is Vulture.VultureState && (crit.State as Vulture.VultureState).mask) || (crit is Deer && !NOMOREMASKSFORYOU.Contains(crit)))
				{
					VultureMask.AbstractVultureMask abstractVultureMask = null;
					if (crit is Vulture)
					{
						abstractVultureMask = new VultureMask.AbstractVultureMask(crit.room.world, null, pos, crit.room.game.GetNewID(), crit.abstractCreature.ID.RandomSeed, crit is Vulture && (crit as Vulture).IsKing);
					}
					if (crit is Scavenger)
					{
						abstractVultureMask = new VultureMask.AbstractVultureMask(crit.room.world, null, pos, crit.room.game.GetNewID(), crit.abstractCreature.ID.RandomSeed, king: false, (crit as Scavenger).King, (crit.graphicsModule as ScavengerGraphics).maskGfx.overrideSprite);
					}
					if (crit is Deer)
					{
						abstractVultureMask = new VultureMask.AbstractVultureMask(crit.room.world, null, crit.room.GetWorldCoordinate(crit.firstChunk.pos), crit.room.game.GetNewID(), crit.abstractCreature.ID.RandomSeed, king: false);
					}
					crit.abstractCreature.Room.AddEntity(abstractVultureMask);
					abstractVultureMask.RealizeInRoom();
					if (crit is Vulture)
					{
						(crit.State as Vulture.VultureState).mask = false;
					}
					if (crit is Scavenger)
					{
						(crit as Scavenger).readyToReleaseMask = true;
					}
					NOMOREMASKSFORYOU.Add(crit);
				}
				PhyObjWithBool phyObjWithBool = SpecialSpawning(abstractPhysicalObject.type.ToString(), abstractPhysicalObject);
				if (phyObjWithBool != null && phyObjWithBool.obj != null)
				{
					if (phyObjWithBool.obj is OverseerCarcass && phyObjWithBool.spec)
					{
						crit.room.AddObject(phyObjWithBool.obj);
					}
					if (phyObjWithBool.obj is OverseerCarcass && phyObjWithBool.spec)
					{
						(phyObjWithBool.obj as OverseerCarcass).AbstrCarcass.InspectorMode = true;
					}
				}
				else
				{
					if (!(abstractPhysicalObject.type != AbstractPhysicalObject.AbstractObjectType.VultureMask))
					{
						continue;
					}
					if (abstractPhysicalObject.type == MoreSlugcatsEnums.AbstractObjectType.MoonCloak)
					{
						AbstractConsumable abstractConsumable = new(crit.room.game.world, MoreSlugcatsEnums.AbstractObjectType.MoonCloak, null, crit.room.GetWorldCoordinate(crit.mainBodyChunk.pos), crit.room.game.GetNewID(), -1, -1, null);
						crit.room.abstractRoom.AddEntity(abstractConsumable);
						abstractConsumable.pos = pos;
						abstractConsumable.RealizeInRoom();
						(abstractConsumable.realizedObject as MoonCloak).free = true;
						for (int j = 0; j < abstractConsumable.realizedObject.bodyChunks.Length; j++)
						{
							abstractConsumable.realizedObject.bodyChunks[j].HardSetPosition(crit.mainBodyChunk.pos);
						}
					}
					else
					{
						crit.abstractCreature.Room.AddEntity(abstractPhysicalObject);
						abstractPhysicalObject.RealizeInRoom();
					}
				}
			}
			for (int k = 0; k < objResultsNew.critlist.Count; k++)
			{
				AbstractCreature abstractCreature = new(crit.room.world, StaticWorld.GetCreatureTemplate(objResultsNew.critlist[k]), null, pos, crit.room.world.game.GetNewID());
				crit.abstractCreature.Room.AddEntity(abstractCreature);
				abstractCreature.RealizeInRoom();
			}
			if (NOMOREMASKSFORYOU.Contains(crit))
			{
				NOMOREMASKSFORYOU.Remove(crit);
			}
			crit.AllGraspsLetGoOfThisObject(evenNonExlusive: true);
			crit.Destroy();
		}
		catch (Exception arg)
		{
			Plugin.Log($"exception from craftresult {arg}");
		}
	}
}
