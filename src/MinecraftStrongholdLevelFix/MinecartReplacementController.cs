using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Photon.Pun;
using REPOLib.Modules;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

internal sealed class MinecartReplacementController : MonoBehaviour
{
	private readonly MinecartSpawnPolicy spawnPolicy = new MinecartSpawnPolicy();

	private readonly Dictionary<MinecartSpawnIdentity, GameObject> suppressedMinecarts = new Dictionary<MinecartSpawnIdentity, GameObject>();

	private readonly Dictionary<string, int> positionOccurrences = new Dictionary<string, int>();

	private readonly HashSet<int> processedInstanceIds = new HashSet<int>();

	private const float UniqueVisualMatchDistanceSquared = 0.25f;

	internal static void Replace(GameObject legacyCart)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		MinecartReplacementController minecartReplacementController = Object.FindFirstObjectByType<MinecartReplacementController>();
		if ((Object)(object)minecartReplacementController == (Object)null)
		{
			minecartReplacementController = new GameObject("Stronghold Minecart Replacement").AddComponent<MinecartReplacementController>();
			Object.DontDestroyOnLoad((Object)(object)((Component)minecartReplacementController).gameObject);
		}
		minecartReplacementController.HandleLegacyMinecart(legacyCart);
	}

	internal static void ResetForLevelLoad()
	{
		MinecartReplacementController minecartReplacementController = Object.FindFirstObjectByType<MinecartReplacementController>();
		if (!((Object)(object)minecartReplacementController == (Object)null))
		{
			minecartReplacementController.spawnPolicy.ResetForLevelLoad();
			minecartReplacementController.suppressedMinecarts.Clear();
			minecartReplacementController.positionOccurrences.Clear();
			minecartReplacementController.processedInstanceIds.Clear();
		}
	}

	internal static void AttachIncomingReplacement(GameObject replacement)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		MinecartReplacementAssets.ConfigureSpawnedReplacement(replacement);
		if (!TryGetReplacementIdentity(replacement, out MinecartSpawnIdentity identity))
		{
			Plugin.Log.LogError((object)"Dedicated Minecart replacement was spawned without valid host identity data; its local Minecart visual cannot be attached.");
			return;
		}
		MinecartReplacementController minecartReplacementController = Object.FindFirstObjectByType<MinecartReplacementController>();
		if ((Object)(object)minecartReplacementController == (Object)null)
		{
			minecartReplacementController = new GameObject("Stronghold Minecart Replacement").AddComponent<MinecartReplacementController>();
			Object.DontDestroyOnLoad((Object)(object)((Component)minecartReplacementController).gameObject);
		}
		((MonoBehaviour)minecartReplacementController).StartCoroutine(minecartReplacementController.AttachVisualWhenReady(replacement, identity));
	}

	private void HandleLegacyMinecart(GameObject legacyCart)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)legacyCart == (Object)null || !processedInstanceIds.Add(((Object)legacyCart).GetInstanceID()))
		{
			return;
		}
		Vector3 position = legacyCart.transform.position;
		Quaternion rotation = legacyCart.transform.rotation;
		MinecartSpawnIdentity minecartSpawnIdentity = CreateIdentity(position);
		ValidateSpawnedMinecartPreset(legacyCart, minecartSpawnIdentity);
		legacyCart.SetActive(false);
		suppressedMinecarts[minecartSpawnIdentity] = legacyCart;
		AttachWaitingReplacements();
		bool isHost = !SemiFunc.IsMultiplayer() || PhotonNetwork.IsMasterClient;
		if (!spawnPolicy.TryClaim(minecartSpawnIdentity, isHost))
		{
			return;
		}
		PrefabRef val = default(PrefabRef);
		if (!NetworkPrefabs.TryGetNetworkPrefabRef("nezzy.MinecartFix", out val))
		{
			Plugin.Log.LogError((object)$"Minecart {minecartSpawnIdentity} was spawned, but the dedicated replacement prefab is not registered. The malformed original remains suppressed.");
			return;
		}
		GameObject val2 = NetworkPrefabs.SpawnNetworkPrefab(val, position, rotation, (byte)0, new object[7] { 1f, 1f, 1f, minecartSpawnIdentity.XMillimeters, minecartSpawnIdentity.YMillimeters, minecartSpawnIdentity.ZMillimeters, minecartSpawnIdentity.Occurrence });
		if ((Object)(object)val2 == (Object)null)
		{
			Plugin.Log.LogError((object)$"Minecart {minecartSpawnIdentity} could not be network-spawned by the host. The malformed original remains suppressed.");
			return;
		}
		((Object)val2).name = "Minecart";
		if ((Object)(object)val2.GetComponent<MinecartReplacementMarker>() == (Object)null)
		{
			val2.AddComponent<MinecartReplacementMarker>();
		}
		AttachVisual(val2, minecartSpawnIdentity);
		Plugin.Log.LogInfo((object)"Broken Minecart found and replaced.");
	}

	private MinecartSpawnIdentity CreateIdentity(Vector3 position)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		string key = $"{Math.Round(position.x, 3)}:{Math.Round(position.y, 3)}:{Math.Round(position.z, 3)}";
		positionOccurrences.TryGetValue(key, out var value);
		positionOccurrences[key] = value + 1;
		return MinecartSpawnIdentity.FromPosition(position.x, position.y, position.z, value);
	}

	private bool AttachVisual(GameObject replacement, MinecartSpawnIdentity identity, bool logFailure = true)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)replacement.transform.Find("Minecart Visual") != (Object)null)
		{
			return true;
		}
		if (!suppressedMinecarts.TryGetValue(identity, out GameObject value))
		{
			value = FindUniqueLocalMinecartNear(identity);
			if ((Object)(object)value == (Object)null)
			{
				return false;
			}
		}
		MeshRenderer val = Array.Find(value.GetComponentsInChildren<MeshRenderer>(true), (MeshRenderer candidate) => ((Object)candidate).name == "Cart Mesh");
		MeshFilter val2 = (((Object)(object)val == (Object)null) ? null : ((Component)val).GetComponent<MeshFilter>());
		if ((Object)(object)val2 == (Object)null || (Object)(object)val2.sharedMesh == (Object)null)
		{
			return false;
		}
		Material fallbackMaterial = FindNativeFallbackMaterial(replacement);
		GameObject val3 = new GameObject("Minecart Visual");
		val3.transform.SetParent(replacement.transform, false);
		Transform transform = ((Component)val).transform;
		val3.transform.localPosition = value.transform.InverseTransformPoint(transform.position);
		val3.transform.localRotation = Quaternion.Inverse(value.transform.rotation) * transform.rotation;
		val3.transform.localScale = transform.localScale;
		val3.AddComponent<MeshFilter>().sharedMesh = val2.sharedMesh;
		MeshRenderer val4 = val3.AddComponent<MeshRenderer>();
		((Renderer)val4).sharedMaterials = CompatibleMaterials(((Renderer)val).sharedMaterials, fallbackMaterial);
		((Renderer)val4).shadowCastingMode = ((Renderer)val).shadowCastingMode;
		((Renderer)val4).receiveShadows = ((Renderer)val).receiveShadows;
		Renderer[] componentsInChildren = replacement.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val5 in componentsInChildren)
		{
			if ((Object)(object)((Component)val5).gameObject != (Object)(object)val3 && ((Object)((Component)val5).gameObject).name != "Minecart Strong Grab Marker")
			{
				val5.enabled = false;
			}
		}
		Canvas[] componentsInChildren2 = replacement.GetComponentsInChildren<Canvas>(true);
		foreach (Canvas val6 in componentsInChildren2)
		{
			((Behaviour)val6).enabled = false;
		}
		return true;
	}

	private GameObject? FindUniqueLocalMinecartNear(MinecartSpawnIdentity identity)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = new Vector3((float)identity.XMillimeters / 1000f, (float)identity.YMillimeters / 1000f, (float)identity.ZMillimeters / 1000f);
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject value in suppressedMinecarts.Values)
		{
			if ((Object)(object)value != (Object)null && Vector3.SqrMagnitude(value.transform.position - val) <= 0.25f)
			{
				list.Add(value);
			}
		}
		if (list.Count != 1)
		{
			return null;
		}
		return list[0];
	}

	private static Material? FindNativeFallbackMaterial(GameObject replacement)
	{
		MeshRenderer[] componentsInChildren = replacement.GetComponentsInChildren<MeshRenderer>(true);
		foreach (MeshRenderer val in componentsInChildren)
		{
			if ((Object)(object)((Renderer)val).sharedMaterial != (Object)null && (Object)(object)((Renderer)val).sharedMaterial.shader != (Object)null)
			{
				return ((Renderer)val).sharedMaterial;
			}
		}
		return null;
	}

	private static Material[] CompatibleMaterials(Material[] materials, Material? fallbackMaterial)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		Material[] array = (Material[])(object)new Material[materials.Length];
		for (int i = 0; i < materials.Length; i++)
		{
			Material val = materials[i];
			if ((Object)(object)val == (Object)null || (Object)(object)val.shader != (Object)null || (Object)(object)((fallbackMaterial != null) ? fallbackMaterial.shader : null) == (Object)null)
			{
				array[i] = val;
				continue;
			}
			array[i] = new Material(fallbackMaterial.shader)
			{
				mainTexture = val.mainTexture,
				color = val.color
			};
		}
		return array;
	}

	private void AttachWaitingReplacements()
	{
		PhysGrabCart[] array = Object.FindObjectsByType<PhysGrabCart>(FindObjectsSortMode.None);
		foreach (PhysGrabCart val in array)
		{
			GameObject gameObject = ((Component)val).gameObject;
			if ((MinecartReplacementAssets.IsReplacement(gameObject) || (Object)(object)gameObject.GetComponent<MinecartReplacementMarker>() != (Object)null) && TryGetReplacementIdentity(gameObject, out MinecartSpawnIdentity identity))
			{
				AttachVisual(gameObject, identity, logFailure: false);
			}
		}
	}

	private IEnumerator AttachVisualWhenReady(GameObject replacement, MinecartSpawnIdentity identity)
	{
		for (int frame = 0; frame < 300; frame++)
		{
			if ((Object)(object)replacement == (Object)null)
			{
				break;
			}
			if (AttachVisual(replacement, identity, logFailure: false))
			{
				break;
			}
			yield return null;
		}
	}

	private static bool TryGetReplacementIdentity(GameObject replacement, out MinecartSpawnIdentity identity)
	{
		PhotonView component = replacement.GetComponent<PhotonView>();
		object[] array = ((component != null) ? component.InstantiationData : null);
		if (array == null || array.Length != 7 || !(array[3] is int num) || !(array[4] is int num2) || !(array[5] is int num3) || !(array[6] is int occurrence))
		{
			identity = null;
			return false;
		}
		identity = MinecartSpawnIdentity.FromPosition((float)num / 1000f, (float)num2 / 1000f, (float)num3 / 1000f, occurrence);
		return true;
	}

	private static void ValidateSpawnedMinecartPreset(GameObject legacyCart, MinecartSpawnIdentity identity)
	{
		MonoBehaviour[] components = legacyCart.GetComponents<MonoBehaviour>();
		foreach (MonoBehaviour val in components)
		{
			FieldInfo field = ((object)val).GetType().GetField("physAttributePreset", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field == null) && field.GetValue(val) == null)
			{
				break;
			}
		}
	}
}
