using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "OnCollisionStay")]
internal static class MinecartImpactDetectorPatch
{
	[HarmonyPrefix]
	private static bool Prefix(PhysGrabObjectImpactDetector __instance, Collision __0)
	{
		if ((Object)(object)((Component)__instance).GetComponent<MinecartReplacementMarker>() != (Object)null)
		{
			return false;
		}
		if (__0 != null)
		{
			return (Object)(object)((Component)__0.collider).GetComponentInParent<MinecartReplacementMarker>() == (Object)null;
		}
		return true;
	}
}
