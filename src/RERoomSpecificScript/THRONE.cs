using MoreSlugcats;
using ReclaimingEntropy.Matriarch;
using RWCustom;
using SlugBase.SaveData;
using UnityEngine;

namespace ReclaimingEntropy.RERoomSpecificScript;

public class THRONE : UpdatableAndDeletable
{
    public bool triggeredBoss = false;

    public Player player;

    public Scavenger chieftain;

    public int counter = 0;

    public bool firstSummon = false;

    public bool battleEnded = false;

    public THRONE(Room room)
    {
        base.room = room;
    }

    public override void Update(bool eu)
    {
        base.Update(eu);
        if (battleEnded)
        {
            Destroy();
            return;
        }
        SlugBaseSaveData save = room.game.GetStorySession?.saveState.miscWorldSaveData.GetSlugBaseData();
        if (save.TryGet<bool>("matriChieftainKilled", out var ki) && ki)
        {
            battleEnded = true;
            Plugin.Log("Loading slugbase data \"matriChieftainKilled\" : " + ki);
            Destroy();
            return;
        }
        AbstractCreature firstAlivePlayer = room.game.FirstAlivePlayer;
        if (firstAlivePlayer == null)
        {
            return;
        }
        if (player == null && room.game.Players.Count > 0 && firstAlivePlayer.realizedCreature != null && firstAlivePlayer.realizedCreature.room == room)
        {
            player = firstAlivePlayer.realizedCreature as Player;
        }
        RainWorldGame game = room.game;
        RoomCamera camera = game?.cameras[0];
        if (chieftain != null && chieftain.dead && !battleEnded)
        {
            battleEnded = true;
            if (camera != null && camera.room != null && camera.room == room)
            {
                save?.Set("matriChieftainKilled", value: true);
                SaveManager.matrikilledchieftain = true;
                Plugin.Log("Saving slugbase data \"matriChieftainKilled\"");
                Destroy();
                return;
            }
            Plugin.Log("Chieftain died without player...?");
            chieftain.Destroy();
            room.AddObject(new THRONE(room));
            Destroy();
        }
        if (player != null && player.abstractCreature.Room == room.abstractRoom && player.room != null)
        {
            TriggerBossFight();
        }
        else
        {
            player = null;
        }
        if (triggeredBoss && chieftain != null)
        {
            if (chieftain.graphicsModule != null)
            {
                (chieftain.graphicsModule as ScavengerGraphics).markAlpha = 0f;
            }
            if (chieftain.myRobot != null)
            {
                chieftain.myRobot.tiedToObject = null;
                chieftain.myRobot.HardSetPos(new Vector2(100000f, 100000f));
                chieftain.myRobot.HardSetAlpha(0f);
            }
            if (!chieftain.kingWaiting && !battleEnded)
            {
                if (counter % 800 == 0)
                {
                    SummonScavengers();
                }
                counter++;
            }
        }
        if (counter >= 400000)
        {
            counter = 4000;
        }
    }

    public void SummonScavengers()
    {
        if (!firstSummon)
        {
            for (int i = 0; i < 5; i++)
            {
                AbstractCreature abscrit = new(pos: new WorldCoordinate(room.abstractRoom.index, 40 + i, 98, -1), creatureTemplate: ((double)Random.value < 0.5) ? StaticWorld.GetCreatureTemplate(DLCSharedEnums.CreatureTemplateType.ScavengerElite) : StaticWorld.GetCreatureTemplate(CreatureTemplate.Type.Scavenger), world: room.world, realizedCreature: null, ID: room.game.GetNewID());
                (abscrit.abstractAI as ScavengerAbstractAI).InitGearUp();
                room.abstractRoom.AddEntity(abscrit);
                abscrit.RealizeInRoom();
            }
            firstSummon = true;
        }
        int c = 0;
        for (int j = 0; j < room.physicalObjects.Length; j++)
        {
            for (int k = 0; k < room.physicalObjects[j].Count; k++)
            {
                if (room.physicalObjects[j][k] is Scavenger { King: not false, dead: false })
                {
                    c++;
                }
            }
        }
        int c2 = Mathf.Min(2, 6 - c);
        if (c2 <= 0)
        {
            return;
        }
        for (int rnum = room.world.NumberOfRooms - 1; rnum >= 0; rnum--)
        {
            AbstractRoom absRoom = room.world.GetAbstractRoom(rnum + room.world.firstRoomIndex);
            if (absRoom?.index != room.abstractRoom.index)
            {
                foreach (AbstractCreature crit in absRoom.creatures)
                {
                    CreatureTemplate.Type type;
                    if (((type = crit.creatureTemplate.type) == CreatureTemplate.Type.Scavenger || type == DLCSharedEnums.CreatureTemplateType.ScavengerElite) && crit.abstractAI != null)
                    {
                        IntVector2 tilePos = room.world.activeRooms[0].GetTilePosition(new Vector2(Random.Range(40, 90), 90f));
                        crit.abstractAI.SetDestination(new WorldCoordinate(room.abstractRoom.index, tilePos.x, tilePos.y, -1));
                        c2--;
                        if (c2 <= 0)
                        {
                            break;
                        }
                    }
                }
                if (c2 <= 0)
                {
                    break;
                }
            }
        }
    }

    public void TriggerBossFight()
    {
        if (triggeredBoss)
        {
            return;
        }
        Plugin.Log("TriggerBossFight");
        Custom.Log("Matriarch TriggerBossFight");
        triggeredBoss = true;
        player.sceneFlag = true;
        room.TriggerCombatArena();
        for (int i = 0; i < room.physicalObjects.Length; i++)
        {
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
            {
                if (room.physicalObjects[i][j] is Scavenger { King: not false } obj)
                {
                    Plugin.Log("Chieftain already exists on room");
                    chieftain = obj;
                    return;
                }
            }
        }
        WorldCoordinate spawnPos = new(room.abstractRoom.index, 88, 82, -1);
        Plugin.Log(spawnPos.x + "  , " + spawnPos.y);
        AbstractCreature absCrit = new(room.world, StaticWorld.GetCreatureTemplate(MoreSlugcatsEnums.CreatureTemplateType.ScavengerKing), null, spawnPos, room.game.GetNewID())
        {
            ignoreCycle = true
        };
        absCrit.ID.setAltSeed(8875);
        room.abstractRoom.AddEntity(absCrit);
        absCrit.RealizeInRoom();
        chieftain = absCrit.realizedCreature as Scavenger;
        Plugin.Log("Chieftain spawned:  " + (chieftain != null));
    }

    public void ClearThroneDebris()
    {
        for (int i = 0; i > room.physicalObjects.Length; i++)
        {
            for (int j = 0; j < room.physicalObjects[i].Count; j++)
            {
                if ((room.physicalObjects[i][j] is Spear || room.physicalObjects[i][j] is Rock) && Custom.Dist(new Vector2(2700f, 500f), room.physicalObjects[i][j].firstChunk.pos) < 150f)
                {
                    room.physicalObjects[i][j].slatedForDeletetion = true;
                }
            }
        }
    }
}
