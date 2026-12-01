using System;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(NotValuableObject), "Start")]
internal static class StrongholdLegacyMinecartInitPatch
{
    [HarmonyPrefix]
    private static bool Prefix(NotValuableObject __instance)
    {
        if (!Plugin.IsStrongholdLevel() ||
            (UnityEngine.Object)(object)__instance.physAttributePreset != (UnityEngine.Object)null)
        {
            return true;
        }

        GameObject item = __instance.gameObject;
        return item.name.IndexOf("Minecart", StringComparison.OrdinalIgnoreCase) < 0 ||
               MinecartReplacementAssets.IsReplacement(item) ||
               (UnityEngine.Object)(object)item.GetComponent<PhysGrabCart>() == (UnityEngine.Object)null;
    }
}
