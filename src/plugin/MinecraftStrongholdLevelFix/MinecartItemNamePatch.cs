using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(ItemAttributes), "GetItemNameLocalized")]
internal static class MinecartItemNamePatch
{
	[HarmonyPrefix]
	private static bool Prefix(ItemAttributes __instance, ref string __result)
	{
		if ((Object)(object)((Component)__instance).GetComponent<MinecartReplacementMarker>() == (Object)null)
		{
			return true;
		}
		__result = "Minecart";
		return false;
	}
}
