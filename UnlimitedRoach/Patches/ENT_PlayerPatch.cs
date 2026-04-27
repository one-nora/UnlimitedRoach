using HarmonyLib;
using UnlimitedRoach.Core;

namespace UnlimitedRoach.Patches;

[PatchOnEntry]
[HarmonyPatch]
public class ENT_PlayerPatch
{
    [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.AchievementCheck)), HarmonyPrefix]
    private static bool ENT_PlayerAchievementCheck(ENT_Player __instance)
    {
        if (CL_GameManager.gamemode == null)
            return true;
        
        var isCampaign = CL_GameManager.gamemode.gamemodeName == "Campaign";
        var isChimney = CL_GameManager.gamemode.gamemodeName == " Chimney" || CL_GameManager.gamemode.gamemodeName == "Chimney";
        var hasUnlimited =  CL_GameManager.gamemode.HasActiveSetting("unlimited");

        if ((isCampaign || isChimney) && hasUnlimited)
        {
            //Debug.Log("[UnlimitedRoach] Blocking player achievements");
            return false;
        }

        return true;
    }
}