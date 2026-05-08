using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnlimitedRoach.Core;

namespace UnlimitedRoach;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
public sealed class Plugin : BaseUnityPlugin
{
    public const string PLUGIN_GUID = "com.prideunique.unlimitedroach";
    public const string PLUGIN_NAME = "UnlimitedRoach";
    public const string PLUGIN_VERSION = "1.0.1";

    internal new static ManualLogSource Logger { get; private set; } = null!;

    private Harmony harmony = null;
    
    private void Awake()
    {
        Logger = base.Logger;
        gameObject.hideFlags = HideFlags.HideAndDontSave;
        
        harmony = new Harmony(PLUGIN_GUID);
        
        foreach (var type in typeof(Plugin).Assembly.GetTypes())
        {
            if (type.GetCustomAttribute<PatchOnEntryAttribute>() != null)
                harmony.PatchAll(type);
        }
        
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
            return;

        if (CL_AssetManager.instance == null || !CL_AssetManager.instance.initialized)
            return;
        
        var fullCombinedAssetDatabase = CL_AssetManager.GetFullCombinedAssetDatabase();
        if (fullCombinedAssetDatabase == null)
            return;

        List<GamemodeSetting> gamemodeSettings = [];
        
        foreach (var gamemodeAsset in fullCombinedAssetDatabase.gamemodeAssets)
        {
            foreach (var gamemodeSetting in gamemodeAsset.gamemodeSettings)
            {
                if (!gamemodeSettings.Contains(gamemodeSetting))
                    gamemodeSettings.Add(gamemodeSetting);
            }
        }

        GamemodeSetting unlimitedRoachesSetting = null;
        GamemodeSetting competitiveModeSetting = null;
        
        foreach (var gamemodeSetting in gamemodeSettings)
        {
            if (gamemodeSetting.id == "unlimited")
            {
                unlimitedRoachesSetting = gamemodeSetting;
            }
            else if (gamemodeSetting.id == "competitive")
            {
                competitiveModeSetting = gamemodeSetting;
            }
        }

        if (unlimitedRoachesSetting == null || competitiveModeSetting == null)
            return;
        
        var campaignUnlimitedRoachesSetting = Instantiate(unlimitedRoachesSetting);
        campaignUnlimitedRoachesSetting.unlock = competitiveModeSetting.unlock;
        
        var campaignGM = CL_AssetManager.GetGamemodeAsset("Campaign");
        var chimneyGM = CL_AssetManager.GetGamemodeAsset(" Chimney");
        var chimneyGM2 = CL_AssetManager.GetGamemodeAsset("Chimney");

        if (campaignGM != null)
        {
            if (campaignGM.gamemodeSettings.All(gamemodeSetting => gamemodeSetting.id != "unlimited"))
            {
                campaignGM.gamemodeSettings.Add(campaignUnlimitedRoachesSetting);
                Debug.Log("[UnlimitedRoach] Added unlimited roaches game mode to campaign");
            }

        }

        if (chimneyGM != null)
        {
            if (chimneyGM.gamemodeSettings.All(gamemodeSetting => gamemodeSetting.id != "unlimited"))
            {
                chimneyGM.gamemodeSettings.Add(unlimitedRoachesSetting);
                Debug.Log("[UnlimitedRoach] Added unlimited roaches game mode to chimney");
            }
        }
        
        if (chimneyGM2 != null)
        {
            if (chimneyGM2.gamemodeSettings.All(gamemodeSetting => gamemodeSetting.id != "unlimited"))
            {
                chimneyGM2.gamemodeSettings.Add(unlimitedRoachesSetting);
                Debug.Log("[UnlimitedRoach] Added unlimited roaches game mode to chimney");
            }
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        var campaignGM = CL_AssetManager.GetGamemodeAsset("Campaign");
        var chimneyGM = CL_AssetManager.GetGamemodeAsset(" Chimney");
        var chimneyGM2 = CL_AssetManager.GetGamemodeAsset("Chimney");
        
        if (campaignGM != null)
        {
            campaignGM.gamemodeSettings.RemoveAll(gmSetting => gmSetting.id == "unlimited");
        }

        if (chimneyGM != null)
        {
            chimneyGM.gamemodeSettings.RemoveAll(gmSetting => gmSetting.id == "unlimited");
        }
        
        if (chimneyGM2 != null)
        {
            chimneyGM2.gamemodeSettings.RemoveAll(gmSetting => gmSetting.id == "unlimited");
        }
        
        harmony?.UnpatchSelf();
    }
}
