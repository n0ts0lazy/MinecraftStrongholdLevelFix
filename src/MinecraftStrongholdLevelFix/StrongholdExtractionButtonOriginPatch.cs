using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(ExtractionPoint), "Start")]
internal static class StrongholdExtractionButtonOriginPatch
{
	[HarmonyPrefix]
	private static void Prefix(ExtractionPoint __instance)
	{
		if (Plugin.IsStrongholdLevel() && __instance.buttonDenyTransform)
		{
			NormalizePivot(__instance.buttonDenyTransform);
		}
	}

	internal static void NormalizePivot(Transform pivot)
	{
		// Native denial animation writes local (0, 0, animatedZ). The original
		// Stronghold prefab instead stores a permanent offset on this empty pivot.
		// Move that offset into the existing children, preserving their world pose,
		// before Start caches the button position used by the native press logic.
		var positions = new Vector3[pivot.childCount];
		for (int i = 0; i < positions.Length; i++)
		{
			positions[i] = pivot.GetChild(i).position;
		}
		pivot.localPosition = Vector3.zero;
		for (int i = 0; i < positions.Length; i++)
		{
			pivot.GetChild(i).position = positions[i];
		}
	}
}
