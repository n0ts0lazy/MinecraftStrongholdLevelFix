using System;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(AudioSource), "Play", new Type[] { })]
internal static class StrongholdEmptyAudioPatch
{
	private static bool Prefix(AudioSource __instance)
	{
		if (Plugin.IsStrongholdLevel())
		{
			return (Object)(object)__instance.clip != (Object)null;
		}
		return true;
	}
}
