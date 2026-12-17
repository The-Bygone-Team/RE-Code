using BepInEx;
using Fisobs.Core;
using Newtonsoft.Json;
using RWCustom;
using System;

namespace ReclaimingEntropy;

[BepInPlugin(MOD_ID, MOD_ID, "0.7.2")]
[BepInDependency("slime-cubed.slugbase")]
[BepInDependency("customslugcatutils", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("io.github.dual.fisobs")]
public partial class Plugin : BaseUnityPlugin
{
	private const string MOD_ID = "reclaimingentropy";

	public static BepInEx.Logging.ManualLogSource l;

	private bool IsInit = false;

    public void OnEnable()
	{
		l = Logger;

        On.RainWorld.OnModsInit += RainWorld_OnModsInit;

        try
        {
			EnableReclaimingEntropy();
		}
		catch (Exception e)
		{
			Logger.LogError("Reclaiming Entropy failed to initialize: " + e);
		}

		try
		{
            EnableMother();
		}
		catch (Exception e)
		{
			Logger.LogError("Mother failed to initialize: " + e);
		}
	}

	private void EnableReclaimingEntropy()
	{
		Matriarch.SaveManager.OnEnable();
		RERoomSpecificScript.MatriRoomSpecifics.OnEnable();
		SpecialSlup.Saving.OnEnable();
		SpecialSlup.DiverControl.OnEnable();
        SpecialSlup.SlupAbilities.OnEnable();
		REDebug.DebugManager.OnEnable();
        SpecialSlup.Graphics.OnEnable();
        SpecialSlup.DeathFlowerGeneralStuff.OnEnable();
		Content.Register(new Critobs.normalfish.nfCritob());
		Content.Register(new Critobs.SillyLizard.SillyLizardCritob());
		GraphicStuff.Rot.Register();

		AntiGravHooks.Register();
	}

    private void EnableMother()
    {
        if (!ExtEnumBase.TryParse(typeof(SoundID), BREATH_SOUND, false, out _))
        {
            new SoundID(BREATH_SOUND, register: true);
        }

        //On.RainWorld.OnModsInit += Extras.WrapInit(LoadResources);

        Mother.StaminaSystem.Register();
        Mother.StaminaHud.Register();
        Mother.PredatorAI.Register();
        Mother.MotherSprites.Register();
        Mother.CravingsSystem.Register();
        On.Lizard.ctor += Lizard_ctor;
        Mother.MotherHooks.Register();
        Mother.MotherSaveStuff.Register();
    }

    private void RainWorld_OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
	{
		orig(self);
		if (!IsInit)
		{
			Log("Reclaiming Entropy has woken up!");
            SlideShowManager.Register();
            IsInit = true;

			try
			{
				LoadResources(self);
				Log("Mother has woken up!");
			}catch(Exception e)
			{
				Debug.LogError("Mother init failed");
				Debug.LogException(e);
			}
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
