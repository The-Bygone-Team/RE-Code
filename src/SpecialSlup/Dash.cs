using System;
using System.Collections.Generic;
using System.Linq;
using Noise;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public static class Dash
{
	public static Explosion.ExplosionSmoke smoke;

	public static int jumpCoolDown = 0;

	public static Dictionary<AbstractCreature, int> PD = new();

	public static List<Player> inProg = new();

	public static void DashManager(Player self)
	{
		try
		{
			if (!(self.slugcatStats.name == REnums.Matri))
			{
				return;
			}
			if (PD.Count > 0)
			{
				PDCheck();
			}
			if (((PD.Count == 0) && !self.room.game.IsArenaSession) || jumpCoolDown != 0 || (self.input[0].y < 0 && (self.input[0].y >= 0 || (!(self.bodyMode == Player.BodyModeIndex.ZeroG) && !(self.gravity <= 0.1f)))) || !self.Consious || !(self.bodyMode != Player.BodyModeIndex.CorridorClimb) || !(self.bodyMode != Player.BodyModeIndex.ClimbIntoShortCut) || !(self.bodyMode != Player.BodyModeIndex.WallClimb) || !(self.animation != Player.AnimationIndex.HangFromBeam) || !(self.animation != Player.AnimationIndex.ClimbOnBeam) || !(self.animation != Player.AnimationIndex.AntlerClimb) || !(self.animation != Player.AnimationIndex.VineGrab) || self.onBack != null)
			{
				return;
			}
			if (self.input[0].x == 0 && self.input[0].y == 0)
			{
				jumpCoolDown = 3 + (self.room.game.IsArenaSession ? 7 : 0);
				if (smoke == null)
				{
					Explosion.ExplosionSmoke obj = new(self.mainBodyChunk.pos, Custom.RNV() * 5f * UnityEngine.Random.value, 0.7f);
					self.room.AddObject(obj);
				}
				self.room.AddObject(new Explosion.ExplosionLight(self.firstChunk.pos, 200f, 0.5f, 5, Color.grey));
				self.room.PlaySound(SoundID.Firecracker_Burn, self.mainBodyChunk.pos, UnityEngine.Random.Range(0.2f, 0.4f), UnityEngine.Random.Range(1.6f, 1.9f));
				self.room.InGameNoise(new InGameNoise(self.firstChunk.pos, 8000f, self, 1f));
				return;
			}
			jumpCoolDown = 10 + (self.room.game.IsArenaSession ? 30 : 0);
			if (PD.Count > 0)
			{
				AbstractCreature abstractCreature = PD.Keys.Last();
				((abstractCreature.realizedCreature as Player).graphicsModule as PlayerGraphics).blink = 20;
				(abstractCreature.realizedCreature as Player).SubtractFood(1);
			}
			if (smoke == null)
			{
				Explosion.ExplosionSmoke obj2 = new(self.mainBodyChunk.pos, Custom.RNV() * 5f * UnityEngine.Random.value, 1.1f);
				self.room.AddObject(obj2);
			}
			self.room.AddObject(new Explosion.ExplosionLight(self.firstChunk.pos, 280f, 1f, 7, Color.white));
			self.room.AddObject(new ExplosionSpikes(self.room, self.mainBodyChunk.pos, 14, 15f, 10f, 5f, 90f, self.room.game.IsArenaSession ? Color.white : Custom.HSL2RGB(Custom.RGB2HSL(self.ShortCutColor()).x, 1f, 0.5f)));
			self.room.PlaySound(SoundID.Firecracker_Bang, self.mainBodyChunk.pos, UnityEngine.Random.Range(0.6f, 0.9f), UnityEngine.Random.Range(0.3f, 0.6f));
			self.room.PlaySound(SoundID.Firecracker_Burn, self.mainBodyChunk.pos, UnityEngine.Random.Range(0.2f, 0.4f), UnityEngine.Random.Range(1.5f, 2f));
			self.room.InGameNoise(new InGameNoise(self.firstChunk.pos, 8000f, self, 1f));
			if (self.input[0].x != 0)
			{
				self.bodyChunks[0].vel.x = 9f * self.input[0].x - ((self.bodyMode == Player.BodyModeIndex.Stand) ? 5 : 0);
				self.bodyChunks[1].vel.x = 7f * self.input[0].x - ((self.bodyMode == Player.BodyModeIndex.Stand) ? 5 : 0);
			}
			if (self.input[0].y != 0)
			{
				self.bodyChunks[0].vel.y = 12f * self.input[0].y - ((self.bodyMode == Player.BodyModeIndex.Stand) ? 6 : 0);
				self.bodyChunks[1].vel.y = 10f * self.input[0].y - ((self.bodyMode == Player.BodyModeIndex.Stand) ? 6 : 0);
			}
		}
		catch (Exception obj3)
		{
			Plugin.Log("Exception from Pyro dash: ", obj3);
		}
	}

	public static void Update()
	{
		try
		{
			if (jumpCoolDown > 0 && jumpCoolDown > 0)
			{
				jumpCoolDown--;
			}
			if (jumpCoolDown == 0 && smoke != null)
			{
				smoke.Destroy();
				smoke.slatedForDeletetion = true;
				smoke.lastLife--;
			}
			for (int i = 0; i < inProg.Count; i++)
			{
				if (!inProg[i].input[1].pckp || !inProg[i].input[1].jmp)
				{
					inProg.Remove(inProg[i]);
				}
			}
		}
		catch (Exception obj)
		{
			Plugin.Log("ex from pdupd: ", obj);
		}
	}

	private static void PDCheck()
	{
		foreach (AbstractCreature key in PD.Keys)
		{
			if (key.abstractAI == null || key.realizedCreature == null || key.realizedCreature.room == null || (key.realizedCreature as Player).FoodInStomach <= 0 || (key.realizedCreature as Player).AI == null)
			{
				PD.Remove(key);
			}
		}
	}
}
