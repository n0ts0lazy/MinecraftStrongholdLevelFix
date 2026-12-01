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
		MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "FixAudioMixerGroup", new Type[1] { typeof(AudioSource) }, (Type[])null));
		MethodInfo sourceAndObject = ((type == null) ? null : AccessTools.Method(type, "FixAudioMixerGroup", new Type[2]
		{
			typeof(AudioSource),
			typeof(GameObject)
		}, (Type[])null));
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
		if ((Object)(object)__0.outputAudioMixerGroup != (Object)null || !IsLegacyJukeboxAudio(__0))
		{
			return true;
		}
		AudioSource[] array = Resources.FindObjectsOfTypeAll<AudioSource>();
		foreach (AudioSource val in array)
		{
			if ((Object)(object)val.outputAudioMixerGroup != (Object)null && ((Object)val.outputAudioMixerGroup).name == "Sound Effects")
			{
				__0.outputAudioMixerGroup = val.outputAudioMixerGroup;
				return false;
			}
		}
		return true;
	}

	private static bool IsLegacyJukeboxAudio(AudioSource source)
	{
		Transform val = ((Component)source).transform;
		while ((Object)(object)val != (Object)null)
		{
			if (((Object)val).name == "Valuable Jukebox 13" || ((Object)val).name == "Valuable Jukebox Cat" || ((Object)val).name == "Valuable Jukebox OS")
			{
				return true;
			}
			val = val.parent;
		}
		return false;
	}
}
