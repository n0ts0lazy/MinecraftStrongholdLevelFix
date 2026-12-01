using System;
using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(ItemAttributes), "Start")]
internal static class StrongholdCarvedPumpkinIconPatch
{
	[HarmonyPostfix]
	private static void Postfix(ItemAttributes __instance)
	{
		if (!Plugin.IsStrongholdLevel() || __instance.icon != null || !__instance.gameObject.name.StartsWith("Item Carved Pumpkin", StringComparison.Ordinal))
		{
			return;
		}
		SemiIconMaker semiIconMaker = __instance.GetComponentInChildren<SemiIconMaker>(includeInactive: true);
		if (semiIconMaker == null)
		{
			GameObject gameObject = new GameObject("Stronghold Pumpkin Icon Maker");
			gameObject.transform.SetParent(__instance.transform, worldPositionStays: false);
			semiIconMaker = gameObject.AddComponent<SemiIconMaker>();
		}
		Bounds? bounds = CalculateRenderableBounds(__instance.transform);
		if (!bounds.HasValue)
		{
			Plugin.Log.LogError("Carved Pumpkin icon repair could not find a renderable mesh.");
			return;
		}
		Camera camera = semiIconMaker.iconCamera;
		if (camera == null)
		{
			GameObject gameObject2 = new GameObject("Icon Camera");
			gameObject2.transform.SetParent(semiIconMaker.transform, worldPositionStays: false);
			camera = (semiIconMaker.iconCamera = gameObject2.AddComponent<Camera>());
		}
		camera.transform.SetParent(semiIconMaker.transform, worldPositionStays: false);
		camera.orthographic = true;
		camera.clearFlags = CameraClearFlags.Color;
		camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
		camera.cullingMask = -1;
		camera.nearClipPlane = 0.01f;
		camera.farClipPlane = 100f;
		Vector3 vector = __instance.transform.InverseTransformPoint(bounds.Value.center);
		Vector3 size = bounds.Value.size;
		camera.transform.localPosition = vector + Vector3.back * (Mathf.Max(size.x, size.y, size.z) + 1f);
		camera.transform.localRotation = Quaternion.identity;
		camera.orthographicSize = Mathf.Max(size.y * 0.6f, size.x * 0.6f, 0.5f);
		if (semiIconMaker.renderTexture == null)
		{
			semiIconMaker.renderTexture = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32)
			{
				name = "Stronghold Pumpkin Icon RenderTexture"
			};
		}
		semiIconMaker.ambientLight = Color.white;
		semiIconMaker.iconCameraPlacementDone = true;
		semiIconMaker.gameObject.SetActive(value: false);
		Plugin.Log.LogInfo("Repaired the Carved Pumpkin inventory icon renderer.");
	}

	private static Bounds? CalculateRenderableBounds(Transform root)
	{
		bool flag = false;
		Bounds value = default(Bounds);
		Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer is ParticleSystemRenderer) && !renderer.gameObject.name.Contains("Icon", StringComparison.Ordinal))
			{
				if (!flag)
				{
					value = renderer.bounds;
					flag = true;
				}
				else
				{
					value.Encapsulate(renderer.bounds);
				}
			}
		}
		if (!flag)
		{
			return null;
		}
		return value;
	}
}
