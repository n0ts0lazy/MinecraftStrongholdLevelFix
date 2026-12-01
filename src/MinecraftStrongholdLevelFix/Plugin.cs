using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[BepInPlugin("nezzy.MinecraftStrongholdLevelFix", "Minecraft Stronghold Level Fix", "0.4.0")]
[BepInDependency("MinecraftStrongholdLevel", (BepInDependency.DependencyFlags)1)]
[BepInDependency("REPOLib", (BepInDependency.DependencyFlags)1)]
public sealed class Plugin : BaseUnityPlugin
{
	internal static ManualLogSource Log { get; private set; }

	private void Awake()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Log = Logger;
		Application.quitting += StrongholdIconTextureCleanup.OnQuitting;
		MinecartReplacementAssets.Load(Info.Location);
		var harmony = new Harmony(Info.Metadata.GUID);
		int installed = 0;
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes().Where(type => type.IsDefined(typeof(HarmonyPatch), false)))
		{
			try
			{
				harmony.CreateClassProcessor(type).Patch();
				installed++;
			}
			catch (Exception exception)
			{
				Log.LogError($"Failed to install {type.Name}: {exception}");
			}
		}
		Log.LogInfo($"Installed {installed} Stronghold patch classes.");
	}

	private void OnDestroy()
	{
		Application.quitting -= StrongholdIconTextureCleanup.OnQuitting;
	}

	internal static bool IsStrongholdLevel()
	{
		if ((Object)(object)RunManager.instance != (Object)null && (Object)(object)RunManager.instance.levelCurrent != (Object)null)
		{
			return ((Object)RunManager.instance.levelCurrent).name.IndexOf("Stronghold", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	[Conditional("DEBUG")]
	internal static void DebugLog(string message)
	{
		Log.LogInfo((object)message);
	}
}
