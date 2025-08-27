using BepInEx;
using BepInEx.Unity.IL2CPP;
using DailyRates.Core;
using DailyRates.Patches;
using HarmonyLib;
using ProjectM;

namespace DailyRates;
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.agitoreiken.localization")]
[BepInDependency("com.agitoreiken.commands")]
public class Plugin : BasePlugin
{
    public static Plugin Instance;
    public static Harmony _harmony;

    public override void Load()
    {
        Instance = this;
        _harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
        _harmony.PatchAll(typeof(LoadPersistenceSystem_OnUpdate).Assembly);

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} version {MyPluginInfo.PLUGIN_VERSION} is loading...");
        Localization.Plugin.Instance.API.RegisterPlugin(MyPluginInfo.PLUGIN_GUID,
            $"{Paths.ConfigPath}/{MyPluginInfo.PLUGIN_GUID}");
    }

    public override bool Unload()
    {
        return true;
    } 
}

