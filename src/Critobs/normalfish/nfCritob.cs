using System;
using System.Collections.Generic;
using DevInterface;
using Fisobs.Core;
using Fisobs.Creatures;
using Fisobs.Sandbox;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.Critobs.normalfish;

public sealed class nfCritob : Critob
{
	public static Color nfColor = Custom.HSL2RGB(0.25f, 0.6f, 0.8f);

	public static FAtlas image;

	public nfCritob()
		: base(CreatureTemplateType.normalfish)
	{
		Icon = new SimpleIcon("Kill_Jetfish", nfColor);
		LoadedPerformanceCost = 30f;
		SandboxPerformanceCost = new SandboxPerformanceCost(0.2f, 0.2f);
		RegisterUnlock(KillScore.Configurable(1), SandboxUnlockID.normalfish);
		nfHooks.OnEnable();
	}

	public override int ExpeditionScore()
	{
		return 1;
	}

	public override Color DevtoolsMapColor(AbstractCreature acrit)
	{
		return nfColor;
	}

	public override string DevtoolsMapName(AbstractCreature acrit)
	{
		return "nf";
	}

	public override IEnumerable<string> WorldFileAliases()
	{
		return new string[3] { "normalfish", "realfish", "killerfishfromsandiego" };
	}

	public override IEnumerable<RoomAttractivenessPanel.Category> DevtoolsRoomAttraction()
	{
		return new RoomAttractivenessPanel.Category[1] { RoomAttractivenessPanel.Category.LikesWater };
	}

	public override CreatureTemplate CreateTemplate()
	{
		CreatureTemplate creatureTemplate = new CreatureFormula(CreatureTemplate.Type.JetFish, Type, "normalfish")
		{
			DefaultRelationship = new CreatureTemplate.Relationship(CreatureTemplate.Relationship.Type.Ignores, 1f),
			HasAI = true,
			Pathing = PreBakedPathing.Ancestral(CreatureTemplate.Type.JetFish)
		}.IntoTemplate();
		creatureTemplate.BlizzardWanderer = true;
		creatureTemplate.shortcutSegments = 1;
		creatureTemplate.shortcutColor = nfColor;
		creatureTemplate.usesCreatureHoles = true;
		creatureTemplate.waterVision = 10f;
		creatureTemplate.roamBetweenRoomsChance = 0.7f;
		creatureTemplate.roamInRoomChance = 0.9f;
		creatureTemplate.waterRelationship = CreatureTemplate.WaterRelationship.WaterOnly;
		return creatureTemplate;
	}

	public override void EstablishRelationships()
	{
		Relationships relationships = default;
		relationships.PlaysWith(CreatureTemplate.Type.JetFish, 1f);
		relationships.AntagonizedBy(CreatureTemplate.Type.JetFish, 1f);
	}

	public override ArtificialIntelligence CreateRealizedAI(AbstractCreature acrit)
	{
		return new JetFishAI(acrit, acrit.world);
	}

	public override Creature CreateRealizedCreature(AbstractCreature acrit)
	{
		return new JetFish(acrit, acrit.world);
	}

	public override void LoadResources(RainWorld rainWorld)
	{
		try
		{
			Futile.atlasManager.LoadImage("atlases/normalfish");
		}
		catch (Exception obj)
		{
			Plugin.Log("Couldn't load the normalfish image!", obj);
		}
	}

	public override CreatureTemplate.Type ArenaFallback()
	{
		return CreatureTemplate.Type.JetFish;
	}
}
