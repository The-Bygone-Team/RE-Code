using System.Runtime.CompilerServices;

namespace ReclaimingEntropy.SpecialSlup.CWTs;

public static class MortiCraftValues
{
	public class MCV
	{
		public int count { get; set; } = 0;

		public int secondCount { get; set; } = 0;
	}

	public static readonly ConditionalWeakTable<Player, MCV> MCValues = new();

	public static MCV GetVal(this Player self)
	{
		MCV value;
		return MCValues.TryGetValue(self, out value) ? value : null;
	}
}
