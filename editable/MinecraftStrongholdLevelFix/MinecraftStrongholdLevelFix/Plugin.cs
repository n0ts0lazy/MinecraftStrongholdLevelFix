using System;
using System.Diagnostics;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[BepInPlugin("nezzy.MinecraftStrongholdLevelFix", "Minecraft Stronghold Level Fix", "0.1.0")]
[BepInDependency("MinecraftStrongholdLevel", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("REPOLib", BepInDependency.DependencyFlags.HardDependency)]
public sealed class Plugin : BaseUnityPlugin
{
	internal static ManualLogSource Log { get; private set; }

	internal static GameObject? MinecartVisualPrefab { get; private set; }

	internal static AssetBundle? StrongholdLoadingBundle { get; private set; }

	private void Awake()
	{
		Log = base.Logger;
		LoadMinecartVisual();
		LoadStrongholdLoadingBundle();
		new Harmony(base.Info.Metadata.GUID).PatchAll();
	}

	private void LoadMinecartVisual()
	{
		string directoryName = Path.GetDirectoryName(base.Info.Location);
		string text = ((directoryName == null) ? null : Path.Combine(directoryName, "stronghold_minecart_visual"));
		if (text == null || !File.Exists(text))
		{
			Log.LogError("Minecart visual bundle is missing; Small Cart will keep its vanilla appearance.");
			return;
		}
		AssetBundle assetBundle = AssetBundle.LoadFromFile(text);
		MinecartVisualPrefab = ((assetBundle == null) ? null : assetBundle.LoadAsset<GameObject>("StrongholdMinecartVisual"));
		if (MinecartVisualPrefab == null)
		{
			Log.LogError("Minecart visual prefab could not be loaded from its bundle.");
		}
	}

	private void LoadStrongholdLoadingBundle()
	{
		string directoryName = Path.GetDirectoryName(base.Info.Location);
		string text = ((directoryName == null) ? null : Path.Combine(directoryName, "stronghold_loading_sprites"));
		StrongholdLoadingBundle = ((text == null) ? null : AssetBundle.LoadFromFile(text));
		if (StrongholdLoadingBundle == null)
		{
			Log.LogError("Stronghold loading-sprite bundle is missing or invalid.");
		}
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
