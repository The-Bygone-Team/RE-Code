using System.Collections.Generic;
using System.Linq;
using ReclaimingEntropy.SpecialSlup;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.MouseStuff;

public class PupClickableHandler : UpdatableAndDeletable
{
	public static List<BodyChunk> bodyChunks = new();

	public static Player owner;

	private static Player selected;

	public static Mouse cursor;

	public PupClickableHandler(Player player)
	{
		owner = player;
		room = player.room;
		cursor = new Mouse(this);
		room.AddObject(this);
	}

	public override void Destroy()
	{
		bodyChunks.Clear();
		base.Destroy();
	}

	public void Clicked(Vector2 clickPos)
	{
		for (int i = 0; i < bodyChunks.Count; i++)
		{
			if (Custom.DistLess(bodyChunks[i].pos, clickPos, 15f))
			{
				selected = bodyChunks[i].owner as Player;
			}
		}
	}

	public override void Update(bool eu)
	{
		if (room != null && owner != null && owner.room != null)
		{
			if (owner.room != room || !room.BeingViewed)
			{
				SlupAbilities.clickableHandler = null;
				Destroy();
			}
			if (room.abstractRoom.creatures.Count > 0)
			{
				AddPupChunkToList(room);
			}
		}
		else
		{
			base.Update(eu);
		}
	}

	public static void AddPupChunkToList(Room room)
	{
		if (room == null || room.abstractRoom == null || room.abstractRoom.creatures == null || room.abstractRoom.creatures.Count == 0)
		{
			return;
		}
		var list = (from crit in room.abstractRoom.creatures
			where crit.realizedCreature != null && !bodyChunks.Contains(crit.realizedCreature.firstChunk) && crit.realizedCreature is Player player && player.AI != null
			select crit.realizedCreature as Player);
		foreach (Player item in list)
		{
			for (int num = 0; num < item.bodyChunks.Length; num++)
			{
				if (!bodyChunks.Contains(item.bodyChunks[num]))
				{
					bodyChunks.Add(item.bodyChunks[num]);
				}
			}
		}
	}
}
