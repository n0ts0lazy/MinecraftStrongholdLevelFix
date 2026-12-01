using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

internal sealed class MinecartReplacementController : MonoBehaviour
{
	private const string SmallCartResourcePath = "Items/Item Cart Small";

	internal static void Replace(GameObject legacyCart)
	{
		MinecartReplacementController minecartReplacementController = UnityEngine.Object.FindObjectOfType<MinecartReplacementController>();
		if (minecartReplacementController == null)
		{
			minecartReplacementController = new GameObject("Stronghold Minecart Replacement").AddComponent<MinecartReplacementController>();
			UnityEngine.Object.DontDestroyOnLoad(minecartReplacementController.gameObject);
		}
		minecartReplacementController.StartCoroutine(minecartReplacementController.ReplaceRoutine(legacyCart));
	}

	private IEnumerator ReplaceRoutine(GameObject legacyCart)
	{
		if (legacyCart == null)
		{
			yield break;
		}
		Vector3 position = legacyCart.transform.position;
		Quaternion rotation = legacyCart.transform.rotation;
		legacyCart.SetActive(value: false);
		Plugin.Log.LogInfo("Replacing Stronghold Minecart with the current vanilla small-cart physics prefab.");
		GameObject replacement = null;
		if (SemiFunc.IsMultiplayer())
		{
			if (PhotonNetwork.IsMasterClient)
			{
				replacement = PhotonNetwork.InstantiateRoomObject("Items/Item Cart Small", position, rotation, 0);
			}
		}
		else
		{
			GameObject gameObject = Resources.Load<GameObject>("Items/Item Cart Small");
			if (gameObject == null)
			{
				Plugin.Log.LogError("Could not load vanilla small cart at 'Items/Item Cart Small'.");
				yield break;
			}
			replacement = UnityEngine.Object.Instantiate(gameObject, position, rotation);
		}
		int frame = 0;
		while (replacement == null && frame < 600)
		{
			ItemAttributes itemAttributes = null;
			float num = float.MaxValue;
			ItemAttributes[] array = UnityEngine.Object.FindObjectsOfType<ItemAttributes>();
			foreach (ItemAttributes itemAttributes2 in array)
			{
				if (itemAttributes2.gameObject.activeInHierarchy && itemAttributes2.name.StartsWith("Item Cart Small", StringComparison.Ordinal) && Vector3.SqrMagnitude(itemAttributes2.transform.position - position) < num)
				{
					itemAttributes = itemAttributes2;
					num = Vector3.SqrMagnitude(itemAttributes2.transform.position - position);
				}
			}
			if (itemAttributes != null && num <= 25f)
			{
				replacement = itemAttributes.gameObject;
			}
			if (replacement == null)
			{
				yield return null;
			}
			frame++;
		}
		if (replacement == null)
		{
			Plugin.Log.LogError("Vanilla small cart replacement did not spawn; the old Minecart remains disabled to prevent the error flood.");
			yield break;
		}
		replacement.AddComponent<MinecartReplacementMarker>();
		RenameMinecart(replacement);
		ApplyMinecartVisual(replacement, legacyCart);
		Plugin.Log.LogInfo("Stronghold Minecart replacement is ready.");
	}

	private static void ApplyMinecartVisual(GameObject replacement, GameObject legacyCart)
	{
		if (replacement.transform.Find("Stronghold Minecart Visual") != null)
		{
			return;
		}
		Material fallbackMaterial = null;
		MeshRenderer[] componentsInChildren = replacement.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (meshRenderer.sharedMaterial != null && meshRenderer.sharedMaterial.shader != null)
			{
				fallbackMaterial = meshRenderer.sharedMaterial;
				break;
			}
		}
		MeshRenderer meshRenderer2 = Array.Find(legacyCart.GetComponentsInChildren<MeshRenderer>(includeInactive: true), (MeshRenderer candidate) => candidate.name == "Cart Mesh");
		MeshFilter meshFilter = ((meshRenderer2 == null) ? null : meshRenderer2.GetComponent<MeshFilter>());
		if (meshFilter == null || meshFilter.sharedMesh == null)
		{
			Plugin.Log.LogError("Could not find the original Minecart Cart Mesh; Small Cart will keep its vanilla appearance.");
			return;
		}
		GameObject gameObject = new GameObject("Stronghold Minecart Visual");
		gameObject.transform.SetParent(replacement.transform, worldPositionStays: false);
		gameObject.transform.localPosition = legacyCart.transform.InverseTransformPoint(meshRenderer2.transform.position);
		gameObject.transform.localRotation = Quaternion.Inverse(legacyCart.transform.rotation) * meshRenderer2.transform.rotation;
		gameObject.transform.localScale = meshRenderer2.transform.localScale;
		gameObject.AddComponent<MeshFilter>().sharedMesh = meshFilter.sharedMesh;
		MeshRenderer meshRenderer3 = gameObject.AddComponent<MeshRenderer>();
		meshRenderer3.sharedMaterials = CompatibleMaterials(meshRenderer2.sharedMaterials, fallbackMaterial);
		meshRenderer3.shadowCastingMode = meshRenderer2.shadowCastingMode;
		meshRenderer3.receiveShadows = meshRenderer2.receiveShadows;
		Renderer[] componentsInChildren2 = replacement.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren2)
		{
			if (renderer.gameObject != gameObject)
			{
				renderer.enabled = false;
			}
		}
		Canvas[] componentsInChildren3 = replacement.GetComponentsInChildren<Canvas>(includeInactive: true);
		foreach (Canvas canvas in componentsInChildren3)
		{
			canvas.enabled = false;
		}
	}

	private static Material[] CompatibleMaterials(Material[] materials, Material? fallbackMaterial)
	{
		Material[] array = new Material[materials.Length];
		for (int i = 0; i < materials.Length; i++)
		{
			Material material = materials[i];
			if (material == null || material.shader != null || fallbackMaterial == null || fallbackMaterial.shader == null)
			{
				array[i] = material;
				continue;
			}
			Material material2 = new Material(fallbackMaterial.shader)
			{
				mainTexture = material.mainTexture,
				color = material.color
			};
			array[i] = material2;
		}
		return array;
	}

	private static void RenameMinecart(GameObject replacement)
	{
		ItemAttributes component = replacement.GetComponent<ItemAttributes>();
		if (!(component == null) && !(component.item == null))
		{
			Item item = UnityEngine.Object.Instantiate(component.item);
			item.name = "Item Minecart";
			item.itemName = "Minecart";
			item.itemNameLocalized = null;
			component.item = item;
			replacement.name = "Item Minecart";
		}
	}
}
