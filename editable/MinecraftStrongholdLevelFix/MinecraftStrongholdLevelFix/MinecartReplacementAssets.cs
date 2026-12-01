using System;
using System.IO;
using Photon.Pun;
using REPOLib;
using REPOLib.Modules;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

internal static class MinecartReplacementAssets
{
	internal const string PrefabId = "nezzy.MinecartFix";

	internal const string PrefabAssetName = "StrongholdMinecartReplacement";

	private static bool loadRequested;

	internal static void Load(string pluginLocation)
	{
		if (loadRequested)
		{
			return;
		}
		loadRequested = true;
		string path = Path.GetDirectoryName(pluginLocation) ?? string.Empty;
		string text = Path.Combine(path, "assets", "minecart", "StrongholdMinecartReplacement.bundle");
		if (!File.Exists(text))
		{
			string text2 = Path.Combine(path, "StrongholdMinecartReplacement.bundle");
			if (!File.Exists(text2))
			{
				Plugin.Log.LogError("Minecart replacement bundle is missing at '" + text + "' or '" + text2 + "'. Spawned Minecarts will remain suppressed.");
				return;
			}
			text = text2;
		}
		BundleLoader.LoadBundle(text, delegate(AssetBundle bundle)
		{
			GameObject gameObject = bundle.LoadAsset<GameObject>("StrongholdMinecartReplacement");
			if (gameObject == null)
			{
				Plugin.Log.LogError("Minecart replacement bundle does not contain prefab 'StrongholdMinecartReplacement'. Spawned Minecarts will remain suppressed.");
			}
			else if (!ValidateNativeComponents(gameObject))
			{
				Plugin.Log.LogError("Minecart replacement bundle is not a complete native Small Cart prefab.");
			}
			else
			{
				PrefabRef prefabRef = NetworkPrefabs.RegisterNetworkPrefab("nezzy.MinecartFix", gameObject);
				if (prefabRef == null)
				{
					Plugin.Log.LogError("Minecart replacement prefab 'StrongholdMinecartReplacement' could not be registered for networking. Spawned Minecarts will remain suppressed.");
				}
			}
		});
	}

	internal static void ConfigureSpawnedReplacement(GameObject replacement)
	{
		if (replacement.GetComponent<MinecartReplacementMarker>() == null)
		{
			replacement.AddComponent<MinecartReplacementMarker>();
		}
		if (!ValidateNativeComponents(replacement))
		{
			Plugin.Log.LogError("Dedicated Minecart replacement is missing a native Small Cart component.");
		}
	}

	internal static bool IsReplacement(GameObject gameObject)
	{
		return gameObject.name.StartsWith("StrongholdMinecartReplacement", StringComparison.Ordinal);
	}

	private static bool ValidateNativeComponents(GameObject prefab)
	{
		if (prefab.GetComponent<PhotonView>() != null && prefab.GetComponent<PhotonTransformView>() != null && prefab.GetComponent<Rigidbody>() != null && prefab.GetComponent<PhysGrabObject>() != null && prefab.GetComponent<PhysGrabObjectImpactDetector>() != null && prefab.GetComponent<PhysGrabCart>() != null && prefab.GetComponent<PhysGrabObjectGrabArea>() != null && prefab.GetComponent<ItemAttributes>() != null)
		{
			return prefab.GetComponent<ItemEquippable>() != null;
		}
		return false;
	}
}
