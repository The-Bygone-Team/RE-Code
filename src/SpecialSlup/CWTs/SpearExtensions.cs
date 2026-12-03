using System;
using System.Runtime.CompilerServices;

namespace ReclaimingEntropy.SpecialSlup.CWTs;

public static class SpearExtensions
{
	public class SpearReleaseTime
	{
		public DateTime releaseTime = DateTime.Now;

		public bool JustReleased()
		{
			return releaseTime.AddSeconds(1.0) > DateTime.Now;
		}
	}

	public static readonly ConditionalWeakTable<PhysicalObject, SpearReleaseTime> spearReleaseCTW = new();

	public static void SpearReleased(this PhysicalObject self)
	{
		if (self is Spear)
		{
			spearReleaseCTW.Remove(self);
			spearReleaseCTW.Add(self, new SpearReleaseTime());
		}
	}

	public static bool WasJustReleased(this PhysicalObject self)
	{
		SpearReleaseTime value;
		return self is Spear && spearReleaseCTW.TryGetValue(self, out value) && value.JustReleased();
	}
}
