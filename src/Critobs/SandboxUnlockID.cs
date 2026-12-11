namespace ReclaimingEntropy.Critobs;

public static class SandboxUnlockID
{
	public static MultiplayerUnlocks.SandboxUnlockID normalfish = new("normalfish", register: true);

	public static MultiplayerUnlocks.SandboxUnlockID SillyLizard = new("Silly Lizard", register: true);

	public static void UnregisterValues()
	{
		if (normalfish != null)
		{
			normalfish.Unregister();
			normalfish = null;
		}
		if (SillyLizard != null)
		{
			SillyLizard.Unregister();
			SillyLizard = null;
		}
	}
}
