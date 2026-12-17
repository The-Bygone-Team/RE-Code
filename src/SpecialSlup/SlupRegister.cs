namespace ReclaimingEntropy.SpecialSlup;

public static class SlupRegister
{
	public static SlugcatStats.Name Diver = new(":Diver");

	public static SlugcatStats.Name Pyro = new(":Pyro");

	public static SlugcatStats.Name Morti = new(":Morti");

	public static bool IsRESpup(this Player self)
	{
		return self.slugcatStats.name == Diver || self.slugcatStats.name == Pyro || self.slugcatStats.name == Morti;
	}
}
