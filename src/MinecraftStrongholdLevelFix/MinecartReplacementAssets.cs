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
				Plugin.Log.LogError((object)("Minecart replacement bundle is missing at '" + text + "' or '" + text2 + "'. Spawned Minecarts will remain suppressed."));
				return;
			}
			text = text2;
		}
		BundleLoader.LoadBundle(text, (Action<AssetBundle>)delegate(AssetBundle bundle)
		{
			GameObject val = bundle.LoadAsset<GameObject>("StrongholdMinecartReplacement");
			if ((Object)(object)val == (Object)null)
			{
				Plugin.Log.LogError((object)"Minecart replacement bundle does not contain prefab 'StrongholdMinecartReplacement'. Spawned Minecarts will remain suppressed.");
			}
			else if (!ValidateNativeComponents(val))
			{
				Plugin.Log.LogError((object)"Minecart replacement bundle is not a complete native Small Cart prefab.");
			}
			else
			{
				PrefabRef val2 = NetworkPrefabs.RegisterNetworkPrefab("nezzy.MinecartFix", val);
				if (val2 == null)
				{
					Plugin.Log.LogError((object)"Minecart replacement prefab 'StrongholdMinecartReplacement' could not be registered for networking. Spawned Minecarts will remain suppressed.");
				}
			}
		}, false);
	}

	internal static void ConfigureSpawnedReplacement(GameObject replacement)
	{
		if ((Object)(object)replacement.GetComponent<MinecartReplacementMarker>() == (Object)null)
		{
			replacement.AddComponent<MinecartReplacementMarker>();
		}
		if (!ValidateNativeComponents(replacement))
		{
			Plugin.Log.LogError((object)"Dedicated Minecart replacement is missing a native Small Cart component.");
		}
	}

	internal static bool IsReplacement(GameObject gameObject)
	{
		return ((Object)gameObject).name.StartsWith("StrongholdMinecartReplacement", StringComparison.Ordinal);
	}

	private static bool ValidateNativeComponents(GameObject prefab)
	{
		if ((Object)(object)prefab.GetComponent<PhotonView>() != (Object)null && (Object)(object)prefab.GetComponent<PhotonTransformView>() != (Object)null && (Object)(object)prefab.GetComponent<Rigidbody>() != (Object)null && (Object)(object)prefab.GetComponent<PhysGrabObject>() != (Object)null && (Object)(object)prefab.GetComponent<PhysGrabObjectImpactDetector>() != (Object)null && (Object)(object)prefab.GetComponent<PhysGrabCart>() != (Object)null && (Object)(object)prefab.GetComponent<PhysGrabObjectGrabArea>() != (Object)null && (Object)(object)prefab.GetComponent<ItemAttributes>() != (Object)null)
		{
			return (Object)(object)prefab.GetComponent<ItemEquippable>() != (Object)null;
		}
		return false;
	}
}
