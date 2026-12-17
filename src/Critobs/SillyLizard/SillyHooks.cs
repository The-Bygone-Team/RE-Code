using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.Critobs.SillyLizard;

public sealed class SillyHooks
{
	public static void Apply()
	{
		On.LizardLimb.ctor += (orig, self, owner, connectionChunk, num, rad, sfFric, aFric, huntSpeed, quickness, otherLimbInPair) =>
		{
			orig(self, owner, connectionChunk, num, rad, sfFric, aFric, huntSpeed, quickness, otherLimbInPair);
			if (owner is LizardGraphics { lizard: var lizard } && lizard?.Template.type == CreatureTemplateType.SillyLizard)
			{
				self.grabSound = SoundID.Lizard_BlueWhite_Foot_Grab;
				self.releaseSeound = SoundID.Lizard_BlueWhite_Foot_Grab;
			}
		};
		On.LizardVoice.ctor += (orig, self, lizard) =>
		{
			orig(self, lizard);
			if (lizard.Template.type == CreatureTemplateType.SillyLizard)
			{
				self.myPitch *= 1.2f;
			}
		};
		On.LizardVoice.GetMyVoiceTrigger += (orig, self) =>
		{
			SoundID result = orig(self);
			Lizard lizard = self.lizard;
			if (lizard != null && lizard.Template.type == CreatureTemplateType.SillyLizard)
			{
				SoundID lizard_Voice_Green_A = SoundID.Lizard_Voice_Green_A;
				if (lizard_Voice_Green_A.Index != -1 && lizard.abstractCreature.world.game.soundLoader.workingTriggers[lizard_Voice_Green_A.Index])
				{
					result = lizard_Voice_Green_A;
				}
			}
			return result;
		};
		On.LizardBreeds.BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate += (orig, type, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate) =>
		{
			if (type == CreatureTemplateType.SillyLizard)
			{
				CreatureTemplate creatureTemplate = orig(CreatureTemplate.Type.BlueLizard, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate);
				LizardBreedParams lizardBreedParams = creatureTemplate.breedParameters as LizardBreedParams;
				creatureTemplate.type = type;
				creatureTemplate.name = "SillyLizard";
				lizardBreedParams.template = type;
				lizardBreedParams.baseSpeed = 3.3f;
				lizardBreedParams.biteDamage = 0.6f;
				lizardBreedParams.biteDominance = 0.4f;
				lizardBreedParams.loungeTendensy = 0f;
				lizardBreedParams.toughness = 0.6f;
				lizardBreedParams.tamingDifficulty = 2f;
				lizardBreedParams.tailColorationStart = Random.Range(0.3f, 0.9f);
				lizardBreedParams.headSize = 0.9f;
				lizardBreedParams.headGraphics = new int[5] { 2, 2, 2, 2, 2 };
				lizardBreedParams.terrainSpeeds[1] = new LizardBreedParams.SpeedMultiplier(1f, 1f, 1f, 1f);
				lizardBreedParams.terrainSpeeds[2] = new LizardBreedParams.SpeedMultiplier(1.2f, 1f, 1f, 1f);
				lizardBreedParams.terrainSpeeds[3] = new LizardBreedParams.SpeedMultiplier(1.1f, 1f, 1f, 0.8f);
				lizardBreedParams.jawOpenAngle = 130f;
				lizardBreedParams.jawOpenLowerJawFac = 0.6666f;
				lizardBreedParams.jawOpenMoveJawsApart = 17f;
				lizardBreedParams.tailColorationExponent = 1.4f;
				lizardBreedParams.tailLengthFactor = 1.5f;
				lizardBreedParams.standardColor = SillyLizardCritob.SillyC;
				lizardBreedParams.limbSpeed = 7f;
				lizardBreedParams.limbSize *= 0.8f;
				lizardBreedParams.limbQuickness = 0.9f;
				lizardBreedParams.noGripSpeed = 0.1f;
				lizardBreedParams.toughness = 0.68f;
				lizardBreedParams.shakePrey = 2;
				lizardBreedParams.stunToughness = 0.2f;
				lizardBreedParams.tailSegments = Random.Range(5, 7);
				lizardBreedParams.walkBob = 0.8f;
				lizardBreedParams.stepLength = 0.8f;
				lizardBreedParams.limbThickness = 0.8f;
				lizardBreedParams.danger = 0.7f;
				creatureTemplate.doPreBakedPathing = false;
				creatureTemplate.requireAImap = true;
				creatureTemplate.preBakedPathingAncestor = StaticWorld.GetCreatureTemplate(DLCSharedEnums.CreatureTemplateType.EelLizard);
				creatureTemplate.abstractedLaziness = 8;
				creatureTemplate.dangerousToPlayer = 0.4f;
				creatureTemplate.socialMemory = true;
				return creatureTemplate;
			}
			return orig(type, lizardAncestor, pinkTemplate, blueTemplate, greenTemplate);
		};
		On.Lizard.ctor += (orig, self, abstractCreature, world) =>
		{
			orig(self, abstractCreature, world);
			if (self.Template.type == CreatureTemplateType.SillyLizard)
			{
				Random.State state = Random.state;
				Random.InitState(abstractCreature.ID.RandomSeed);
				self.effectColor = new Color(Custom.WrappedRandomVariation(0.195f, 0.105f, 0.5f), Custom.WrappedRandomVariation(0.67f, 0.3f, 0.5f), Custom.ClampedRandomVariation(0.79f, 0.123f, 0.5f));
				Random.state = state;
			}
		};
		On.LizardGraphics.ctor += (orig, self, ow) =>
		{
			orig(self, ow);
			if (self.lizard.Template.type == CreatureTemplateType.SillyLizard)
			{
				Random.State state = Random.state;
				Random.InitState(self.lizard.abstractCreature.ID.RandomSeed);
				self.overrideHeadGraphic = 0;
				self.bodyLength *= Random.Range(0.75f, 0.9f);
				self.iVars.fatness = 0.65f + Random.Range(0.25f, 0.4f) * 0.4f;
				self.iVars.tailColor = 2f;
				Random.state = state;
			}
		};
		On.LizardGraphics.DynamicBodyColor += (orig, self, f) => (!(self.lizard.Template.type == CreatureTemplateType.SillyLizard)) ? orig(self, f) : new Color(0.22f, 0.227f, 0.246f);
		On.LizardGraphics.HeadColor += (orig, self, timeStacker) => (!(self.lizard.Template.type == CreatureTemplateType.SillyLizard)) ? orig(self, timeStacker) : self.effectColor;
		On.LizardCosmetics.BumpHawk.DrawSprites += (orig, self, sLeaser, rCam, timeStacker, camPos) =>
		{
			orig(self, sLeaser, rCam, timeStacker, camPos);
		};
	}
}
