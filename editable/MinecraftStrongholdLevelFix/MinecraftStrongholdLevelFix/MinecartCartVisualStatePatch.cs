using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "StateSwitch")]
internal static class MinecartCartVisualStatePatch
{
	[HarmonyPrefix]
	private static bool Prefix(PhysGrabCart __instance)
	{
		return __instance.GetComponent<MinecartReplacementMarker>() == null;
	}
}
