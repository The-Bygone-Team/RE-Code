using System.Runtime.CompilerServices;
using MoreSlugcats;

namespace ReclaimingEntropy.SpecialSlup.CWTs;

public static class PlayerStateExtensions
{
	public class PupNPCState
	{
		public SlugcatStats.Name SPup;
	}

	public static readonly ConditionalWeakTable<PlayerNPCState, PupNPCState> pupStateCWT = new();

	public static PupNPCState TryGetOrCreateNewPupState(this PlayerNPCState self)
	{
		return pupStateCWT.GetValue(self, _ => new PupNPCState());
	}

	public static PupNPCState TryGetOrCreateNewPupState(this PlayerState self)
	{
		return (self is PlayerNPCState self2) ? self2.TryGetOrCreateNewPupState() : null;
	}
}
