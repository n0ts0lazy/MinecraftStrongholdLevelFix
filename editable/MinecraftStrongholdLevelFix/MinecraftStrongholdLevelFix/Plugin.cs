using System;
using System.Diagnostics;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[BepInPlugin("nezzy.MinecraftStrongholdLevelFix", "Minecraft Stronghold Level Fix", "0.3.0")]
[BepInDependency("MinecraftStrongholdLevel", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("REPOLib", BepInDependency.DependencyFlags.HardDependency)]
public sealed class Plugin : BaseUnityPlugin
{
	internal static ManualLogSource Log { get; private set; }

	private void Awake()
	{
		Log = base.Logger;
		MinecartReplacementAssets.Load(base.Info.Location);
		new Harmony(base.Info.Metadata.GUID).PatchAll();
	}

	internal static bool IsStrongholdLevel()
	{
		if (RunManager.instance != null && RunManager.instance.levelCurrent != null)
		{
			return RunManager.instance.levelCurrent.name.IndexOf("Stronghold", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	[Conditional("DEBUG")]
	internal static void DebugLog(string message)
	{
		Log.LogInfo(message);
	}
}
