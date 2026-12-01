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
				PhotonNetwork.InstantiateRoomObject("Items/Item Cart Small", position, rotation, 0);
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
		while (replacement == null && frame < 120)
		{
			ItemAttributes[] array = UnityEngine.Object.FindObjectsOfType<ItemAttributes>();
			foreach (ItemAttributes itemAttributes in array)
			{
				if (itemAttributes.gameObject.activeInHierarchy && itemAttributes.name.StartsWith("Item Cart Small", StringComparison.Ordinal) && Vector3.SqrMagnitude(itemAttributes.transform.position - position) < 0.01f)
				{
					replacement = itemAttributes.gameObject;
					break;
				}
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
		ApplyMinecartVisual(replacement);
		Plugin.Log.LogInfo("Stronghold Minecart replacement is ready.");
	}

	private static void ApplyMinecartVisual(GameObject replacement)
	{
		Renderer[] componentsInChildren = replacement.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = false;
		}
		Canvas[] componentsInChildren2 = replacement.GetComponentsInChildren<Canvas>(includeInactive: true);
		foreach (Canvas canvas in componentsInChildren2)
		{
			canvas.enabled = false;
		}
		if (!(Plugin.MinecartVisualPrefab == null) && !(replacement.transform.Find("Stronghold Minecart Visual") != null))
		{
			UnityEngine.Object.Instantiate(Plugin.MinecartVisualPrefab, replacement.transform, worldPositionStays: false).name = "Stronghold Minecart Visual";
		}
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
