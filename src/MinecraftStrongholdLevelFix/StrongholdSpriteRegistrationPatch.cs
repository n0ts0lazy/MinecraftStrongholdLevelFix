using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// This sprite asset belongs to the original Stronghold bundle. It is not a
// game asset requiring replacement; keep the original reference for native TMP.
[HarmonyPatch]
internal static class StrongholdSpriteRegistrationPatch
{
    [HarmonyTargetMethod]
    private static MethodBase TargetMethod()
    {
        Type type = typeof(REPOLib.BundleLoader).Assembly.GetType("REPOLib.Patches.FontAssetMaterialPatch", true);
        return type.GetMethod("EndLegacyBundle", BindingFlags.Static | BindingFlags.NonPublic,
            null, new[] { typeof(string), typeof(AssetBundle), typeof(HashSet<UnityEngine.Object>) }, null)
            ?? throw new MissingMethodException(type.FullName, "EndLegacyBundle");
    }

    [HarmonyPostfix]
    private static void Postfix(string path, HashSet<UnityEngine.Object> ____legacyAssets)
    {
        PreserveOriginalSprite(path, ____legacyAssets);
    }

    internal static void PreserveOriginalSprite(string path, HashSet<UnityEngine.Object> legacyAssets)
    {
        // Registration happens before a level is selected. Scope by the exact
        // bundle filename here, rather than RunManager.levelCurrent.
        if (!string.Equals(Path.GetFileName(path), "MinecraftStrongholdLevel.repobundle", StringComparison.OrdinalIgnoreCase)) return;
        legacyAssets.RemoveWhere(asset => asset is TMP_SpriteAsset && asset &&
            string.Equals(asset.name, "emojis Extraction Point", StringComparison.Ordinal));
    }
}
