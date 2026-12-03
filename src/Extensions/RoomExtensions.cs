using MoreSlugcats;
using UnityEngine;

namespace ReclaimingEntropy.Extensions;

public static class RoomExtensions
{
	public static AbstractPhysicalObject CreateNewObj(this Room room, AbstractPhysicalObject.AbstractObjectType type, WorldCoordinate pos, int special)
	{
		AbstractPhysicalObject result = new(room.world, type, null, pos, room.game.GetNewID());
		if (type == AbstractPhysicalObject.AbstractObjectType.DataPearl)
		{
			result = new DataPearl.AbstractDataPearl(room.world, type, null, pos, room.game.GetNewID(), -1, -1, null, (special == 4) ? DataPearl.AbstractDataPearl.DataPearlType.Red_stomach : DataPearl.AbstractDataPearl.DataPearlType.Misc2);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.OverseerCarcass)
		{
			result = new OverseerCarcass.AbstractOverseerCarcass(room.world, null, pos, room.game.GetNewID(), new Color(0f, 1f, 0f), 1);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.SporePlant)
		{
			result = new SporePlant.AbstractSporePlant(room.world, null, pos, room.game.GetNewID(), -1, -1, null, used: false, pacified: true);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.BubbleGrass)
		{
			result = new BubbleGrass.AbstractBubbleGrass(room.world, null, pos, room.game.GetNewID(), 1f, -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.PuffBall)
		{
			result = new AbstractConsumable(room.world, AbstractPhysicalObject.AbstractObjectType.PuffBall, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.FlyLure)
		{
			result = new AbstractConsumable(room.world, AbstractPhysicalObject.AbstractObjectType.FlyLure, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == DLCSharedEnums.AbstractObjectType.GooieDuck)
		{
			result = new AbstractConsumable(room.world, DLCSharedEnums.AbstractObjectType.GooieDuck, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == MoreSlugcatsEnums.AbstractObjectType.EnergyCell)
		{
			result = new AbstractConsumable(room.world, MoreSlugcatsEnums.AbstractObjectType.EnergyCell, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.KarmaFlower)
		{
			result = new AbstractConsumable(room.world, AbstractPhysicalObject.AbstractObjectType.KarmaFlower, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.NeedleEgg)
		{
			result = new AbstractConsumable(room.world, AbstractPhysicalObject.AbstractObjectType.NeedleEgg, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.FlareBomb)
		{
			result = new AbstractConsumable(room.world, AbstractPhysicalObject.AbstractObjectType.FlareBomb, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.Mushroom)
		{
			result = new AbstractConsumable(room.world, AbstractPhysicalObject.AbstractObjectType.Mushroom, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == DLCSharedEnums.AbstractObjectType.DandelionPeach)
		{
			result = new AbstractConsumable(room.world, DLCSharedEnums.AbstractObjectType.DandelionPeach, null, pos, room.world.game.GetNewID(), -1, -1, null);
		}
		if (type == DLCSharedEnums.AbstractObjectType.LillyPuck)
		{
			result = new LillyPuck.AbstractLillyPuck(room.world, null, pos, room.game.GetNewID(), 3, -1, -1, null);
		}
		if (type == AbstractPhysicalObject.AbstractObjectType.Spear)
		{
			switch (special)
			{
			case 0:
				result = new AbstractSpear(room.world, null, pos, room.game.GetNewID(), explosive: false);
				break;
			case 1:
				result = new AbstractSpear(room.world, null, pos, room.game.GetNewID(), explosive: true);
				break;
			case 2:
				result = new AbstractSpear(room.world, null, pos, room.game.GetNewID(), explosive: false, electric: true);
				break;
			case 3:
				result = new AbstractSpear(hue: Mathf.Lerp(0f, 1f / 12f, Random.value) + 0.5f, world: room.world, realizedObject: null, pos: pos, ID: room.game.GetNewID(), explosive: false);
				break;
			}
		}
		return result;
	}
}
