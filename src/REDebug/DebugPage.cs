using ReclaimingEntropy.SpecialSlup;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.REDebug;

public class DebugPage : CosmeticSprite
{
	public static FLabel label;

	public static FLabel help;

	public new static Vector2 pos;

	public bool enableMatriCraft = false;

	private static int rotationwait;

	private static bool yDown;

	public DebugPage(RainWorldGame self)
	{
		room = self.cameras[0].room;
		label = new FLabel(Custom.GetFont(), "DEBUG ACTIVE!!");
		label.alignment = FLabelAlignment.Left;
		label.color = new Color(1f, 1f, 0.5f);
		help = new FLabel(Custom.GetFont(), "help list!");
		help.alignment = FLabelAlignment.Left;
		help.color = new Color(0.9f, 0.9f, 0.6f, 0.7f);
		Cursor.visible = true;
		room.PlaySound(SoundID.SANDBOX_Overseer_Switch_To_Menu_Mode, pos, 2f, 1.3f);
	}

	public override void Update(bool eu)
	{
		base.Update(eu);
		room = room.game.cameras[0].room;
		pos = Futile.mousePosition;
		label.x = pos.x + 20f;
		label.y = pos.y;
		help.x = 20f;
		help.y = 150f;
		if (Input.GetKey(KeyCode.Y) && !yDown)
		{
			enableMatriCraft = !enableMatriCraft;
		}
		yDown = Input.GetKey(KeyCode.Y);
		string[] array = new string[11]
		{
			"morti: ",
			(!SlupAbilities.mortiFlowerValues.HasValue) ? "NULL" : (SlupAbilities.mortiFlowerValues.ToString() + " " + SlupAbilities.mortiFlowerValues.Value.Tile.ToVector2().ToString() + " room: " + SlupAbilities.mortiFlowerValues.Value.ResolveRoomName()),
			"\npyro: ",
			(!SlupAbilities.pyroFlowerValues.HasValue) ? "NULL" : (SlupAbilities.pyroFlowerValues.ToString() + " " + SlupAbilities.pyroFlowerValues.Value.Tile.ToVector2().ToString() + " room: " + SlupAbilities.pyroFlowerValues.Value.ResolveRoomName()),
			"\ndiver: ",
			(!SlupAbilities.diverFlowerValues.HasValue) ? "NULL" : (SlupAbilities.diverFlowerValues.ToString() + " " + SlupAbilities.diverFlowerValues.Value.Tile.ToVector2().ToString() + " room: " + SlupAbilities.diverFlowerValues.Value.ResolveRoomName()),
			null,
			null,
			null,
			null,
			null
		};
		array[6] = "\nmouse: " + ((Vector2)pos/*cast due to constrained. prefix*/).ToString();
		array[7] = "\n1p v2: " + ((Vector2)room.game.FirstRealizedPlayer.mainBodyChunk.pos/*cast due to constrained. prefix*/).ToString();
		array[8] = "\n1p wc: " + room.GetWorldCoordinate(room.game.FirstRealizedPlayer.mainBodyChunk.pos).ToString();
		array[9] = "\nfollow crit pos: " + ((Vector2)room.game.cameras[0].followAbstractCreature.realizedCreature.mainBodyChunk.pos/*cast due to constrained. prefix*/).ToString();
		array[10] = "\nmatri crafting enabled: " + enableMatriCraft;
		string text = "Press 'T' with devtools enabled to enable/disable the RE debug page.\r\nPress 'Y' to let Matri use Morti's crafting ability.\r\n\r\n Green tick indicates if flame dash is off cooldown or not.\r\n Values after the slugpups' names are the coordinates of their karmaflowers.\r\n ''mouse'' is the mouse's vector2 position.\r\n ''follow crit pos'' is the vector2 position of the creature the camera is following.\r\n ''matri crafting enabled'' is whenever Matri can use corpse crafting.";
		label.text = string.Concat(array);
		help.text = (room.game.consoleVisible ? "-" : text);
		if (!room.BeingViewed)
		{
			Destroy();
		}
	}

	public override void InitiateSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam)
	{
		base.InitiateSprites(sLeaser, rCam);
		sLeaser.sprites = new FSprite[3];
		sLeaser.sprites[0] = new FSprite("pixel");
		sLeaser.sprites[0].color = new Color(1f, 1f, 1f);
		sLeaser.sprites[0].scale = 10f;
		sLeaser.sprites[1] = new FSprite("batSymbol")
		{
			color = new Color(1f, 0f, 0f),
			scale = 1f
		};
		sLeaser.sprites[2] = new FSprite("Multiplayer_Star")
		{
			color = new Color(1f, 0.8f, 0f),
			scale = 1f,
			alpha = 0.7f
		};
		for (int i = 0; i < sLeaser.sprites.Length; i++)
		{
			rCam.ReturnFContainer("HUD2").AddChild(sLeaser.sprites[i]);
		}
		rCam.ReturnFContainer("HUD2").AddChild(label);
		rCam.ReturnFContainer("HUD2").AddChild(help);
	}

	public override void DrawSprites(RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
	{
		base.DrawSprites(sLeaser, rCam, timeStacker, camPos);
		Wait();
		sLeaser.sprites[0].x = Futile.mousePosition.x;
		sLeaser.sprites[0].y = Futile.mousePosition.y;
		if (room != null && room.game.cameras[0].followAbstractCreature != null && room.game.cameras[0].followAbstractCreature.realizedCreature != null)
		{
			sLeaser.sprites[1].x = room.game.cameras[0].followAbstractCreature.realizedCreature.mainBodyChunk.pos.x;
			sLeaser.sprites[1].y = room.game.cameras[0].followAbstractCreature.realizedCreature.mainBodyChunk.pos.y;
		}
		sLeaser.sprites[2].x = Futile.mousePosition.x - 25f;
		sLeaser.sprites[2].y = Futile.mousePosition.y;
		bool flag = Dash.jumpCoolDown <= 0;
		sLeaser.sprites[2].element = Futile.atlasManager.GetElementWithName(flag ? "Menu_Symbol_CheckBox" : "Multiplayer_Time");
		if (!flag && rotationwait == 0)
		{
			sLeaser.sprites[2].rotation += 90f;
			sLeaser.sprites[2].color = Color.Lerp(Color.yellow, Color.red, Dash.jumpCoolDown);
			rotationwait = 30;
		}
		if (flag)
		{
			sLeaser.sprites[2].rotation = 0f;
			sLeaser.sprites[2].color = Color.green;
			rotationwait = 0;
		}
	}

	public override void Destroy()
	{
		Cursor.visible = !room.game.rainWorld.options.fullScreen;
		room.PlaySound(SoundID.SANDBOX_Overseer_Switch_Out_Of_Menu_Mode, pos, 2f, 0.7f);
		label.RemoveFromContainer();
		help.RemoveFromContainer();
		DebugManager.dP = null;
		base.Destroy();
	}

	private static void Wait()
	{
		if (rotationwait > 0)
		{
			rotationwait--;
		}
	}
}
