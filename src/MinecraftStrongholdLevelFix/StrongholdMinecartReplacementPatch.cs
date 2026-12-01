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
			// The Unity 2022 prefab's cart-mode assets have empty localization table
			// references in the updated game. Native Start uses fallback text for nulls.
			__instance.localizedCartModeStrong = null;
			__instance.localizedCartModeWeak = null;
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
