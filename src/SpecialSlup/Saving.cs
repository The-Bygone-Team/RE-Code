using System;
using System.Collections.Generic;
using System.Globalization;
using RWCustom;
using ReclaimingEntropy.Extensions;
using ReclaimingEntropy.SpecialSlup.CWTs;

namespace ReclaimingEntropy.SpecialSlup;

public class Saving
{
	private static bool dCheck = false;

	private static bool pCheck = false;

	private static bool mCheck = false;

	private static bool inShelter;

	private static bool[] existBools = new bool[3];

	private static List<AbstractCreature> reqWithPlayer = new();

	private static IntVector2?[] kFPos = new IntVector2?[3];

	private static Player[] sSpups = new Player[3];

	private static bool KFPosfull => kFPos[0].HasValue && kFPos[1].HasValue && kFPos[2].HasValue;

	private static bool SSpupsFull => sSpups[0] != null && sSpups[1] != null && sSpups[2] != null;

	public static void OnEnable()
	{
		On.MoreSlugcats.PlayerNPCState.LoadFromString += LoadString;
		On.MoreSlugcats.PlayerNPCState.ToString += ToString;
		On.RegionState.AdaptWorldToRegionState += RegionState_AdaptWorldToRegionState;
		On.PlayerProgression.MiscProgressionData.ToString += ProgToString;
		On.PlayerProgression.MiscProgressionData.FromString += ProgFromString;
		On.PlayerProgression.WipeSaveState += WipeSaveState;
		On.Player.Die += PupDie;
		On.UpdatableAndDeletable.Destroy += UpdatableAndDeletable_Destroy;
		On.RainWorldGame.RestartGame += RainWorldGame_RestartGame;
		On.Player.Update += Player_Update;
		On.Player.Destroy += Player_Destroy;
	}

	private static void SetOrRemoveSSpup(string name, Player crit, bool remove)
	{
		int num = ((!(name == ":Diver")) ? ((name == ":Pyro") ? 1 : 2) : 0);
		sSpups[num] = (remove ? null : crit);
	}

	private static void CheckSpupList()
	{
		for (int i = 0; i < 3; i++)
		{
			if (sSpups[i] != null && (sSpups[i].dead || sSpups[i].room == null || sSpups[i].AI == null || sSpups[i].abstractCreature == null))
			{
				sSpups[i] = null;
			}
		}
	}

	private static void Player_Update(On.Player.orig_Update orig, Player self, bool eu)
	{
		orig(self, eu);
		if (!SSpupsFull && sSpups.IndexOf(self) == -1 && self.IsRESpup())
		{
			SetOrRemoveSSpup(self.slugcatStats.name.ToString(), self, remove: false);
		}
		if (self.room != null && self.room.world.game.InClosingShelter() && !inShelter && (self.slugcatStats.name == SlupRegister.Diver || self.slugcatStats.name == SlupRegister.Pyro || self.slugcatStats.name == SlupRegister.Morti || self.slugcatStats.name == REnums.Matri) && !reqWithPlayer.Contains(self.abstractCreature))
		{
			KarmaFlowerOrPupExists(end: true, self.abstractCreature);
		}
		inShelter = self.room != null && self.room.world.game.InClosingShelter();
	}

	private static void FindGoodPos(Player self)
	{
		List<IntVector2> list = new();
		while (list.Count < 3 && !KFPosfull)
		{
			IntVector2 intVector = self.room.RandomTile();
			while (list.Contains(intVector))
			{
				intVector = self.room.RandomTile();
			}
			if (!self.room.GetTile(intVector).Solid)
			{
				list.Add(intVector);
				if (!self.room.GetTile(new IntVector2(intVector.x - 1, intVector.y)).Solid)
				{
					list.Add(new IntVector2(intVector.x - 1, intVector.y));
				}
				if (!self.room.GetTile(new IntVector2(intVector.x + 1, intVector.y)).Solid)
				{
					list.Add(new IntVector2(intVector.x + 1, intVector.y));
				}
				if (!self.room.GetTile(new IntVector2(intVector.x, intVector.y - 1)).Solid)
				{
					list.Add(new IntVector2(intVector.x, intVector.y - 1));
				}
				if (!self.room.GetTile(new IntVector2(intVector.x, intVector.y + 1)).Solid)
				{
					list.Add(new IntVector2(intVector.x, intVector.y + 1));
				}
			}
		}
		if (list.Count >= 3)
		{
			for (int i = 0; i < 3; i++)
			{
				kFPos[i] = list[UnityEngine.Random.Range(0, list.Count)];
			}
		}
	}
	
