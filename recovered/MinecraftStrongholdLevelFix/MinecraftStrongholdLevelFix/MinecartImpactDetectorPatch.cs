using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "OnCollisionStay")]
internal static class MinecartImpactDetectorPatch
{
	[HarmonyPrefix]
	private static bool Prefix(PhysGrabObjectImpactDetector __instance, Collision __0)
	{
		if (__instance.GetComponent<MinecartReplacementMarker>() != null)
		{
			return false;
		}
		if (__0 != null)
		{
			return __0.collider.GetComponentInParent<MinecartReplacementMarker>() == null;
		}
		return true;
	}
}
