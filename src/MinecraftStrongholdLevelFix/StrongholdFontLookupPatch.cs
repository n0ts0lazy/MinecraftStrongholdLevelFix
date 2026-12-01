using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// Keep the custom font and its material supplied by the installed base mod.
// The native TMP LoadFontAsset still runs; only REPOLib's game-font substitution
// is bypassed for this exact custom font. No substitute font/material is created.
[HarmonyPatch]
internal static class StrongholdFontLookupPatch
{
    private const string FontName = "1_Minecraft-Regular";
    private static readonly HashSet<int> reportedMissing = new();

    [HarmonyTargetMethod]
    private static MethodBase TargetMethod()
    {
        Type type = typeof(REPOLib.BundleLoader).Assembly.GetType("REPOLib.Patches.FontAssetMaterialPatch", true);
        return AccessTools.Method(type, "LoadFontAssetPrefix", new[] { typeof(TMP_Text) })
            ?? throw new MissingMethodException(type.FullName, "LoadFontAssetPrefix");
    }

    [HarmonyPrefix]
    private static bool Prefix(TMP_Text __0)
    {
        if (!Plugin.IsStrongholdLevel() || !__0 || !__0.font ||
            !string.Equals(__0.font.name, FontName, StringComparison.Ordinal))
        {
            return true;
        }

        TMP_FontAsset font = __0.font;
        if (font.material)
        {
            return false;
        }
        Texture atlas = font.atlasTextures != null && font.atlasTextures.Length > 0
            ? font.atlasTextures[0] : null;
        if (atlas)
        {
            foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
            {
                if (material && material.name == FontName + " Material" &&
                    material.HasProperty("_MainTex") && material.GetTexture("_MainTex") == atlas)
                {
                    font.material = material;
                    return false;
                }
            }
        }
        if (reportedMissing.Add(font.GetInstanceID()))
        {
            Plugin.Log.LogError("The base mod's Minecraft font material/atlas pair is not loaded. No replacement asset was substituted.");
        }
        return false;
    }
}
