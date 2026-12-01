using System;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "Start")]
internal static class StrongholdMinecartReplacementPatch
{
	private static bool Prefix(PhysGrabCart __instance)
	{
		if (MinecartReplacementAssets.IsReplacement(((Component)__instance).gameObject) || (Object)(object)((Component)__instance).GetComponent<MinecartReplacementMarker>() != (Object)null)
		{
			MinecartReplacementController.AttachIncomingReplacement(((Component)__instance).gameObject);
			return true;
		}
		if (!Plugin.IsStrongholdLevel() || ((Object)((Component)__instance).gameObject).name.IndexOf("Minecart", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return true;
		}
		MinecartReplacementController.Replace(((Component)__instance).gameObject);
		return false;
	}
}
