using System;
using System.Collections.Generic;
using System.Linq;
using MonoMod.RuntimeDetour;
using MoreSlugcats;
using ReclaimingEntropy.MouseStuff;
using ReclaimingEntropy.REDebug;
using ReclaimingEntropy.SpecialSlup.CWTs;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public class SlupAbilities : UpdatableAndDeletable
{
	private class DiverAbilities
	{
		public static List<Player.AnimationIndex> betterMovesAnimList = new()
        {
			Player.AnimationIndex.Roll,
			Player.AnimationIndex.BellySlide,
			Player.AnimationIndex.Flip,
			Player.AnimationIndex.RocketJump
		};

		public static void WaterNutUpdate(On.WaterNut.orig_Update orig, WaterNut self, bool eu)
		{
			orig(self, eu);
			try
			{
				for (int i = 0; i < self.grabbedBy.Count; i++)
				{
					if (self.grabbedBy[i].grabber is Player && (self.grabbedBy[i].grabber as Player).slugcatStats.name == SlupRegister.Diver)
					{
						if (self.swellCounter > 0)
						{
							self.swellCounter--;
						}
						else
						{
							self.Swell();
						}
						break;
					}
				}
			}
			catch (Exception arg)
			{
				Plugin.Log($"Exception from WaterNutUpdate: {arg}");
			}
		}

		public static void AerobicIncrease(On.Player.orig_AerobicIncrease orig, Player self, float f)
		{
			if (self.slugcatStats.name != SlupRegister.Diver)
			{
				orig(self, f);
			}
		}

		public static void WallJump(On.Player.orig_WallJump orig, Player self, int dir)
		{
			orig(self, dir);
			if (self.slugcatStats.name == SlupRegister.Diver)
			{
				self.bodyChunks[0].vel.y = 23.5f;
				self.bodyChunks[0].vel.x = 8.5f;
			}
		}

		public static void Jump(On.Player.orig_Jump orig, Player self)
		{
			orig(self);
			if (self.slugcatStats.name == SlupRegister.Diver)
			{
				self.jumpBoost *= 1.3f;
			}
		}

		public static void BetterAnim(Player self)
		{
			int num = 3;
			float num2 = num - (num + num);
			bool flag = self.animation == Player.AnimationIndex.Flip;
			bool flag2 = self.animation == Player.AnimationIndex.RocketJump;
			if (flag)
			{
				self.bodyChunks[0].vel.y = 10 + num;
				return;
			}
			if (flag2)
			{
				self.bodyChunks[0].vel.y = 6 + num;
			}
			if (self.input[0].x == 1)
			{
				if (flag2)
				{
					self.bodyChunks[0].vel.x = 5 + num;
					return;
				}
				self.bodyChunks[0].vel.x = self.input[0].x + num + 3;
				if (self.animation == Player.AnimationIndex.BellySlide)
				{
					self.bodyChunks[0].vel.x = self.input[0].x + num + 4;
				}
			}
			else
			{
				if (self.input[0].x != -1)
				{
					return;
				}
				if (flag2)
				{
					self.bodyChunks[0].vel.x = -5f + num2;
					return;
				}
				self.bodyChunks[0].vel.x = (float)self.input[0].x + num2 + -3f;
				if (self.animation == Player.AnimationIndex.BellySlide)
				{
					self.bodyChunks[0].vel.x = (float)self.input[0].x + num2 + -4f;
				}
			}
		}
	}

	private class PyroAbilities
	{
		public static bool CanIPickThisUp(On.Player.orig_CanIPickThisUp orig, Player self, PhysicalObject obj)
		{
			if (obj is Spear && (obj as Spear).bugSpear && obj.grabbedBy.Count > 0)
			{
				foreach (Creature.Grasp item in obj.grabbedBy)
				{
					if (item.grabber is Player && (item.grabber as Player).slugcatStats.name == SlupRegister.Pyro)
					{
						return false;
					}
				}
			}
			return orig(self, obj);
		}

		public static void ReleaseGrasp(On.Creature.orig_ReleaseGrasp orig, Creature self, int grasp)
		{
			if (self != null && self is Player && (self as Player).slugcatStats.name == SlupRegister.Pyro && self.grasps.Length >= grasp && self.grasps[grasp]?.grabbed != null)
			{
				self.grasps[grasp].grabbed.SpearReleased();
			}
			orig(self, grasp);
		}

		public static void PyroGrabUpdate(On.Player.orig_GrabUpdate orig, Player self, bool eu)
		{
			orig(self, eu);
			try
			{
				if (!(self.slugcatStats.name == SlupRegister.Pyro))
				{
					return;
				}
				var enumerable = self.grasps.Where(g => g != null && g.grabbed != null && g.grabbed.abstractPhysicalObject != null && g.grabbed.abstractPhysicalObject.type == AbstractPhysicalObject.AbstractObjectType.Spear && !((Spear)g.grabbed).bugSpear).Select((g, i) => new
				{
					grabbed = g.grabbed,
					index = i
				});
				if (enumerable != null && enumerable.Any() && enumerable.First() != null)
				{
					_ = enumerable.First().index;
					if (enumerable.First().grabbed != null)
					{
						turnCounter++;
						goto IL_00ce;
					}
				}
				turnCounter = 0;
				goto IL_00ce;
				IL_00ce:
				if (turnCounter >= 120)
				{
					turnCounter = 0;
					PhysicalObject grabbed = enumerable.First().grabbed;
					AbstractSpear abstractSpear = new(hue: Mathf.Lerp(0f, 1f / 12f, UnityEngine.Random.value) + 0.5f, world: self.room.world, realizedObject: null, pos: grabbed.grabbedBy[0].grabber.abstractCreature.pos, ID: self.room.game.GetNewID(), explosive: false);
					grabbed.abstractPhysicalObject.realizedObject.RemoveFromRoom();
					grabbed.abstractPhysicalObject.Room.RemoveEntity(grabbed.abstractPhysicalObject);
					self.ReleaseGrasp(enumerable.First().index);
					self.room.PlaySound(MoreSlugcatsEnums.MSCSoundID.Throw_FireSpear, self.mainBodyChunk, loop: false, 0.4f, 1.3f);
					self.room.abstractRoom.AddEntity(abstractSpear);
					abstractSpear.RealizeInRoom();
					if (self.FreeHand() != -1)
					{
						self.SlugcatGrab(abstractSpear.realizedObject, self.FreeHand());
					}
				}
			}
			catch (Exception obj)
			{
				Plugin.Log("Exception from MortiGrabUpdate: ", obj);
			}
		}
	}

	private class MortiAbilities
	{
		public static void CraftCheck(Player self)
		{
			if (self.slugcatStats.name == SlupRegister.Morti || (DebugManager.dP != null && self.slugcatStats.name == REnums.Matri))
			{
				if ((self.slugcatStats.name == SlupRegister.Morti || DebugManager.dP.enableMatriCraft) && self.GetVal() == null)
				{
					MortiCraftValues.MCValues.Add(self, new MortiCraftValues.MCV());
				}
				if (self.slugcatStats.name == REnums.Matri && !DebugManager.dP.enableMatriCraft && self.GetVal() != null)
				{
					MortiCraftValues.MCValues.Remove(self);
				}
			}
		}

		public static void MortiGrabUpdate(On.Player.orig_GrabUpdate orig, Player self, bool eu)
		{
			orig(self, eu);
			int num = 0;
			if (ModManager.MMF && (self.grasps[0] == null || self.grasps[0].grabbed is not Creature) && self.grasps[1] != null && self.grasps[1].grabbed is Creature)
			{
				num = 1;
			}
			if (self.grasps[num] != null && self.grasps[num].grabbed != null && self.grasps[num].grabbed is Creature && (self.grasps[num].grabbed as Creature).dead && MortiCraftValues.MCValues.TryGetValue(self, out var value) && self.input[0].pckp)
			{
				value.count++;
				MortiCraft.EatAnim(self, num);
			}
			if (!self.input[0].pckp && self.GetVal() != null)
			{
				self.GetVal().count = 0;
				self.GetVal().secondCount = 0;
			}
		}
	}

	public delegate bool orig_CanSeeVoidSpawn(SaveState self);
	public delegate bool hook_CanSeeVoidSpawn(orig_CanSeeVoidSpawn orig, SaveState self);
	private class MatriAbilities
	{
		public static Hook voidSpawnHook = new(typeof(SaveState).GetProperty("CanSeeVoidSpawn").GetGetMethod(), (hook_CanSeeVoidSpawn)((orig, self) =>
		{
			bool flag = orig(self);
			if (!flag && self.saveStateNumber == REnums.Matri)
			{
				flag = true;
			}
			return flag;
		}));

		public static void GrabObject(On.Player.orig_SlugcatGrab orig, Player self, PhysicalObject obj, int graspUsed)
		{
			bool flag = false;
			if (self.slugcatStats.name == REnums.Matri && obj is Spear && (obj as Spear).bugSpear && obj.WasJustReleased())
			{
				flag = true;
			}
			if (flag && self.FoodInStomach >= 1)
			{
				orig(self, obj, graspUsed);
				self.SubtractFood(1);
			}
			else if (!flag)
			{
				orig(self, obj, graspUsed);
			}
		}

		public static Player.ObjectGrabability Grabability(On.Player.orig_Grabability orig, Player self, PhysicalObject obj)
		{
			try
			{
				if (self.slugcatStats.name == REnums.Matri && obj != self)
				{
					if (obj is Weapon && obj is Spear)
					{
						return Player.ObjectGrabability.BigOneHand;
					}
					if (obj is Player && (obj as Player).abstractCreature.creatureTemplate.type == MoreSlugcatsEnums.CreatureTemplateType.SlugNPC)
					{
						return Player.ObjectGrabability.BigOneHand;
					}
				}
			}
			catch (Exception arg)
			{
				Plugin.Log($"Exception from Grabability: {arg}");
			}
			return orig(self, obj);
		}

		public static bool CanPickUp(On.Player.orig_CanIPickThisUp orig, Player self, PhysicalObject obj)
		{
			bool flag = orig(self, obj);
			try
			{
				if (self.slugcatStats.name == REnums.Matri && obj is Spear && (obj as Spear).stuckInWall.HasValue && !flag)
				{
					if (self.grasps.Where(g => g?.grabbed == obj).Count() != 0 || self.spearOnBack.spear == obj)
					{
						return false;
					}
					if (!self.spearOnBack.HasASpear && !self.slugOnBack.HasASlug)
					{
						return true;
					}
					return self.grasps.Where(c => c?.grabbed is Spear).Count() == 0;
				}
			}
			catch (Exception obj2)
			{
				Plugin.Log("CanPickUp exception: ", obj2);
			}
			return flag;
		}
	}

	private static string lastAnim;

	private static string currentAnim;

	public static WorldCoordinate? diverFlowerValues;

	public static WorldCoordinate? pyroFlowerValues;

	public static WorldCoordinate? mortiFlowerValues;

	private static int turnCounter;

	public static PupClickableHandler clickableHandler = null;

	public static List<UpdatableAndDeletable> RevivesInProg = new();

	public static void OnEnable()
	{
		On.Player.ctor += Pup_ctor;
		On.Player.Update += Update;
		On.Player.Jump += DiverAbilities.Jump;
		On.Player.WallJump += DiverAbilities.WallJump;
		On.WaterNut.Update += DiverAbilities.WaterNutUpdate;
		On.Player.AerobicIncrease += DiverAbilities.AerobicIncrease;
		On.Player.GrabUpdate += PyroAbilities.PyroGrabUpdate;
		On.Creature.ReleaseGrasp += PyroAbilities.ReleaseGrasp;
		On.Player.CanIPickThisUp += PyroAbilities.CanIPickThisUp;
		On.Player.GrabUpdate += MortiAbilities.MortiGrabUpdate;
		On.Player.CanIPickThisUp += MatriAbilities.CanPickUp;
		On.Player.Grabability += MatriAbilities.Grabability;
		On.Player.SlugcatGrab += MatriAbilities.GrabObject;
		ExtEnum<SlugcatStats.Name>.values.AddEntry(SlupRegister.Diver.value);
		ExtEnum<SlugcatStats.Name>.values.AddEntry(SlupRegister.Pyro.value);
		ExtEnum<SlugcatStats.Name>.values.AddEntry(SlupRegister.Morti.value);
	}

	private static void Update(On.Player.orig_Update orig, Player self, bool eu)
	{
		orig(self, eu);
		try
		{
			if (self == null || (!(self.slugcatStats.name == REnums.Matri) && !self.IsRESpup()))
			{
				return;
			}
			MortiAbilities.CraftCheck(self);
			if (self.dead && self.slugcatStats.name != REnums.Matri)
			{
				if (!CorpseMeltCWT.corpseMeltCWT.TryGetValue(self, out var _))
				{
					CorpseMeltCWT.corpseMeltCWT.Add(self, new CorpseMeltCWT.BurnCount());
				}
				else
				{
					self.BurnUpdate();
				}
			}
			try
			{
				if (self.slugcatStats.name == REnums.Matri)
				{
					if (self.wantToJump == 0 && self.input[0].spec && !self.input[1].spec && !DiverControl.usedD.ContainsKey(self) && DiverControl.DD.Count > 0 && DiverControl.currentSetTo != DiverControl.DD[DiverControl.DD.Count - 1].abstractCreature && DiverControl.delaytime <= 0)
					{
						DiverControl.delaytime = 30;
						DiverControl.usedD.Add(self, DiverControl.DD[DiverControl.DD.Count - 1]);
						DiverControl.Startup(self);
					}
					Dash.Update();
					if (self.input[1].pckp && self.input[1].jmp && !Dash.inProg.Contains(self))
					{
						Dash.inProg.Add(self);
						Dash.DashManager(self);
					}
				}
			}
			catch (Exception obj)
			{
				Plugin.Log("Exception from Update (Matri??):", obj);
			}
			try
			{
				if (self.slugcatStats.name == SlupRegister.Diver)
				{
					self.airInLungs = 1f;
					if (!DiverControl.DD.Contains(self))
					{
						DiverControl.DD.Add(self);
					}
					if (DiverControl.DD.Contains(self) && (self.dead || self == null || DiverControl.usedD.ContainsValue(self)))
					{
						DiverControl.DD.Remove(self);
					}
					if (DiverControl.usedD.ContainsValue(self))
					{
						Player matri = DiverControl.usedD.FirstOrDefault(x => x.Value == self).Key;
						if (matri != null && RWInput.PlayerInput(matri.playerState.playerNumber).spec && DiverControl.delaytime <= 0)
						{
							DiverControl.delaytime = 30;
							DiverControl.Startup(matri);
						}
					}
					try
					{
						if (DiverAbilities.betterMovesAnimList.Contains(self.animation))
						{
							currentAnim = Convert.ToString(self.animation);
							if (lastAnim != currentAnim)
							{
								DiverAbilities.BetterAnim(self);
								lastAnim = currentAnim;
							}
						}
						else
						{
							lastAnim = Player.AnimationIndex.None.ToString();
						}
					}
					catch (Exception obj2)
					{
						Plugin.Log("Exception from Update (Diver, BetterMovesCheck):", obj2);
					}
					try
					{
						LightSourceCWT.diverLightCWT.TryGetValue(self, out var value2);
						if (value2 != null && value2.light != null)
						{
							if (self.room == null || self.room.shelterDoor == null || !self.room.shelterDoor.IsClosing)
							{
								LightSource light = value2.light;
								LightSourceCWT.RemoveLightSourceOnRoomChange(self, value2);
								light.setPos = self.mainBodyChunk.pos;
								if (self.dead && !value2.inDeadState)
								{
									self.DeadBehav(value2);
								}
								if (!self.dead && value2.inDeadState)
								{
									self.ReviveBehav(value2);
								}
							}
							else
							{
								self.RemoveLight(fadeOut: true);
							}
						}
						else if (self.room.shelterDoor == null || !self.room.shelterDoor.IsClosing)
						{
							self.AddLight();
						}
					}
					catch (Exception obj3)
					{
						Plugin.Log("Exception from Update (Diver, LightSource):", obj3);
					}
				}
			}
			catch (Exception obj4)
			{
				Plugin.Log("Exception from Update (Diver):", obj4);
			}
			try
			{
				if (self.slugcatStats.name == SlupRegister.Pyro)
				{
					if (!Dash.PD.ContainsKey(self.abstractCreature) && self.FoodInStomach > 0)
					{
						Dash.PD.Add(self.abstractCreature, self.FoodInStomach);
					}
					if (Dash.PD.ContainsKey(self.abstractCreature) && (self.dead || self.FoodInStomach <= 0 || self == null))
					{
						Dash.PD.Remove(self.abstractCreature);
					}
					if (Dash.PD.ContainsKey(self.abstractCreature))
					{
						int? num = Dash.PD?[self.abstractCreature];
						if (self.FoodInStomach != num)
						{
							Dash.PD.Remove(self.abstractCreature);
						}
					}
				}
			}
			catch (Exception obj5)
			{
				Plugin.Log("Exception from Update (Pyro):", obj5);
			}
			try
			{
				if (self.slugcatStats.name == SlupRegister.Morti)
				{
				}
			}
			catch (Exception obj6)
			{
				Plugin.Log("Exception from Update (Morti):", obj6);
			}
		}
		catch (Exception obj7)
		{
			Plugin.Log("Exception from Update (self related):", obj7);
		}
	}

	private static void Pup_ctor(On.Player.orig_ctor orig, Player self, AbstractCreature abstractCreature, World world)
	{
		orig(self, abstractCreature, world);
		try
		{
			AbstrCreatureExtensions.PupAbstract pupAbstract = abstractCreature.TryGetPupAbstr();
			if (pupAbstract != null && pupAbstract.Variant != null)
			{
				self.slugcatStats.name = pupAbstract.Variant;
			}
			PlayerStateExtensions.PupNPCState pupNPCState = self.playerState.TryGetOrCreateNewPupState();
			if (pupNPCState != null && pupNPCState.SPup != null)
			{
				self.slugcatStats.name = pupNPCState.SPup;
			}
			Player.NPCStats npcStats = self.npcStats;
			SlugcatStats slugcatStats = self.slugcatStats;
			if (self.IsRESpup())
			{
				if (self.slugcatStats.name == SlupRegister.Morti)
				{
					SlupStats(self, dark: false, 0f, 95f, 6f, 36f, 1, 4);
				}
				if (self.slugcatStats.name == SlupRegister.Pyro)
				{
					Dash.PD.Clear();
					SlupStats(self, dark: true, 0f, 1f, 100f, 2f, 3, 6);
					self.slugcatStats.throwingSkill = 2;
				}
				if (self.slugcatStats.name == SlupRegister.Diver)
				{
					SlupStats(self, dark: true, 0.9f, 231f, 59f, 34f, 2, 3);
					slugcatStats.runspeedFac = 1.75f;
					slugcatStats.poleClimbSpeedFac = 1.8f;
					slugcatStats.corridorClimbSpeedFac = 1.6f;
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from PupCtor:", obj);
		}
	}

	private static void SlupStats(Player self, bool dark, float eyecolour, float h, float s, float l, int foodMin, int foodMax)
	{
		Player.NPCStats npcStats = self.npcStats;
		npcStats.Dark = dark;
		npcStats.EyeColor = eyecolour;
		npcStats.H = h / 360f;
		npcStats.S = s / 100f;
		if (dark)
		{
			npcStats.L = 1f - l / 100f;
		}
		else
		{
			npcStats.L = l / 100f;
		}
		self.slugcatStats.foodToHibernate = foodMin;
		self.slugcatStats.maxFood = foodMax;
	}
}
