using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(ItemAttributes), "GetItemNameLocalized")]
internal static class MinecartItemNamePatch
{
	[HarmonyPrefix]
	private static bool Prefix(ItemAttributes __instance, ref string __result)
	{
		if (__instance.GetComponent<MinecartReplacementMarker>() == null)
		{
			return true;
		}
		__result = "Minecart";
		return false;
	}
}
