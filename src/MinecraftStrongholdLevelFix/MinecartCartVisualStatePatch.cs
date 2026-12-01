using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "StateSwitch")]
internal static class MinecartCartVisualStatePatch
{
	[HarmonyPrefix]
	private static bool Prefix(PhysGrabCart __instance)
	{
		return (Object)(object)((Component)__instance).GetComponent<MinecartReplacementMarker>() == (Object)null;
	}
}
