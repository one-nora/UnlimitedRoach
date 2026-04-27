using HarmonyLib;
using UnlimitedRoach.Core;

namespace UnlimitedRoach.Patches;

[PatchOnEntry]
[HarmonyPatch]
public class CL_GameManagerPatch
{
    [HarmonyPatch(typeof(CL_GameManager), nameof(CL_GameManager.AreAchievementsAllowed)), HarmonyPrefix]
    private static bool CL_GameManagerAreAchievementsAllowed(CL_GameManager __instance, ref bool __result)
    {
        if (CL_GameManager.gamemode == null)
            return true;
        
        var isCampaign = CL_GameManager.gamemode.gamemodeName == "Campaign";
        var isChimney = CL_GameManager.gamemode.gamemodeName == " Chimney" || CL_GameManager.gamemode.gamemodeName == "Chimney";
        var hasUnlimited =  CL_GameManager.gamemode.HasActiveSetting("unlimited");

        if ((isCampaign || isChimney) && hasUnlimited)
        {
            //Debug.Log("[UnlimitedRoach] Blocking achievements");
            __result = false;
            return false;
        }

        return true;
    }
}