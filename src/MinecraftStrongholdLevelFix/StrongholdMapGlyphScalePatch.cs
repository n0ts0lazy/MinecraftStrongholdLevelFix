using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch]
internal static class StrongholdMapGlyphScalePatch
{
	private static void AttachLabel(CodeInstruction instruction, object label)
	{
		// The installed Harmony exposes List<Label> from its .NET Framework
		// reference assembly. Use its non-generic interface across netstandard.
		var labels = (System.Collections.IList)typeof(CodeInstruction).GetField("labels").GetValue(instruction);
		labels.Add(label);
	}

	[HarmonyTargetMethods]
	private static IEnumerable<MethodBase> TargetMethods()
	{
		yield return typeof(Map).GetMethod(nameof(Map.AddFloor), new[] { typeof(DirtFinderMapFloor) })
			?? throw new MissingMethodException(typeof(Map).FullName, nameof(Map.AddFloor));
		yield return typeof(Map).GetMethod(nameof(Map.AddWall), new[] { typeof(DirtFinderMapWall) })
			?? throw new MissingMethodException(typeof(Map).FullName, nameof(Map.AddWall));
	}

	[HarmonyTranspiler]
	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
	{
		var scaleGetter = typeof(Transform).GetProperty(nameof(Transform.lossyScale))?.GetGetMethod()
			?? throw new MissingMethodException(typeof(Transform).FullName, "get_lossyScale");
		var authoredGetter = typeof(Transform).GetProperty(nameof(Transform.localScale))?.GetGetMethod()
			?? throw new MissingMethodException(typeof(Transform).FullName, "get_localScale");
		var isStronghold = typeof(Plugin).GetMethod(nameof(Plugin.IsStrongholdLevel), BindingFlags.Static | BindingFlags.NonPublic)
			?? throw new MissingMethodException(typeof(Plugin).FullName, nameof(Plugin.IsStrongholdLevel));
		var result = new List<CodeInstruction>();
		int changed = 0;
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.Calls(scaleGetter))
			{
				// The legacy native API used localScale. Stronghold already stores
				// final glyph dimensions there; applying parent scale a second time
				// stretches both the footprint and height. Call Unity's original
				// getter directly for this map, retaining the current API elsewhere.
				Label native = generator.DefineLabel();
				Label done = generator.DefineLabel();
				result.Add(new CodeInstruction(OpCodes.Call, isStronghold).MoveLabelsFrom(instruction).MoveBlocksFrom(instruction));
				result.Add(new CodeInstruction(OpCodes.Brfalse, native));
				result.Add(new CodeInstruction(OpCodes.Callvirt, authoredGetter));
				result.Add(new CodeInstruction(OpCodes.Br, done));
				AttachLabel(instruction, native);
				result.Add(instruction);
				var end = new CodeInstruction(OpCodes.Nop);
				AttachLabel(end, done);
				result.Add(end);
				changed++;
			}
			else result.Add(instruction);
		}
		if (changed != 1)
		{
			throw new InvalidOperationException($"Expected one native map glyph scale assignment, found {changed}.");
		}
		return result;
	}
}
