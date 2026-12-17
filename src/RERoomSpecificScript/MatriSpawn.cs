namespace ReclaimingEntropy.RERoomSpecificScript;

public class MatriSpawn : UpdatableAndDeletable
{
	public MatriSpawn(Room room)
	{
		base.room = room;
	}

	public override void Update(bool eu)
	{
		base.Update(eu);
		if (room.game.manager.fadeToBlack < 1f)
		{
			for (int i = 0; i < room.game.Players.Count; i++)
			{
				((Player)room.game.Players[i].realizedCreature).airInLungs = 1f;
				((Player)room.game.Players[i].realizedCreature).SuperHardSetPosition(room.MiddleOfTile(71 + i, 51));
			}
			Destroy();
		}
	}
}
