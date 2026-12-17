using System.Collections.Generic;
using DevInterface;
using Fisobs.Core;
using Fisobs.Creatures;
using Fisobs.Sandbox;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.Critobs.SillyLizard;

public sealed class SillyLizardCritob : Critob
{
	public static Color SillyC = Custom.HSL2RGB(0.39f, 0.4f, 0.65f);

	public SillyLizardCritob()
		: base(CreatureTemplateType.SillyLizard)
	{
		Icon = new SimpleIcon("Kill_Standard_Lizard", SillyC);
		LoadedPerformanceCost = 100f;
		SandboxPerformanceCost = new SandboxPerformanceCost(0.5f, 0.5f);
		RegisterUnlock(KillScore.Configurable(3), SandboxUnlockID.SillyLizard);
		SillyHooks.Apply();
	}

	public override int ExpeditionScore()
	{
		return 4;
	}

	public override Color DevtoolsMapColor(AbstractCreature acrit)
	{
		return SillyC;
	}

	public override string DevtoolsMapName(AbstractCreature acrit)
	{
		return "SiL";
	}

	public override IEnumerable<string> WorldFileAliases()
	{
		return new string[3] { "SillyLiz", "SillyLizard", "SilLiz" };
	}

	public override IEnumerable<RoomAttractivenessPanel.Category> DevtoolsRoomAttraction()
	{
		return new RoomAttractivenessPanel.Category[3]
		{
			RoomAttractivenessPanel.Category.Lizards,
			RoomAttractivenessPanel.Category.LikesWater,
			RoomAttractivenessPanel.Category.LikesInside
		};
	}

	public override CreatureTemplate CreateTemplate()
	{
		return LizardBreeds.BreedTemplate(Type, StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.LizardTemplate), null, null, null);
	}

	public override void EstablishRelationships()
	{
		Relationships relationships = default;
		for (int i = 0; i < ExtEnum<CreatureTemplate.Type>.values.entries.Count; i++)
		{
			relationships.Ignores(new CreatureTemplate.Type(ExtEnum<CreatureTemplate.Type>.values.entries[i]));
		}
		relationships.Fears(CreatureTemplate.Type.GreenLizard, 1f);
		relationships.Fears(CreatureTemplate.Type.RedLizard, 1f);
		relationships.Fears(CreatureTemplate.Type.BigNeedleWorm, 0.25f);
		relationships.Eats(CreatureTemplate.Type.SmallCentipede, 0.1f);
		relationships.Eats(CreatureTemplate.Type.JetFish, 0.7f);
		relationships.HasDynamicRelationship(CreatureTemplate.Type.Slugcat, 0.25f);
		relationships.Eats(CreatureTemplate.Type.EggBug, 0.4f);
		relationships.Eats(CreatureTemplate.Type.Hazer, 0.8f);
		relationships.Eats(CreatureTemplate.Type.VultureGrub, 0.2f);
		relationships.Eats(CreatureTemplate.Type.Scavenger, 0.3f);
		relationships.Eats(CreatureTemplate.Type.TubeWorm, 0.2f);
		relationships.Eats(CreatureTemplate.Type.SmallNeedleWorm, 1f);
		relationships.EatenBy(DLCSharedEnums.CreatureTemplateType.SpitLizard, 0.4f);
		relationships.EatenBy(CreatureTemplate.Type.CyanLizard, 0.3f);
		relationships.EatenBy(CreatureTemplate.Type.RedLizard, 0.4f);
		relationships.EatenBy(CreatureTemplate.Type.MirosBird, 0.8f);
		relationships.EatenBy(CreatureTemplate.Type.KingVulture, 0.6f);
		relationships.EatenBy(CreatureTemplate.Type.Vulture, 0.5f);
		relationships.EatenBy(CreatureTemplate.Type.BigEel, 1f);
		relationships.FearedBy(CreatureTemplate.Type.SmallNeedleWorm, 0.3f);
		relationships.FearedBy(CreatureTemplate.Type.EggBug, 0.9f);
		relationships.FearedBy(CreatureTemplate.Type.Hazer, 0.9f);
		relationships.FearedBy(CreatureTemplate.Type.JetFish, 0.9f);
		relationships.FearedBy(CreatureTemplate.Type.Scavenger, 0.4f);
		relationships.FearedBy(CreatureTemplate.Type.Slugcat, 0.3f);
		relationships.AttackedBy(DLCSharedEnums.CreatureTemplateType.ScavengerElite, 0.3f);
	}

	public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit)
	{
		return new LizardAI(acrit, acrit.world);
	}

	public override Creature CreateRealizedCreature(AbstractCreature acrit)
	{
		return new Lizard(acrit, acrit.world);
	}

	public override CreatureState CreateState(AbstractCreature acrit)
	{
		return new LizardState(acrit);
	}

	public override void LoadResources(RainWorld rainWorld)
	{
	}

	public override CreatureTemplate.Type ArenaFallback()
	{
		return DLCSharedEnums.CreatureTemplateType.EelLizard;
	}
}