	private static void UpdatableAndDeletable_Destroy(On.UpdatableAndDeletable.orig_Destroy orig, UpdatableAndDeletable self)
	{
		if (self is KarmaFlower && (self as KarmaFlower).AbstrConsumable != null && (self as KarmaFlower).AbstrConsumable.unrecognizedAttributes != null && (self as KarmaFlower).AbstrConsumable.unrecognizedAttributes.Length > 0)
		{
			for (int i = 0; i < (self as KarmaFlower).AbstrConsumable.unrecognizedAttributes.Length; i++)
			{
				string text = (self as KarmaFlower).AbstrConsumable.unrecognizedAttributes[i];
				if (text == ":Morti")
				{
					SlupAbilities.mortiFlowerValues = null;
				}
				if (text == ":Pyro")
				{
					SlupAbilities.pyroFlowerValues = null;
				}
				if (text == ":Diver")
				{
					SlupAbilities.diverFlowerValues = null;
				}
			}
		}
		orig(self);
	}

	private static void RainWorldGame_RestartGame(On.RainWorldGame.orig_RestartGame orig, RainWorldGame self)
	{
		orig(self);
		SlupAbilities.diverFlowerValues = null;
		SlupAbilities.pyroFlowerValues = null;
		SlupAbilities.mortiFlowerValues = null;
	}

	private static void WipeSaveState(On.PlayerProgression.orig_WipeSaveState orig, PlayerProgression self, SlugcatStats.Name saveStateNumber)
	{
		orig(self, saveStateNumber);
		try
		{
			for (int num = self.miscProgressionData.unrecognizedSaveStrings.Count - 1; num >= 0; num--)
			{
				if (self.miscProgressionData.unrecognizedSaveStrings[num].StartsWith("DIVERFLOWER") || self.miscProgressionData.unrecognizedSaveStrings[num].StartsWith("PYROFLOWER") || self.miscProgressionData.unrecognizedSaveStrings[num].StartsWith("MORTIFLOWER"))
				{
					self.miscProgressionData.unrecognizedSaveStrings.RemoveAt(num);
				}
			}
			SlupAbilities.diverFlowerValues = null;
			SlupAbilities.pyroFlowerValues = null;
			SlupAbilities.mortiFlowerValues = null;
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from WipeSaveState:", obj);
		}
	}

