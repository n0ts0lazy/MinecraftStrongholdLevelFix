using System.Collections.Generic;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

internal static class StrongholdIconTextureCleanup
{
	internal static void OnQuitting()
	{
		// The original bundle's inactive icon cameras still reference its shared
		// template. Native SemiIconMaker.OnDisable only detaches runtime instances.
		// Resolve the template from an already loaded original prefab, never by
		// texture name alone (the dedicated Minecart bundle has the same name).
		var templates = new HashSet<RenderTexture>();
		foreach (SemiIconMaker maker in Resources.FindObjectsOfTypeAll<SemiIconMaker>())
		{
			if (!maker || maker.gameObject.scene.IsValid() ||
				maker.transform.root.name != "MC Item Apple" ||
				!maker.renderTexture || !maker.iconCamera ||
				maker.iconCamera.targetTexture != maker.renderTexture)
			{
				continue;
			}
			templates.Add(maker.renderTexture);
		}

		if (templates.Count == 0)
		{
			return;
		}

		int detached = 0;
		foreach (Camera camera in Resources.FindObjectsOfTypeAll<Camera>())
		{
			if (camera && camera.targetTexture && templates.Contains(camera.targetTexture))
			{
				camera.targetTexture = null;
				detached++;
			}
		}

		// Unity owns these textures. Only detach; do not Release, Destroy, unload,
		// or modify the bundle. Runtime instances retain their native cleanup.
		Plugin.Log.LogInfo($"Shutdown cleanup detached {detached} Stronghold icon camera target(s).");
	}
}
