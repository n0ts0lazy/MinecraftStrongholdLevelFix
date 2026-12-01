using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// Combine three of the previous two-block bands into one displayed floor.
[HarmonyPatch(typeof(Map), nameof(Map.GetLayerParent))]
internal static class StrongholdMapResolutionPatch
{
	[HarmonyPrefix]
	private static void Prefix(ref float ___LayerHeight, ref float _positionY)
	{
		Configure(ref ___LayerHeight);
		_positionY = AlignHeight(_positionY);
	}

	internal static float AlignHeight(float height)
	{
		// Authored block surfaces are n + 0.5. Keep the native 0.1 tolerance
		// relative to those surfaces instead of cutting a floor at n + 0.9.
		// In particular, the truck marker (2.67) and deck (2.984) belong together.
		return Plugin.IsStrongholdLevel() ? height - 0.5f : height;
	}

	internal static void Configure(ref float layerHeight)
	{
		if (Plugin.IsStrongholdLevel()) layerHeight = 6f;
	}

	internal static Vector3 DisplayPosition(Vector3 position)
	{
		// Compact adjacent previews to -0.4/-0.6 at native map scale 0.1,
		// independently of six-unit world grouping. Their masks and markers follow
		// the same native layer transform; preserve the below/above ordering.
		if (Plugin.IsStrongholdLevel()) position.y *= 2f / 6f;
		return position;
	}
}

[HarmonyPatch(typeof(Map), "Update")]
internal static class StrongholdMapDisplayDepthPatch
{
	[HarmonyTranspiler]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		var result = new List<CodeInstruction>();
		var positionMethod = typeof(Map).GetMethod(nameof(Map.GetLayerPosition), new[] { typeof(int) })
			?? throw new MissingMethodException(typeof(Map).FullName, nameof(Map.GetLayerPosition));
		var depthMethod = typeof(StrongholdMapResolutionPatch).GetMethod(nameof(StrongholdMapResolutionPatch.DisplayPosition), BindingFlags.Static | BindingFlags.NonPublic)
			?? throw new MissingMethodException(typeof(StrongholdMapResolutionPatch).FullName, nameof(StrongholdMapResolutionPatch.DisplayPosition));
		int changed = 0;
		foreach (CodeInstruction instruction in instructions)
		{
			result.Add(instruction);
			if (instruction.Calls(positionMethod))
			{
				result.Add(new CodeInstruction(OpCodes.Call, depthMethod));
				changed++;
			}
		}
		if (changed != 2)
		{
			throw new InvalidOperationException($"Expected two native map display-depth calls, found {changed}.");
		}
		return result;
	}
}
