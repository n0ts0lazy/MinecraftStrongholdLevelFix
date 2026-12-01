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
		MinecartReplacementController minecartReplacementController = UnityEngine.Object.FindObjectOfType<MinecartReplacementController>();
		if (minecartReplacementController == null)
		{
			minecartReplacementController = new GameObject("Stronghold Minecart Replacement").AddComponent<MinecartReplacementController>();
			UnityEngine.Object.DontDestroyOnLoad(minecartReplacementController.gameObject);
		}
		minecartReplacementController.HandleLegacyMinecart(legacyCart);
	}

	internal static void ResetForLevelLoad()
	{
		MinecartReplacementController minecartReplacementController = UnityEngine.Object.FindObjectOfType<MinecartReplacementController>();
		if (!(minecartReplacementController == null))
		{
			minecartReplacementController.spawnPolicy.ResetForLevelLoad();
			minecartReplacementController.suppressedMinecarts.Clear();
			minecartReplacementController.positionOccurrences.Clear();
			minecartReplacementController.processedInstanceIds.Clear();
		}
	}

	internal static void AttachIncomingReplacement(GameObject replacement)
	{
		MinecartReplacementAssets.ConfigureSpawnedReplacement(replacement);
		if (!TryGetReplacementIdentity(replacement, out MinecartSpawnIdentity identity))
		{
			Plugin.Log.LogError("Dedicated Minecart replacement was spawned without valid host identity data; its local Minecart visual cannot be attached.");
			return;
		}
		MinecartReplacementController minecartReplacementController = UnityEngine.Object.FindObjectOfType<MinecartReplacementController>();
		if (minecartReplacementController == null)
		{
			minecartReplacementController = new GameObject("Stronghold Minecart Replacement").AddComponent<MinecartReplacementController>();
			UnityEngine.Object.DontDestroyOnLoad(minecartReplacementController.gameObject);
		}
		minecartReplacementController.StartCoroutine(minecartReplacementController.AttachVisualWhenReady(replacement, identity));
	}

	private void HandleLegacyMinecart(GameObject legacyCart)
	{
		if (legacyCart == null || !processedInstanceIds.Add(legacyCart.GetInstanceID()))
		{
			return;
		}
		Vector3 position = legacyCart.transform.position;
		Quaternion rotation = legacyCart.transform.rotation;
		MinecartSpawnIdentity minecartSpawnIdentity = CreateIdentity(position);
		ValidateSpawnedMinecartPreset(legacyCart, minecartSpawnIdentity);
		legacyCart.SetActive(value: false);
		suppressedMinecarts[minecartSpawnIdentity] = legacyCart;
		AttachWaitingReplacements();
		bool isHost = !SemiFunc.IsMultiplayer() || PhotonNetwork.IsMasterClient;
		if (!spawnPolicy.TryClaim(minecartSpawnIdentity, isHost))
		{
			return;
		}
		if (!NetworkPrefabs.TryGetNetworkPrefabRef("nezzy.MinecartFix", out PrefabRef prefabRef))
		{
			Plugin.Log.LogError($"Minecart {minecartSpawnIdentity} was spawned, but the dedicated replacement prefab is not registered. The malformed original remains suppressed.");
			return;
		}
		GameObject gameObject = NetworkPrefabs.SpawnNetworkPrefab(prefabRef, position, rotation, 0, new object[7] { 1f, 1f, 1f, minecartSpawnIdentity.XMillimeters, minecartSpawnIdentity.YMillimeters, minecartSpawnIdentity.ZMillimeters, minecartSpawnIdentity.Occurrence });
		if (gameObject == null)
		{
			Plugin.Log.LogError($"Minecart {minecartSpawnIdentity} could not be network-spawned by the host. The malformed original remains suppressed.");
			return;
		}
		gameObject.name = "Minecart";
		if (gameObject.GetComponent<MinecartReplacementMarker>() == null)
		{
			gameObject.AddComponent<MinecartReplacementMarker>();
		}
		AttachVisual(gameObject, minecartSpawnIdentity);
		Plugin.Log.LogInfo("Broken Minecart found and replaced.");
	}

	private MinecartSpawnIdentity CreateIdentity(Vector3 position)
	{
		string key = $"{Math.Round(position.x, 3)}:{Math.Round(position.y, 3)}:{Math.Round(position.z, 3)}";
		positionOccurrences.TryGetValue(key, out var value);
		positionOccurrences[key] = value + 1;
		return MinecartSpawnIdentity.FromPosition(position.x, position.y, position.z, value);
	}

	private bool AttachVisual(GameObject replacement, MinecartSpawnIdentity identity, bool logFailure = true)
	{
		if (replacement.transform.Find("Minecart Visual") != null)
		{
			return true;
		}
		if (!suppressedMinecarts.TryGetValue(identity, out GameObject value))
		{
			value = FindUniqueLocalMinecartNear(identity);
			if (value == null)
			{
				return false;
			}
		}
		MeshRenderer meshRenderer = Array.Find(value.GetComponentsInChildren<MeshRenderer>(includeInactive: true), (MeshRenderer candidate) => candidate.name == "Cart Mesh");
		MeshFilter meshFilter = ((meshRenderer == null) ? null : meshRenderer.GetComponent<MeshFilter>());
		if (meshFilter == null || meshFilter.sharedMesh == null)
		{
			return false;
		}
		Material fallbackMaterial = FindNativeFallbackMaterial(replacement);
		GameObject gameObject = new GameObject("Minecart Visual");
		gameObject.transform.SetParent(replacement.transform, worldPositionStays: false);
		Transform transform = meshRenderer.transform;
		gameObject.transform.localPosition = value.transform.InverseTransformPoint(transform.position);
		gameObject.transform.localRotation = Quaternion.Inverse(value.transform.rotation) * transform.rotation;
		gameObject.transform.localScale = transform.localScale;
		gameObject.AddComponent<MeshFilter>().sharedMesh = meshFilter.sharedMesh;
		MeshRenderer meshRenderer2 = gameObject.AddComponent<MeshRenderer>();
		meshRenderer2.sharedMaterials = CompatibleMaterials(meshRenderer.sharedMaterials, fallbackMaterial);
		meshRenderer2.shadowCastingMode = meshRenderer.shadowCastingMode;
		meshRenderer2.receiveShadows = meshRenderer.receiveShadows;
		Renderer[] componentsInChildren = replacement.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.gameObject != gameObject && renderer.gameObject.name != "Minecart Strong Grab Marker")
			{
				renderer.enabled = false;
			}
		}
		Canvas[] componentsInChildren2 = replacement.GetComponentsInChildren<Canvas>(includeInactive: true);
		foreach (Canvas canvas in componentsInChildren2)
		{
			canvas.enabled = false;
		}
		return true;
	}

	private GameObject? FindUniqueLocalMinecartNear(MinecartSpawnIdentity identity)
	{
		Vector3 vector = new Vector3((float)identity.XMillimeters / 1000f, (float)identity.YMillimeters / 1000f, (float)identity.ZMillimeters / 1000f);
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject value in suppressedMinecarts.Values)
		{
			if (value != null && Vector3.SqrMagnitude(value.transform.position - vector) <= 0.25f)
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
		MeshRenderer[] componentsInChildren = replacement.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (meshRenderer.sharedMaterial != null && meshRenderer.sharedMaterial.shader != null)
			{
				return meshRenderer.sharedMaterial;
			}
		}
		return null;
	}

	private static Material[] CompatibleMaterials(Material[] materials, Material? fallbackMaterial)
	{
		Material[] array = new Material[materials.Length];
		for (int i = 0; i < materials.Length; i++)
		{
			Material material = materials[i];
			if (material == null || material.shader != null || fallbackMaterial?.shader == null)
			{
				array[i] = material;
				continue;
			}
			array[i] = new Material(fallbackMaterial.shader)
			{
				mainTexture = material.mainTexture,
				color = material.color
			};
		}
		return array;
	}

	private void AttachWaitingReplacements()
	{
		PhysGrabCart[] array = UnityEngine.Object.FindObjectsOfType<PhysGrabCart>();
		foreach (PhysGrabCart physGrabCart in array)
		{
			GameObject gameObject = physGrabCart.gameObject;
			if ((MinecartReplacementAssets.IsReplacement(gameObject) || gameObject.GetComponent<MinecartReplacementMarker>() != null) && TryGetReplacementIdentity(gameObject, out MinecartSpawnIdentity identity))
			{
				AttachVisual(gameObject, identity, logFailure: false);
			}
		}
	}

	private IEnumerator AttachVisualWhenReady(GameObject replacement, MinecartSpawnIdentity identity)
	{
		for (int frame = 0; frame < 300; frame++)
		{
			if (replacement == null)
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
		object[] array = replacement.GetComponent<PhotonView>()?.InstantiationData;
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
		foreach (MonoBehaviour monoBehaviour in components)
		{
			FieldInfo field = monoBehaviour.GetType().GetField("physAttributePreset", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (!(field == null) && field.GetValue(monoBehaviour) == null)
			{
				break;
			}
		}
	}
}
