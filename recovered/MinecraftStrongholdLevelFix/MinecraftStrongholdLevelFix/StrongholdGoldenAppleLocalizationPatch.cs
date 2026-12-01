using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(ItemAttributes), "GetItemNameLocalized")]
internal static class StrongholdGoldenAppleLocalizationPatch
{
	[HarmonyPrefix]
	private static bool Prefix(ItemAttributes __instance, ref string __result)
	{
		if (!Plugin.IsStrongholdLevel() || !GoldenAppleLocalization.IsAffectedPrefab(__instance.gameObject.name))
		{
			return true;
		}
		__result = "Golden Apple";
		return false;
	}
}