	private static void ProgFromString(On.PlayerProgression.MiscProgressionData.orig_FromString orig, PlayerProgression.MiscProgressionData self, string s)
	{
		orig(self, s);
		try
		{
			string[] array = s.Split(["<mpdA>"], StringSplitOptions.None);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split(["<mpdB>"], StringSplitOptions.None);
				if (array3.Length > 1)
				{
					string[] array4 = array3[1].Split(new char[1] { '.' });
					string text = array3[0];
					string roomName = array4[0].ToString();
					if (text == "DIVERFLOWER" && !dCheck)
					{
						SlupAbilities.diverFlowerValues = new WorldCoordinate(roomName.ResolveRoomID(), int.Parse(array4[1], NumberStyles.Any, CultureInfo.InvariantCulture), int.Parse(array4[2], NumberStyles.Any, CultureInfo.InvariantCulture), int.Parse(array4[3], NumberStyles.Any, CultureInfo.InvariantCulture));
						dCheck = true;
					}
					if (text == "PYROFLOWER" && !pCheck)
					{
						SlupAbilities.pyroFlowerValues = new WorldCoordinate(roomName.ResolveRoomID(), int.Parse(array4[1], NumberStyles.Any, CultureInfo.InvariantCulture), int.Parse(array4[2], NumberStyles.Any, CultureInfo.InvariantCulture), int.Parse(array4[3], NumberStyles.Any, CultureInfo.InvariantCulture));
						pCheck = true;
					}
					if (text == "MORTIFLOWER" && !mCheck)
					{
						SlupAbilities.mortiFlowerValues = new WorldCoordinate(roomName.ResolveRoomID(), int.Parse(array4[1], NumberStyles.Any, CultureInfo.InvariantCulture), int.Parse(array4[2], NumberStyles.Any, CultureInfo.InvariantCulture), int.Parse(array4[3], NumberStyles.Any, CultureInfo.InvariantCulture));
						mCheck = true;
					}
				}
			}
			pCheck = false;
			dCheck = false;
			mCheck = false;
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from ProgFromString: ", obj);
		}
	}

	private static string ProgToString(On.PlayerProgression.MiscProgressionData.orig_ToString orig, PlayerProgression.MiscProgressionData self)
	{
		try
		{
			for (int num = self.unrecognizedSaveStrings.Count - 1; num >= 0; num--)
			{
				if (self.unrecognizedSaveStrings[num].StartsWith("DIVERFLOWER") || self.unrecognizedSaveStrings[num].StartsWith("PYROFLOWER") || self.unrecognizedSaveStrings[num].StartsWith("MORTIFLOWER"))
				{
					self.unrecognizedSaveStrings.RemoveAt(num);
				}
			}
			string text = orig(self);
			string text2 = text;
			if (SlupAbilities.diverFlowerValues.HasValue)
			{
				WorldCoordinate value = SlupAbilities.diverFlowerValues.Value;
				string text3 = value.ResolveRoomName();
				text2 += string.Format(CultureInfo.InvariantCulture, "DIVERFLOWER<mpdB>{0}.{1}.{2}.{3}<mpdA>", text3 ?? value.room.ToString(), SlupAbilities.diverFlowerValues.Value.x, SlupAbilities.diverFlowerValues.Value.y, SlupAbilities.diverFlowerValues.Value.abstractNode);
				text += text2;
			}
			if (SlupAbilities.pyroFlowerValues.HasValue)
			{
				WorldCoordinate value2 = SlupAbilities.pyroFlowerValues.Value;
				string text4 = value2.ResolveRoomName();
				text2 += string.Format(CultureInfo.InvariantCulture, "PYROFLOWER<mpdB>{0}.{1}.{2}.{3}<mpdA>", text4 ?? value2.room.ToString(), SlupAbilities.pyroFlowerValues.Value.x, SlupAbilities.pyroFlowerValues.Value.y, SlupAbilities.pyroFlowerValues.Value.abstractNode);
				text += text2;
			}
			if (SlupAbilities.mortiFlowerValues.HasValue)
			{
				WorldCoordinate value3 = SlupAbilities.mortiFlowerValues.Value;
				string text5 = value3.ResolveRoomName();
				text = string.Concat(text, text2 + string.Format(CultureInfo.InvariantCulture, "MORTIFLOWER<mpdB>{0}.{1}.{2}.{3}<mpdA>", (text5 != null) ? text5 : value3.room.ToString(), SlupAbilities.mortiFlowerValues.Value.x, SlupAbilities.mortiFlowerValues.Value.y, SlupAbilities.mortiFlowerValues.Value.abstractNode));
			}
			return text;
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from ProgToString: ", obj);
			return orig(self);
		}
	}

	private static void RegionState_AdaptWorldToRegionState(On.RegionState.orig_AdaptWorldToRegionState orig, RegionState self)
	{
		orig(self);
		try
		{
			if (SlupAbilities.diverFlowerValues.HasValue && self.world.IsRoomInRegion(SlupAbilities.diverFlowerValues.Value.room))
			{
                AbstractConsumable abstractConsumable = new(self.world, AbstractPhysicalObject.AbstractObjectType.KarmaFlower, null, SlupAbilities.diverFlowerValues.Value, self.world.game.GetNewID(), -1, -1, null)
                {
                    unrecognizedAttributes = new string[1] { ":Diver" }
                };
                self.world.GetAbstractRoom(SlupAbilities.diverFlowerValues.Value.ResolveRoomName()).AddEntity(abstractConsumable);
			}
			if (SlupAbilities.pyroFlowerValues.HasValue && self.world.IsRoomInRegion(SlupAbilities.pyroFlowerValues.Value.room))
			{
                AbstractConsumable abstractConsumable2 = new(self.world, AbstractPhysicalObject.AbstractObjectType.KarmaFlower, null, SlupAbilities.pyroFlowerValues.Value, self.world.game.GetNewID(), -1, -1, null)
                {
                    unrecognizedAttributes = new string[1] { ":Pyro" }
                };
                self.world.GetAbstractRoom(SlupAbilities.pyroFlowerValues.Value.ResolveRoomName()).AddEntity(abstractConsumable2);
			}
			if (SlupAbilities.mortiFlowerValues.HasValue && self.world.IsRoomInRegion(SlupAbilities.mortiFlowerValues.Value.room))
			{
                AbstractConsumable abstractConsumable3 = new(self.world, AbstractPhysicalObject.AbstractObjectType.KarmaFlower, null, SlupAbilities.mortiFlowerValues.Value, self.world.game.GetNewID(), -1, -1, null)
                {
                    unrecognizedAttributes = new string[1] { ":Morti" }
                };
                self.world.GetAbstractRoom(SlupAbilities.mortiFlowerValues.Value.ResolveRoomName()).AddEntity(abstractConsumable3);
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from AWTRS: ", obj);
		}
	}

	private static string ToString(On.MoreSlugcats.PlayerNPCState.orig_ToString orig, MoreSlugcats.PlayerNPCState self)
	{
		try
		{
			string text = orig(self);
			if (self.player.realizedCreature is Player player)
			{
				text = text + "SPup<cC>" + ((player.slugcatStats.name != MoreSlugcats.MoreSlugcatsEnums.SlugcatStatsName.Slugpup) ? player.slugcatStats.name.value : "NULL") + "<cB>";
			}
			return text;
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from ToString :", obj);
			return orig(self);
		}
	}

	private static void LoadString(On.MoreSlugcats.PlayerNPCState.orig_LoadFromString orig, MoreSlugcats.PlayerNPCState self, string[] s)
	{
		orig(self, s);
		try
		{
			PlayerStateExtensions.PupNPCState pupNPCState = self.TryGetOrCreateNewPupState();
			if (pupNPCState == null)
			{
				return;
			}
			for (int i = 0; i < s.Length - 1; i++)
			{
				string[] array = s[i].Split(["<cC>"], StringSplitOptions.None);
				if (array[0] == "SPup")
				{
					switch (array[1])
					{
					case ":Diver":
						pupNPCState.SPup = SlupRegister.Diver;
						break;
					case ":Pyro":
						pupNPCState.SPup = SlupRegister.Pyro;
						break;
					case ":Morti":
						pupNPCState.SPup = SlupRegister.Morti;
						break;
					case "Diver":
						pupNPCState.SPup = SlupRegister.Diver;
						break;
					case "Pyro":
						pupNPCState.SPup = SlupRegister.Pyro;
						break;
					case "Morti":
						pupNPCState.SPup = SlupRegister.Morti;
						break;
					}
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from LoadString:", obj);
		}
	}

	private static void PupDie(On.Player.orig_Die orig, Player self)
	{
		if (self.IsRESpup() && !self.dead)
		{
			try
			{
				WorldCoordinate worldCoordinate = self.room.GetWorldCoordinate(self.mainBodyChunk.pos);
				orig(self);
				for (int i = 0; i < 3; i++)
				{
					if (sSpups[i] == self)
					{
						SetOrRemoveSSpup(self.slugcatStats.name.value, self, remove: true);
						CheckSpupList();
					}
				}
				AbstractConsumable abstractConsumable = new(self.room.world, AbstractPhysicalObject.AbstractObjectType.KarmaFlower, null, worldCoordinate, self.abstractCreature.Room.world.game.GetNewID(), -1, -1, null);
				abstractConsumable.unrecognizedAttributes = new string[1] { self.slugcatStats.name.ToString() };
				if (self.slugcatStats.name == SlupRegister.Diver)
				{
					SlupAbilities.diverFlowerValues = worldCoordinate;
				}
				if (self.slugcatStats.name == SlupRegister.Pyro)
				{
					SlupAbilities.pyroFlowerValues = worldCoordinate;
				}
				if (self.slugcatStats.name == SlupRegister.Morti)
				{
					SlupAbilities.mortiFlowerValues = worldCoordinate;
				}
				self.abstractCreature.Room.AddEntity(abstractConsumable);
				abstractConsumable.RealizeInRoom();
				return;
			}
			catch (Exception arg)
			{
				Plugin.Log($"KarmaFlower PupDie exception: {arg}");
			}
		}
		orig(self);
	}

	private static void Player_Destroy(On.Player.orig_Destroy orig, Player self)
	{
		for (int i = 0; i < 3; i++)
		{
			if (sSpups[i] == self)
			{
				SetOrRemoveSSpup(self.slugcatStats.name.value, self, remove: true);
				CheckSpupList();
			}
		}
		orig(self);
	}

	public static void KarmaFlowerOrPupExists(bool end, AbstractCreature self)
	{
		try
		{
			if (self != null)
			{
				reqWithPlayer.Add(self);
			}
			bool[] list = (bool[])existBools.Clone();
			CheckSpupList();
			for (int i = 0; i < 3; i++)
			{
				string text = "none";
				if (sSpups[i] != null)
				{
					text = sSpups[i].slugcatStats.name.value;
				}
				switch (text)
				{
				case ":Diver":
					list[0] = true;
					break;
				case ":Pyro":
					list[1] = true;
					break;
				case ":Morti":
					list[2] = true;
					break;
				}
			}
			if (!end)
			{
				return;
			}
			bool init = false;
			bool init2 = false;
			bool init3 = false;
			for (int j = 0; j < 3; j++)
			{
				if (!list[j])
				{
					switch (j)
					{
					case 0:
						init = !SlupAbilities.diverFlowerValues.HasValue;
						break;
					case 1:
						init2 = !SlupAbilities.pyroFlowerValues.HasValue;
						break;
					case 2:
						init3 = !SlupAbilities.mortiFlowerValues.HasValue;
						break;
					}
				}
			}
			PassKFRequest(init, SlupRegister.Diver, self);
			PassKFRequest(init2, SlupRegister.Pyro, self);
			PassKFRequest(init3, SlupRegister.Morti, self);
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from KarmaFlowerOrPupExists :", obj);
		}
	}

	public static void PassKFRequest(bool init, SlugcatStats.Name spup, AbstractCreature self)
	{
		try
		{
			if (init)
			{
				while (!kFPos[0].HasValue && !kFPos[1].HasValue && !kFPos[2].HasValue)
				{
					FindGoodPos(self.realizedCreature as Player);
				}
				if (!KFPosfull)
				{
					FindGoodPos(self.realizedCreature as Player);
				}
				int num = UnityEngine.Random.Range(0, kFPos.Length);
				WorldCoordinate worldCoordinate = self.realizedCreature.room.GetWorldCoordinate(kFPos[num].Value);
				if (spup == SlupRegister.Diver)
				{
					SlupAbilities.diverFlowerValues = worldCoordinate;
				}
				if (spup == SlupRegister.Pyro)
				{
					SlupAbilities.pyroFlowerValues = worldCoordinate;
				}
				if (spup == SlupRegister.Morti)
				{
					SlupAbilities.mortiFlowerValues = worldCoordinate;
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from PassKFRequest :", obj);
		}
	}
}
