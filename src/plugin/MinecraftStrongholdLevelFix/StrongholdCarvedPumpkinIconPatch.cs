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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		if (!Plugin.IsStrongholdLevel() || (Object)(object)__instance.icon != (Object)null || !((Object)((Component)__instance).gameObject).name.StartsWith("Item Carved Pumpkin", StringComparison.Ordinal))
		{
			return;
		}
		SemiIconMaker val = ((Component)__instance).GetComponentInChildren<SemiIconMaker>(true);
		if ((Object)(object)val == (Object)null)
		{
			GameObject val2 = new GameObject("Stronghold Pumpkin Icon Maker");
			val2.transform.SetParent(((Component)__instance).transform, false);
			val = val2.AddComponent<SemiIconMaker>();
		}
		Bounds? val3 = CalculateRenderableBounds(((Component)__instance).transform);
		if (!val3.HasValue)
		{
			Plugin.Log.LogError((object)"Carved Pumpkin icon repair could not find a renderable mesh.");
			return;
		}
		Camera val4 = val.iconCamera;
		if ((Object)(object)val4 == (Object)null)
		{
			GameObject val5 = new GameObject("Icon Camera");
			val5.transform.SetParent(((Component)val).transform, false);
			val4 = (val.iconCamera = val5.AddComponent<Camera>());
		}
		((Component)val4).transform.SetParent(((Component)val).transform, false);
		val4.orthographic = true;
		val4.clearFlags = (CameraClearFlags)2;
		val4.backgroundColor = new Color(0f, 0f, 0f, 0f);
		val4.cullingMask = -1;
		val4.nearClipPlane = 0.01f;
		val4.farClipPlane = 100f;
		Transform transform = ((Component)__instance).transform;
		Bounds value = val3.Value;
		Vector3 val6 = transform.InverseTransformPoint(value.center);
		value = val3.Value;
		Vector3 size = value.size;
		((Component)val4).transform.localPosition = val6 + Vector3.back * (Mathf.Max(new float[3] { size.x, size.y, size.z }) + 1f);
		((Component)val4).transform.localRotation = Quaternion.identity;
		val4.orthographicSize = Mathf.Max(new float[3]
		{
			size.y * 0.6f,
			size.x * 0.6f,
			0.5f
		});
		if ((Object)(object)val.renderTexture == (Object)null)
		{
			val.renderTexture = new RenderTexture(256, 256, 16, (RenderTextureFormat)0)
			{
				name = "Stronghold Pumpkin Icon RenderTexture"
			};
		}
		val.ambientLight = Color.white;
		val.iconCameraPlacementDone = true;
		((Component)val).gameObject.SetActive(false);
		Plugin.Log.LogInfo((object)"Repaired the Carved Pumpkin inventory icon renderer.");
	}

	private static Bounds? CalculateRenderableBounds(Transform root)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		Bounds value = default(Bounds);
		Renderer[] componentsInChildren = ((Component)root).GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val in componentsInChildren)
		{
			if (!(val is ParticleSystemRenderer) && !((Object)((Component)val).gameObject).name.Contains("Icon", StringComparison.Ordinal))
			{
				if (!flag)
				{
					value = val.bounds;
					flag = true;
				}
				else
				{
					value.Encapsulate(val.bounds);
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
