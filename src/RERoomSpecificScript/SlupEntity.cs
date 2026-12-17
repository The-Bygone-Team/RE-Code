using System;
using MoreSlugcats;
using ReclaimingEntropy.SpecialSlup;
using ReclaimingEntropy.SpecialSlup.CWTs;

namespace ReclaimingEntropy.RERoomSpecificScript;

public class SlupEntity : UpdatableAndDeletable
{
	public SlupEntity(Room room)
	{
		try
		{
			base.room = room;
			CreateAbstrCrit(room, SlupRegister.Diver, new WorldCoordinate(room.abstractRoom.index, 66, 51, -1), room.world.game.GetNewID());
			CreateAbstrCrit(room, SlupRegister.Pyro, new WorldCoordinate(room.abstractRoom.index, 67, 51, -1), room.world.game.GetNewID());
			CreateAbstrCrit(room, SlupRegister.Morti, new WorldCoordinate(room.abstractRoom.index, 68, 51, -1), room.world.game.GetNewID());
		}
		catch (Exception ex)
		{
			Plugin.Log("Exception from SlupEntity:", ex.Message);
		}
	}

	private static void CreateAbstrCrit(Room room, SlugcatStats.Name slupName, WorldCoordinate coord, EntityID id)
	{
		try
		{
			AbstractCreature abstractCreature = new(room.world, StaticWorld.GetCreatureTemplate(MoreSlugcatsEnums.CreatureTemplateType.SlugNPC), null, coord, id);
			AbstrCreatureExtensions.PupAbstract pupAbstract = abstractCreature.TryGetPupAbstr();
			if (pupAbstract != null)
			{
				pupAbstract.Variant = slupName;
			}
			room.abstractRoom.AddEntity(abstractCreature);
			if (abstractCreature.Room.realizedRoom != null)
			{
				abstractCreature.RealizeInRoom();
			}
			if (room.game.Players.Count <= 0)
			{
				return;
			}
			abstractCreature.state.socialMemory.GetOrInitiateRelationship(room.game.Players[0].ID).like = 1f;
			if (ModManager.CoopAvailable && room.game.Players.Count > 1)
			{
				for (int i = 0; i < room.game.Players.Count; i++)
				{
					abstractCreature.state.socialMemory.GetOrInitiateRelationship(room.game.Players[i].ID).like = 1f;
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("Exception from CAC:", obj);
		}
	}
}
