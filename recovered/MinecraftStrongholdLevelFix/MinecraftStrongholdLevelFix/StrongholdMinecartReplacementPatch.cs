using System;
using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "Start")]
internal static class StrongholdMinecartReplacementPatch
{
	private static bool Prefix(PhysGrabCart __instance)
	{
		if (__instance.GetComponent<MinecartReplacementMarker>() != null)
		{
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
