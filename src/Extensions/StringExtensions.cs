namespace ReclaimingEntropy.Extensions;

public static class StringExtensions
{
	public static int ResolveRoomID(this string roomName)
	{
		if (RainWorld.roomNameToIndex.ContainsKey(roomName))
		{
			return RainWorld.roomNameToIndex[roomName];
		}
		return -1;
	}

	public static string ResolveRoomName(this int roomID)
	{
		if (RainWorld.roomIndexToName.ContainsKey(roomID))
		{
			return RainWorld.roomIndexToName[roomID];
		}
		return null;
	}
}
