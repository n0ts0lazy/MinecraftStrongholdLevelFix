using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(ItemAttributes), "GetItemNameLocalized")]
internal static class StrongholdGoldenAppleLocalizationPatch
{
	[HarmonyPrefix]
	private static bool Prefix(ItemAttributes __instance, ref string __result)
	{
		if (!Plugin.IsStrongholdLevel() || !GoldenAppleLocalization.IsAffectedPrefab(((Object)((Component)__instance).gameObject).name))
		{
			return true;
		}
		__result = "Golden Apple";
		return false;
	}
}
