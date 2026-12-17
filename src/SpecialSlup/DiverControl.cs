using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HUD;
using MonoMod.RuntimeDetour;
using MonoMod.RuntimeDetour.HookGen;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public static class DiverControl
{
	public delegate bool orig_Player_pBoolGet(Player self);
	public delegate bool hook_Player_pBoolGet(orig_Player_pBoolGet orig, Player self);

	public delegate Player.InputPackage orig_Player_pInputGet(Player self);
	public delegate Player.InputPackage hook_Player_pInputGet(orig_Player_pInputGet orig, Player self);

	public class DiverNullController : Player.NullController
	{
	}

	public static readonly List<Player> DD = new();

	public static readonly Dictionary<Player, Player> usedD = new();

	public static int delaytime;

	private static Player.PlayerController oldcontroller;

	public static AbstractCreature currentSetTo;

	private static bool flashInProg = false;

	private static readonly List<Hook> _hooks = new();

	public static void OnEnable()
	{
		On.RainWorldGame.Update += GameUpdate;
		On.Player.Die += DieCase;
		On.Player.Stun += StunCase;
		On.HUD.FoodMeter.MeterCircle.Draw += MC_Draw;
		On.HUD.FoodMeter.Update += FM_Update;
		On.HUD.FoodMeter.MeterCircle.Update += MC_Update;
		On.Player.Grabbed += GrabCase;
		On.HUD.HUD.Update += HUD_Update;
		On.Player.JollyInputUpdate += Player_JollyInputUpdate;
		HookEndpointManager.Add(typeof(Player).GetProperty("isNPC", BindingFlags.Instance | BindingFlags.Public).GetGetMethod(), (hook_Player_pBoolGet)Player_IsNPCDiverOverride);
        HookEndpointManager.Add(typeof(Player).GetProperty("MapInput", BindingFlags.Instance | BindingFlags.Public).GetGetMethod(), (hook_Player_pInputGet)Player_DiverMapInput);
        HookEndpointManager.Add(typeof(Player).GetProperty("RevealMap", BindingFlags.Instance | BindingFlags.Public).GetGetMethod(), (hook_Player_pBoolGet)Player_DiverRevealMap);
	}

	private static void Player_JollyInputUpdate(On.Player.orig_JollyInputUpdate orig, Player self)
	{
		if (self != null)
		{
			orig(self);
			if (self.slugcatStats.name == SlupRegister.Diver && currentSetTo != null && currentSetTo == self.abstractCreature)
			{
				self.standStillOnMapButton = true;
			}
		}
	}

	private static void HUD_Update(On.HUD.HUD.orig_Update orig, HUD.HUD self)
	{
		if (self == null)
		{
			return;
		}
		if (self.owner != null && self.owner is Player && (self.owner as Player).slugcatStats.name == SlupRegister.Diver && usedD.ContainsValue(self.owner as Player))
		{
			self.owner = usedD.First(i => i.Value == self.owner).Key;
		}
		orig(self);
	}

	public static bool Player_IsNPCDiverOverride(orig_Player_pBoolGet orig, Player self)
	{
		return self.controller is DiverNullController || ((currentSetTo == null || self.abstractCreature != currentSetTo) && orig(self));
	}

	public static bool Player_DiverRevealMap(orig_Player_pBoolGet orig, Player self)
	{
		if (self.controller is DiverNullController && usedD.TryGetValue(self, out var diver))
		{
			return diver.RevealMap;
		}
		return orig(self);
	}

	public static Player.InputPackage Player_DiverMapInput(orig_Player_pInputGet orig, Player self)
	{
		if (self.controller is DiverNullController && usedD.TryGetValue(self, out var diver))
		{
			return diver.MapInput;
		}
		return orig(self);
	}

	public static void Startup(Player key)
	{
		try
		{
			key.Blink(10);
			RoomCamera roomCamera = key.abstractCreature.world.game.cameras[0];
			usedD.TryGetValue(key, out var value);
			Player player = (key.controller is not DiverNullController) ? key : value;
			Player player2 = (key.controller is not DiverNullController) ? value : key;
			FixCamera(player2);
			player2.abstractCreature.controlled = true;
			player2.controller = oldcontroller;
			player.abstractCreature.controlled = false;
			oldcontroller = player.controller;
			if (roomCamera.hud != null)
			{
				roomCamera.hud.foodMeter.fade = 1.5f;
			}
			if (player == key)
			{
				player.controller = new DiverNullController();
			}
			if (player2 == key)
			{
				usedD.Remove(player2);
			}
			key.room?.PlaySound(SoundID.HUD_Food_Meter_Fill_Quarter_Plop);
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from DiverControl Startup: ", obj);
		}
	}

	public static bool CheckForDanger(Player key)
	{
		try
		{
			usedD.TryGetValue(key, out var _);
			RoomCamera roomCamera = key.abstractCreature.world.game.cameras[0];
			return key.room.abstractRoom.creatures.Any(crit =>
            {
				if (!Custom.DistLess(key.mainBodyChunk.pos, crit.realizedCreature.mainBodyChunk.pos, 100f))
				{
					return false;
				}
				if (crit.realizedCreature.dead || crit.realizedCreature.Stunned)
				{
					return false;
				}
				string text = crit.creatureTemplate.type.ToString().ToLower();
				return text.Contains("vulture") || text.Contains("eel") || text.Contains("lizard") || text.Contains("miros") || text.Contains("centi") || text.Contains("spider") || text.Contains("dropwig") || text.Contains("tentacle") || text.Contains("pole") || (text.Contains("scav") && key.room.world.game.session.creatureCommunities.LikeOfPlayer(crit.creatureTemplate.communityID, crit.world.RegionNumber, key.playerState.playerNumber) <= 0.1f);
			});
		}
		catch (Exception)
		{
			if (key.abstractCreature != null && key.abstractCreature.Room != null)
			{
				key.room.game.world.ActivateRoom(key.abstractCreature.Room);
			}
			return false;
		}
	}

	private static void FixCamera(Player setTo)
	{
		currentSetTo = setTo.abstractCreature;
		RoomCamera roomCamera = setTo.abstractCreature.world.game.cameras[0];
		if (setTo.room == null)
		{
			setTo.abstractCreature.Room.world.ActivateRoom(setTo.abstractCreature.Room);
		}
		if (setTo.room != null && roomCamera.room != null && roomCamera.room != setTo.room)
		{
			if (roomCamera.blizzardGraphics != null && setTo.room.blizzardGraphics == null)
			{
				roomCamera.blizzardGraphics.slatedForDeletetion = true;
			}
			roomCamera.ChangeRoom(setTo.room, 0);
			roomCamera.MoveCamera(setTo.room, 0);
		}
		roomCamera.followAbstractCreature = setTo.abstractCreature;
		setTo.abstractCreature.controlled = true;
		setTo.controller = oldcontroller;
	}

	public static void RESET(Player resetTo)
	{
		usedD.TryGetValue(resetTo, out var value);
		resetTo.abstractCreature.Room.RealizeRoom(resetTo.abstractCreature.Room.world, resetTo.abstractCreature.Room.world.game);
		value.abstractCreature.Room.RealizeRoom(value.abstractCreature.Room.world, value.abstractCreature.Room.world.game);
		FixCamera(resetTo);
		Startup(resetTo);
	}

	private static void FlashRed(HUD.FoodMeter.MeterCircle self, float tS, bool end)
	{
		self.meter.lineSprite.color = (end ? Color.white : Color.Lerp(Color.white, Color.red, 0.5f + 0.5f * Mathf.Sin(((float)self.meter.timeCounter + tS) / 30f * Mathf.PI * 2f)));
		self.circles[0].forceColor = (end ? Color.white : self.meter.lineSprite.color);
		self.circles[1].forceColor = (end ? Color.white : self.meter.lineSprite.color);
	}

	private static bool ChecksForFoodMeter(HUD.FoodMeter self, IOwnAHUD owner)
	{
		return !self.IsPupFoodMeter && owner is Player && usedD.ContainsKey(owner as Player) && (owner as Player).slugcatStats.name == REnums.Matri;
	}

	private static void CheckForEmpty()
	{
		if (DD.Count > 0)
		{
			int i;
			for (i = 0; i < DD.Count; i++)
			{
				if (DD[i] != null && DD[i].AI != null && DD[i].abstractCreature != null && !DD[i].dead)
				{
					continue;
				}
				if (usedD.ContainsValue(DD[i]))
				{
					RESET(usedD.FirstOrDefault(x => x.Value == DD[i]).Key);
				}
				DD.Remove(DD[i]);
			}
		}
		if (usedD.Values.Count == 0)
		{
			return;
		}
		List<Player> list = usedD.Values.ToList();
		int i2;
		for (i2 = 0; i2 < list.Count; i2++)
		{
			if (list[i2] != null && list[i2].abstractCreature != null && !list[i2].dead)
			{
				continue;
			}
			if (usedD.ContainsValue(list[i2]))
			{
				RESET(usedD.FirstOrDefault(x => x.Value == list[i2]).Key);
			}
			usedD.Remove(list[i2]);
		}
	}

	private static void MC_Update(On.HUD.FoodMeter.MeterCircle.orig_Update orig, HUD.FoodMeter.MeterCircle self)
	{
		orig(self);
		if (ChecksForFoodMeter(self.meter, self.meter.hud.owner) && CheckForDanger(self.meter.hud.owner as Player))
		{
			self.circles[0].visible = true;
			self.circles[1].visible = self.foodPlopped;
		}
	}

	private static void MC_Draw(On.HUD.FoodMeter.MeterCircle.orig_Draw orig, HUD.FoodMeter.MeterCircle self, float timeStacker)
	{
		orig(self, timeStacker);
		IOwnAHUD owner = self.meter.hud.owner;
		if (!ChecksForFoodMeter(self.meter, owner))
		{
			return;
		}
		if (CheckForDanger(owner as Player))
		{
			flashInProg = true;
			FlashRed(self, timeStacker, end: false);
		}
		else if (flashInProg)
		{
			for (int i = 0; i < (owner as Player).slugcatStats.maxFood; i++)
			{
				FlashRed(self.meter.circles[i], timeStacker, end: true);
			}
			flashInProg = false;
		}
	}

	private static void FM_Update(On.HUD.FoodMeter.orig_Update orig, HUD.FoodMeter self)
	{
		orig(self);
		if (ChecksForFoodMeter(self, self.hud.owner) && CheckForDanger(self.hud.owner as Player))
		{
			self.visibleCounter = 50;
		}
	}

	private static void GameUpdate(On.RainWorldGame.orig_Update orig, RainWorldGame self)
	{
		orig(self);
		if (delaytime > 0)
		{
			delaytime--;
		}
		CheckForEmpty();
	}

	private static void DieCase(On.Player.orig_Die orig, Player self)
	{
		orig(self);
		if (self.slugcatStats.name == REnums.Matri && usedD.ContainsKey(self))
		{
			RESET(self);
		}
		if (self.slugcatStats.name == SlupRegister.Diver && usedD.ContainsValue(self))
		{
			RESET(usedD.FirstOrDefault(x => x.Value == self).Key);
		}
	}

	private static void StunCase(On.Player.orig_Stun orig, Player self, int st)
	{
		orig(self, st);
		if (self.slugcatStats.name == REnums.Matri && usedD.ContainsKey(self) && st > 10)
		{
			usedD.TryGetValue(self, out var value);
			FixCamera(value);
		}
		if (self.slugcatStats.name == SlupRegister.Diver && usedD.ContainsValue(self) && st > 10)
		{
			RESET(usedD.FirstOrDefault(x => x.Value == self).Key);
		}
	}

	private static void GrabCase(On.Player.orig_Grabbed orig, Player self, Creature.Grasp grasp)
	{
		orig(self, grasp);
		if (self.slugcatStats.name == REnums.Matri && usedD.ContainsKey(self) && self.dangerGrasp != null)
		{
			RESET(self);
		}
		if (self.slugcatStats.name == SlupRegister.Diver && usedD.ContainsValue(self) && self.dangerGrasp != null)
		{
			RESET(usedD.FirstOrDefault(x => x.Value == self).Key);
		}
	}
}
