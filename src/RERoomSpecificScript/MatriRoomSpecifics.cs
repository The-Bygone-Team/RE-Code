using System;

namespace ReclaimingEntropy.RERoomSpecificScript;

public static class MatriRoomSpecifics
{
	public static void OnEnable()
	{
		On.RoomSpecificScript.AddRoomSpecificScript += RoomSpecificScript_AddRoomSpecificScript;
	}

	public static void RoomSpecificScript_AddRoomSpecificScript(On.RoomSpecificScript.orig_AddRoomSpecificScript orig, Room room)
	{
		try
		{
			Player firstRealizedPlayer = room.game.FirstRealizedPlayer;
			string name = room.abstractRoom.name;
			if ((room.game.session is StoryGameSession) && room != null)
			{
				if (room.game.IsStorySession && name == "MO_SCTHRONE")
				{
					room.AddObject(new THRONE(room));
					goto RETURN;
				}

				if (room.game.GetStorySession.characterStats.name.value == "matriarch" && room.game.rainWorld.progression.currentSaveState.cycleNumber == 0 && room.abstractRoom.firstTimeRealized)
				{
					if (name == "AQ_BEACH3" && room.game.GetStorySession.saveState.denPosition == "AQ_BEACH3")
					{
						room.AddObject(new MatriSpawn(room));
					}
					if (name == "AQ_BEACH3")
					{
						room.AddObject(new SlupEntity(room));
					}
#warning refactor this decompilation shit soon
					if ((name != "AQ_BEACH2" || room.game.cameras[0].currentCameraPosition != 1) && (name != "AQ_BEACH1" || room.game.cameras[0].currentCameraPosition != 3))
					{
						switch (name)
						{
							case "AQ_TUTORIAL1":
							case "AQ_TUTORIAL2":
							case "AQ_TUTORIAL3":
								goto ADDTEXT;
						}
						if (name != "AQ_TUTORIAL4")
						{
							goto RETURN;
						}
					}
					goto ADDTEXT;
				}
			}
		RETURN:
			orig(room);
			return;
		ADDTEXT:
			room.AddObject(new RSText(room));
			goto RETURN;
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from RERoomSpecificScript:", obj);
		}
	}
}
