using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// Native Map.AddRoomVolume flattens every room onto OverLayerParent, regardless
// of height. Keep its objects, meshes, ownership and exploration animation, but
// make their vertical display position follow the native MapLayer transforms.
internal static class StrongholdMapLayers
{
	private sealed class RoomOverlay
	{
		internal Transform Root;
		internal Vector3 LocalPosition;
		internal MapLayer Bottom;
		internal MapLayer Top;

		internal MapLayer SelectLayer(MapLayer current)
		{
			if (current.layer < Bottom.layer) return Bottom;
			if (current.layer > Top.layer) return Top;
			return current;
		}
	}

	private sealed class ModuleOverlays
	{
		internal MapModule Module;
		internal Vector3 GraphicLocalPosition;
		internal readonly List<RoomOverlay> Rooms = new();
	}

	private sealed class MapOverlays
	{
		internal readonly Dictionary<MapModule, ModuleOverlays> Modules = new();
	}

	private static readonly ConditionalWeakTable<Map, MapOverlays> maps = new();

	internal static int ExistingChildCount(Map map, Module module)
	{
		if (!Plugin.IsStrongholdLevel()) return -1;
		foreach (MapModule existing in map.MapModules)
		{
			if (existing && existing.module == module) return existing.transform.childCount;
		}
		return map.ModulePrefab.transform.childCount;
	}

	internal static void Register(Map map, MapModule module, int firstChild,
		Vector3 position, Quaternion rotation, Vector3 scale, Mesh mesh)
	{
		if (firstChild < 0 || !module) return;

		// Box calls supply world-space half extents. Mesh calls supply half of
		// lossyScale and the mesh pivot, so use its transformed bounds instead.
		float bottom = position.y - Mathf.Abs(scale.y);
		float top = position.y + Mathf.Abs(scale.y);
		if (mesh)
		{
			Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale * 2f);
			Bounds bounds = mesh.bounds;
			float center = matrix.MultiplyPoint3x4(bounds.center).y;
			Vector3 extents = bounds.extents;
			float halfHeight = Mathf.Abs(matrix.m10) * extents.x +
				Mathf.Abs(matrix.m11) * extents.y + Mathf.Abs(matrix.m12) * extents.z;
			bottom = center - halfHeight;
			top = center + halfHeight;
		}

		MapLayer bottomLayer = map.GetLayerParent(bottom);
		// A volume ending exactly at a layer boundary does not occupy the layer
		// above it. The native method still owns layer height and origin rules.
		MapLayer topLayer = map.GetLayerParent(Mathf.Max(bottom, top - 0.001f));
		MapOverlays state = maps.GetValue(map, _ => new MapOverlays());
		if (!state.Modules.TryGetValue(module, out ModuleOverlays entry))
		{
			entry = new ModuleOverlays
			{
				Module = module,
				GraphicLocalPosition = module.graphic ? module.graphic.localPosition : Vector3.zero
			};
			state.Modules.Add(module, entry);
		}

		for (int i = firstChild; i < module.transform.childCount; i++)
		{
			Transform child = module.transform.GetChild(i);
			entry.Rooms.Add(new RoomOverlay
			{
				Root = child,
				LocalPosition = child.localPosition,
				Bottom = bottomLayer,
				Top = topLayer
			});
		}
	}

	internal static void Update(Map map)
	{
		if (!map.Active || !maps.TryGetValue(map, out MapOverlays state)) return;
		MapLayer current = null;
		foreach (MapLayer layer in map.Layers)
		{
			if (layer && layer.layer == map.PlayerLayer)
			{
				current = layer;
				break;
			}
		}
		if (!current) return; // Native player tracking has not assigned a layer yet.

		foreach (ModuleOverlays entry in state.Modules.Values)
		{
			if (!entry.Module || Mathf.Abs(entry.Module.transform.lossyScale.y) < 0.00001f) continue;
			MapLayer graphicLayer = null;
			foreach (RoomOverlay room in entry.Rooms)
			{
				if (!room.Root || !room.Bottom || !room.Top) continue;
				MapLayer layer = room.SelectLayer(current);
				Vector3 position = room.Root.parent.TransformPoint(room.LocalPosition);
				position.y += layer.transform.position.y - map.OverLayerParent.position.y;
				room.Root.position = position;

				// One native question mark represents the whole module. Choose its
				// nearest occupied layer; ties follow native below-before-above order.
				if (!graphicLayer || Mathf.Abs(layer.layer - current.layer) < Mathf.Abs(graphicLayer.layer - current.layer) ||
					(Mathf.Abs(layer.layer - current.layer) == Mathf.Abs(graphicLayer.layer - current.layer) && layer.layer < graphicLayer.layer))
				{
					graphicLayer = layer;
				}
			}

			if (graphicLayer && entry.Module.graphic)
			{
				Transform graphic = entry.Module.graphic;
				Vector3 position = graphic.parent.TransformPoint(entry.GraphicLocalPosition);
				position.y += graphicLayer.transform.position.y - entry.Module.transform.position.y;
				graphic.position = position;
			}
		}
	}
}

[HarmonyPatch(typeof(Map), nameof(Map.AddRoomVolume))]
internal static class StrongholdMapRoomVolumePatch
{
	[HarmonyPrefix]
	private static void Prefix(Map __instance, Module _module, out int __state)
	{
		__state = StrongholdMapLayers.ExistingChildCount(__instance, _module);
	}

	[HarmonyPostfix]
	private static void Postfix(Map __instance, MapModule __result, Vector3 _position,
		Quaternion _rotation, Vector3 _scale, Mesh _mesh, int __state)
	{
		StrongholdMapLayers.Register(__instance, __result, __state, _position, _rotation, _scale, _mesh);
	}
}

[HarmonyPatch(typeof(Map), "Update")]
internal static class StrongholdMapDisplayPatch
{
	[HarmonyPostfix]
	private static void Postfix(Map __instance)
	{
		StrongholdMapLayers.Update(__instance);
	}
}
