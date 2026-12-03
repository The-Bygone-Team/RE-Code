using System.Runtime.CompilerServices;
using MoreSlugcats;
using RWCustom;
using Smoke;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup.CWTs;

public static class CorpseMeltCWT
{
	public class BurnCount
	{
		public int maxCount = Random.Range(50, 250);

		public int maxLeniency = Random.Range(100, 300);

		public int Count { get; set; }

		public int leniency { get; set; }
	}

	public static readonly ConditionalWeakTable<Player, BurnCount> corpseMeltCWT = new();

	public static void BurnUpdate(this Player self)
	{
		corpseMeltCWT.TryGetValue(self, out var value);
		if (value.leniency < value.maxLeniency)
		{
			value.leniency++;
			return;
		}
		self.firstChunk.vel += new Vector2(0f, 0.5f);
		value.Count++;
		if (Random.value < 0.25f)
		{
			self.room.AddObject(new VoidParticle(self.firstChunk.pos + Custom.RNV() * 4f, Custom.DegToVec(Custom.AimFromOneVectorToAnother(new Vector2(0f, 0f), new Vector2(0f, 0.5f)) + (float)Random.Range(-1, 1)) * Random.Range(0.5f, 1f), Random.Range(40f, 55f)));
			if (Random.value < 0.5f)
			{
				self.room.AddObject(new BlackHaze(self.room, self.firstChunk.pos));
			}
		}
		if ((float)value.Count > Random.Range((float)value.Count * 0.6f, (float)value.maxCount * 0.6f))
		{
			self.room.AddObject(new BlackHaze(self.room, self.firstChunk.pos));
		}
		if (value.Count > value.maxCount)
		{
			while (self.grabbedBy.Count > 0)
			{
				self.grabbedBy[0].Release();
			}
			for (int i = 0; i < Random.Range(10, 16); i++)
			{
				self.room.AddObject(new VoidParticle(self.firstChunk.pos + Custom.RNV() * 8f, Custom.DegToVec(Custom.AimFromOneVectorToAnother(new Vector2(0f, 0f), new Vector2(0f, 1f)) + (float)Random.Range(-3, 3)) * Random.Range(0.3f, 2f), Random.Range(30f, 75f)));
				self.room.AddObject(new BlackHaze(self.room, self.firstChunk.pos));
			}
			self.room.RemoveObject(self);
			self.abstractPhysicalObject.Destroy();
			self.Destroy();
			corpseMeltCWT.Remove(self);
		}
	}
}
