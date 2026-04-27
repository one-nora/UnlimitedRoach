using HarmonyLib;
using UnityEngine;
using UnlimitedRoach.Core;

namespace UnlimitedRoach.Patches;

[PatchOnEntry]
[HarmonyPatch]
public class M_GamemodePatch
{
    [HarmonyPatch(typeof(M_Gamemode), nameof(M_Gamemode.Finish)), HarmonyPrefix]
    private static bool M_GamemodeFinish(M_Gamemode __instance)
    {
        var isCampaign = __instance.gamemodeName == "Campaign";
        var isChimney = __instance.gamemodeName == " Chimney" || __instance.gamemodeName == "Chimney";
        var hasUnlimited = __instance.HasActiveSetting("unlimited");

        if ((isCampaign || isChimney) && hasUnlimited)
        {
            Debug.Log("[UnlimitedRoach] Blocking leaderboard submission");
            return false;
        }

        return true;
    }
}