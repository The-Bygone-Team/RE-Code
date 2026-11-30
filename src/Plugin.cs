using System;
using BepInEx;
using Fisobs.Core;
using Newtonsoft.Json;
using RWCustom;
using The_Matriarch.Critobs.normalfish;
using The_Matriarch.Critobs.SillyLizard;
using The_Matriarch.REDebug;
using The_Matriarch.RERoomSpecificScript;
using The_Matriarch.SpecialSlup;

namespace The_Matriarch;

[BepInPlugin(MOD_ID, MOD_ID, "0.7.2")]
[BepInDependency("slime-cubed.slugbase")]
[BepInDependency("customslugcatutils", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("io.github.dual.fisobs")]
public class Plugin : BaseUnityPlugin
{
	private const string MOD_ID = "reclaimingentropy";

	public static BepInEx.Logging.ManualLogSource l;

	private bool IsInit = false;

	public static readonly SlugcatStats.Name Matri = new("matriarch");

	public void OnEnable()
	{
		l = Logger;
		try
		{
			EnableReclaimingEntropy();
		}
		catch (Exception e)
		{
			Logger.LogError("Reclaiming Entropy failed to initialize: " + e);
		}
// A RACNDOM CHANGE
		try
		{
			MotherMod.Plugin.OnEnable(Logger);
		}
		catch (Exception e)
		{
			Logger.LogError("Mother failed to initialize: " + e);
		}
	}

	private void EnableReclaimingEntropy()
	{
		On.RainWorld.OnModsInit += RainWorld_OnModsInit;
		SaveManager.OnEnable();
		MatriRoomSpecifics.OnEnable();
		Saving.OnEnable();
		DiverControl.OnEnable();
		SlupAbilities.OnEnable();
		DebugManager.OnEnable();
		Graphics.OnEnable();
		DeathFlowerGeneralStuff.OnEnable();
		Content.Register(new nfCritob());
		Content.Register(new SillyLizardCritob());
		GraphicStuff.Rot.Register();
	}

	private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
	{
		orig(self);
		if (!IsInit)
		{
			Log("Reclaiming Entropy has woken up!");
			IsInit = true;
		}
	}

	public static void Log(string m)
	{
		Custom.LogImportant("[reclaimingentropy]", m);
	}

	public static void Log(string f, object obj)
	{
		Log(f + " + " + (JsonConvert.SerializeObject(obj, Formatting.Indented, new JsonSerializerSettings
		{
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore
		}) ?? ""));
	}
}
