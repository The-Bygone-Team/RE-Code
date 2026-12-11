using SlugBase.SaveData;

namespace ReclaimingEntropy.Matriarch;

public static class SaveManager
{
	public static bool matrikilledchieftain;

	public static void OnEnable()
	{
		On.CreatureCommunities.LikeOfPlayer += CreatureCommunities_LikeOfPlayer;
		On.GameSession.ctor += GameSession_ctor;
	}

	private static void GameSession_ctor(On.GameSession.orig_ctor orig, GameSession self, RainWorldGame game)
	{
		if (self != null && game != null)
		{
			if (game.IsStorySession && game.GetStorySession.saveState.miscWorldSaveData.GetSlugBaseData().TryGet<bool>("matriChieftainKilled", out var ki))
			{
				Plugin.l.LogMessage("Loading slugbase data \"matriChieftainKilled\" : " + ki);
				matrikilledchieftain = ki;
			}
			else
			{
				matrikilledchieftain = false;
			}
			orig(self, game);
		}
	}

	private static float CreatureCommunities_LikeOfPlayer(On.CreatureCommunities.orig_LikeOfPlayer orig, CreatureCommunities self, CreatureCommunities.CommunityID commID, int region, int playerNumber)
	{
		float res = orig(self, commID, region, playerNumber);
		if (matrikilledchieftain)
		{
			res = -1f;
		}
		return res;
	}
}
