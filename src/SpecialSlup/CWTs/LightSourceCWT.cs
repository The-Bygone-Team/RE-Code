using System.Runtime.CompilerServices;
using UnityEngine;

namespace ReclaimingEntropy.SpecialSlup.CWTs;

public static class LightSourceCWT
{
	public class DiverLight
	{
		public LightSource light { get; set; }

		public Color color { get; set; }

		public Color deadColor { get; set; }

		public bool inDeadState { get; set; }
	}

	public static readonly ConditionalWeakTable<Player, DiverLight> diverLightCWT = new();

	public static void AddLight(this Player self)
	{
		diverLightCWT.Remove(self);
		DiverLight diverLight = new();
		diverLight.color = PlayerGraphics.SlugcatColor(self.slugcatStats.name);
		diverLight.deadColor = Color.Lerp(diverLight.color, Color.grey, 0.2f);
		diverLight.inDeadState = self.dead;
		diverLight.light = new LightSource(self.firstChunk.pos, environmentalLight: false, diverLight.color, self);
		diverLight.light.color = (self.dead ? diverLight.deadColor : diverLight.color);
		diverLight.light.alpha = 0.7f;
		diverLight.light.rad = 0.1f;
		diverLight.light.affectedByPaletteDarkness = 0.5f;
		self.room.AddObject(diverLight.light);
		diverLightCWT.Add(self, diverLight);
		while (diverLight.light.rad != 350f)
		{
			diverLight.light.rad = Mathf.Lerp(diverLight.light.rad, 350f, diverLight.light.rad / 350f * 2f);
		}
	}

	public static void RemoveLight(this Player self, bool fadeOut)
	{
		diverLightCWT.TryGetValue(self, out var value);
		if (fadeOut && value.light != null)
		{
			while (value.light.alpha > 0.05f)
			{
				value.light.alpha = Mathf.Lerp(value.light.alpha, 0f, value.light.alpha / 0.5f);
			}
		}
		value.light = null;
		diverLightCWT.Remove(self);
	}

	public static void DeadBehav(this Player self, DiverLight light)
	{
		if (self.dead && light.light != null)
		{
			light.light.color = light.deadColor;
			light.light.alpha -= 0.2f;
			light.inDeadState = true;
		}
	}

	public static void ReviveBehav(this Player self, DiverLight light)
	{
		if (!self.dead && light.light != null)
		{
			light.light.color = light.color;
			light.light.alpha += 0.2f;
			light.inDeadState = false;
		}
	}

	public static void RemoveLightSourceOnRoomChange(Player self, DiverLight lightSource)
	{
		if (lightSource != null && lightSource.light != null && self != null && (lightSource.light.slatedForDeletetion || lightSource.light.room != self.room || (self.room != null && self.room.shelterDoor != null && self.room.shelterDoor.IsClosing)))
		{
			self.RemoveLight(fadeOut: false);
		}
	}
}
