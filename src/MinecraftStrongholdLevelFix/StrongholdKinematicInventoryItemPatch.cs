using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch]
internal static class StrongholdKinematicInventoryItemPatch
{
	[HarmonyPatch(typeof(Rigidbody), "velocity", MethodType.Setter)]
	[HarmonyPrefix]
	private static bool LinearVelocityPrefix(Rigidbody __instance)
	{
		return !IsLegacyStrongholdInventoryBody(__instance);
	}

	[HarmonyPatch(typeof(Rigidbody), "angularVelocity", MethodType.Setter)]
	[HarmonyPrefix]
	private static bool AngularVelocityPrefix(Rigidbody __instance)
	{
		return !IsLegacyStrongholdInventoryBody(__instance);
	}

	[HarmonyPatch(typeof(Rigidbody), "linearVelocity", MethodType.Setter)]
	[HarmonyPrefix]
	private static bool LinearVelocityCurrentPrefix(Rigidbody __instance)
	{
		return !IsLegacyStrongholdInventoryBody(__instance);
	}

	private static bool IsLegacyStrongholdInventoryBody(Rigidbody body)
	{
		if (Plugin.IsStrongholdLevel() && body.isKinematic)
		{
			return (Object)(object)((Component)body).GetComponent<ItemEquippable>() != (Object)null;
		}
		return false;
	}
}
