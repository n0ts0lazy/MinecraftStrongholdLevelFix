using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "ObjectsInCart")]
internal static class MinecartCartStoragePatch
{
	[HarmonyPrefix]
	private static bool Prefix(PhysGrabCart __instance)
	{
		return __instance.GetComponent<MinecartReplacementMarker>() == null;
	}
}
