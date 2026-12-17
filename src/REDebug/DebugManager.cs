using UnityEngine;

namespace ReclaimingEntropy.REDebug;

public class DebugManager
{
	private static bool tDown;

	public static DebugPage dP;

	public static void OnEnable()
	{
		On.RainWorldGame.RawUpdate += RWRawUpdate;
	}

	private static void RWRawUpdate(On.RainWorldGame.orig_RawUpdate orig, RainWorldGame self, float dt)
	{
		orig(self, dt);
		if (self.devToolsActive && Input.GetKey(KeyCode.T) && !tDown)
		{
			if (dP != null)
			{
				dP.Destroy();
			}
			else
			{
				dP = new DebugPage(self);
				self.FirstRealizedPlayer.room.AddObject(dP);
			}
		}
		tDown = Input.GetKey(KeyCode.T);
	}
}
