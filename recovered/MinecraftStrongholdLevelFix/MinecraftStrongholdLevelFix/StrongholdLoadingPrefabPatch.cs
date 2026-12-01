using System;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(LoadingUI), "LevelAnimationStart")]
internal static class StrongholdLoadingPrefabPatch
{
	private static void Prefix()
	{
		Level level = ((LevelGenerator.Instance == null) ? null : LevelGenerator.Instance.Level);
		AssetBundle strongholdLoadingBundle = Plugin.StrongholdLoadingBundle;
		if (!(level == null) && !(strongholdLoadingBundle == null) && level.NarrativeName.IndexOf("Stronghold", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			level.LoadingGraphic01.SetPrefab(strongholdLoadingBundle, "level stronghold2 01");
			level.LoadingGraphic02.SetPrefab(strongholdLoadingBundle, "level stronghold2 02");
			level.LoadingGraphic03.SetPrefab(strongholdLoadingBundle, "level stronghold2 03");
		}
	}
}
