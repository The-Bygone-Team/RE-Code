using System.Runtime.CompilerServices;

namespace ReclaimingEntropy.SpecialSlup.CWTs;

public static class AbstrCreatureExtensions
{
	public class PupAbstract
	{
		public SlugcatStats.Name Variant;
	}

	public static readonly ConditionalWeakTable<AbstractCreature, PupAbstract> abstrCritCWT = new();

	public static PupAbstract TryGetPupAbstr(this AbstractCreature self)
	{
		return abstrCritCWT.GetValue(self, _ => new PupAbstract());
	}
}
