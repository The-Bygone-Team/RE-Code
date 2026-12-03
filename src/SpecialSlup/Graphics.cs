using System;
using System.Collections.Generic;
using System.Linq;
using RWCustom;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup;

public class Graphics
{
	public static void OnEnable()
	{
		On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSprites;
		On.PlayerGraphics.DefaultSlugcatColor += PupColour;
		On.PlayerGraphics.DefaultBodyPartColorHex += PlayerGraphics_DefaultBodyPartColorHex;
	}

	private static List<string> PlayerGraphics_DefaultBodyPartColorHex(On.PlayerGraphics.orig_DefaultBodyPartColorHex orig, SlugcatStats.Name slugcatID)
	{
		List<string> list = new();
		if (slugcatID == SlupRegister.Pyro || slugcatID == SlupRegister.Diver || slugcatID == SlupRegister.Morti)
		{
			list.Add(Custom.colorToHex(PlayerGraphics.DefaultSlugcatColor(slugcatID)));
			list.Add((slugcatID == SlupRegister.Diver) ? "fefefe" : ((slugcatID == SlupRegister.Pyro) ? "ff0000" : "010101"));
			return list;
		}
		return orig(slugcatID);
	}

	private static Color PupColour(On.PlayerGraphics.orig_DefaultSlugcatColor orig, SlugcatStats.Name i)
	{
		if (i == SlupRegister.Morti)
		{
			return Custom.hexToColor("5b6156");
		}
		if (i == SlupRegister.Pyro)
		{
			return Custom.hexToColor("0a0000");
		}
		if (i == SlupRegister.Diver)
		{
			return Custom.hexToColor("24338a");
		}
		return orig(i);
	}

	private static void PlayerGraphics_DrawSprites(On.PlayerGraphics.orig_DrawSprites orig, PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam, float timeStacker, Vector2 camPos)
	{
		orig(self, sLeaser, rCam, timeStacker, camPos);
		if (!self.player.IsRESpup() && !(self.player.slugcatStats.name == REnums.Matri))
		{
			return;
		}
		sLeaser.sprites[3].element = Futile.atlasManager.GetElementWithName(FLUFFYHEAD(sLeaser));
		if (self.player.slugcatStats.name != REnums.Matri)
		{
			for (int i = 0; i < 8; i++)
			{
				sLeaser.sprites[i].color = PlayerGraphics.DefaultSlugcatColor(self.player.slugcatStats.name);
			}
		}
		else
		{
			if (SlupAbilities.RevivesInProg.Count > 0)
			{
				if (SlupAbilities.RevivesInProg.Count > 0 && SlupAbilities.RevivesInProg.Where(rev => rev.room == self.owner.room).Any())
				{
					self.blink = 0;
					sLeaser.sprites[9].color = Custom.HSL2RGB(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
				}
			}
			sLeaser.sprites[11].alpha = 0f;
			sLeaser.sprites[10].alpha = 0f;
		}
		if (self.player.slugcatStats.name == SlupRegister.Pyro)
		{
			sLeaser.sprites[9].color = Color.red;
		}
	}

	private static string FLUFFYHEAD(RoomCamera.SpriteLeaser sLeaser)
	{
		try
		{
			if (sLeaser.sprites[3].element.name.ToString().Length > 6)
			{
				return "HeadB" + sLeaser.sprites[3].element.name.ToString()[sLeaser.sprites[3].element.name.ToString().Length - 2] + sLeaser.sprites[3].element.name.ToString()[sLeaser.sprites[3].element.name.ToString().Length - 1];
			}
			return "HeadB" + sLeaser.sprites[3].element.name.ToString()[sLeaser.sprites[3].element.name.ToString().Length - 1];
		}
		catch (Exception obj)
		{
			Plugin.Log("EXCEPTION FROM FLUFFYHEAD (method): ", obj);
			return "HeadA0";
		}
	}
}
