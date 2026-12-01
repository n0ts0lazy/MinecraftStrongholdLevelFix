using System;
using System.Reflection;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch]
internal static class StrongholdWeaponPhotonRepairPatch
{
	private static MethodBase? TargetMethod()
	{
		return AccessTools.Method(typeof(PhotonView), "Awake", (Type[])null, (Type[])null);
	}

	private static void Prefix(PhotonView __instance)
	{
		if (IsAffectedWeapon(((Object)((Component)__instance).gameObject).name))
		{
			__instance.ObservedComponents.RemoveAll((Component component) => component is ItemMelee);
		}
	}

	private static bool IsAffectedWeapon(string name)
	{
		if (!name.StartsWith("MC Item Iron Pickaxe", StringComparison.Ordinal) && !name.StartsWith("MC Item Iron Sword", StringComparison.Ordinal))
		{
			return name.StartsWith("MC Item Diamond Sword", StringComparison.Ordinal);
		}
		return true;
	}
}
