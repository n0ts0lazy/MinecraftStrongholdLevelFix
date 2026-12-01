using System;
using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "Start")]
internal static class StrongholdMinecartReplacementPatch
{
	private static bool Prefix(PhysGrabCart __instance)
	{
		if (MinecartReplacementAssets.IsReplacement(__instance.gameObject) || __instance.GetComponent<MinecartReplacementMarker>() != null)
		{
			MinecartReplacementController.AttachIncomingReplacement(__instance.gameObject);
			return true;
		}
		if (!Plugin.IsStrongholdLevel() || __instance.gameObject.name.IndexOf("Minecart", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return true;
		}
		MinecartReplacementController.Replace(__instance.gameObject);
		return false;
	}
}
