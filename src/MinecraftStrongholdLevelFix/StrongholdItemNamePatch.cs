using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// R.E.P.O. 0.5 caches localized names in ItemAttributes.Awake rather than
// calling GetItemNameLocalized. Prefix the cache refresh before it reads a
// missing or incompatible localized Item reference on these legacy prefabs.
[HarmonyPatch(typeof(ItemAttributes), "RefreshLocalizations")]
internal static class StrongholdItemNamePatch
{
	[HarmonyPrefix]
	private static bool Prefix(ItemAttributes __instance, ref string ___cachedItemName)
	{
		GameObject itemObject = __instance.gameObject;
		if (MinecartReplacementAssets.IsReplacement(itemObject) || itemObject.GetComponent<MinecartReplacementMarker>() != null)
		{
			___cachedItemName = "Minecart";
			return false;
		}
		if (GoldenAppleLocalization.IsAffectedPrefab(itemObject.name))
		{
			___cachedItemName = GoldenAppleLocalization.DisplayName;
			return false;
		}
		return true;
	}
}
