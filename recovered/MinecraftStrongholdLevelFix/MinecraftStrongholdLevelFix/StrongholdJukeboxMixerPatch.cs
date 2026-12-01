using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch]
internal static class StrongholdJukeboxMixerPatch
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		Type type = AccessTools.TypeByName("REPOLib.Extensions.AudioSourceExtensions");
		MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "FixAudioMixerGroup", new Type[1] { typeof(AudioSource) }));
		MethodInfo sourceAndObject = ((type == null) ? null : AccessTools.Method(type, "FixAudioMixerGroup", new Type[2]
		{
			typeof(AudioSource),
			typeof(GameObject)
		}));
		if (methodInfo != null)
		{
			yield return methodInfo;
		}
		if (sourceAndObject != null)
		{
			yield return sourceAndObject;
		}
	}

	private static bool Prefix(AudioSource __0)
	{
		if (__0.outputAudioMixerGroup != null || !IsLegacyJukeboxAudio(__0))
		{
			return true;
		}
		AudioSource[] array = Resources.FindObjectsOfTypeAll<AudioSource>();
		foreach (AudioSource audioSource in array)
		{
			if (audioSource.outputAudioMixerGroup != null && audioSource.outputAudioMixerGroup.name == "Sound Effects")
			{
				__0.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
				return false;
			}
		}
		return true;
	}

	private static bool IsLegacyJukeboxAudio(AudioSource source)
	{
		Transform transform = source.transform;
		while (transform != null)
		{
			if (transform.name == "Valuable Jukebox 13" || transform.name == "Valuable Jukebox Cat" || transform.name == "Valuable Jukebox OS")
			{
				return true;
			}
			transform = transform.parent;
		}
		return false;
	}
}
