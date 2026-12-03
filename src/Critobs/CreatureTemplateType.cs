namespace ReclaimingEntropy.Critobs;

public static class CreatureTemplateType
{
	public static CreatureTemplate.Type normalfish = new("normalfish", register: true);

	public static CreatureTemplate.Type SillyLizard = new("SillyLizard", register: true);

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
