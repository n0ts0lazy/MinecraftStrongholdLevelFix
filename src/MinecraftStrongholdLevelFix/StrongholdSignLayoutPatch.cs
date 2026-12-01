using System;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(TextMeshPro), "Awake")]
internal static class StrongholdSignLayoutPatch
{
	[HarmonyPostfix]
	private static void Postfix(TextMeshPro __instance)
	{
		Apply(__instance);
	}

	internal static void Apply(TextMeshPro text)
	{
		if (!Plugin.IsStrongholdLevel() || !text || !text.font ||
			text.font.name != "1_Minecraft-Regular" || !text.transform.parent) return;
		string parentName = text.transform.parent.name;
		if (parentName != "Sign" && !parentName.StartsWith("Sign (", StringComparison.Ordinal) &&
			!parentName.StartsWith("Wall Sign", StringComparison.Ordinal)) return;

		// Serialized signs use font size 1 but legacy auto-size limits 18..72.
		// Keep their font, content, rect and margins. Configure native TMP layout
		// once at Awake, before rendering, using the authored size as the ceiling.
		float authoredSize = text.fontSize;
		if (authoredSize <= 0f) return;
		text.textWrappingMode = TextWrappingModes.Normal;
		text.fontSizeMax = authoredSize;
		text.fontSizeMin = Mathf.Min(authoredSize, 0.05f);
		text.enableAutoSizing = true;
		text.overflowMode = TextOverflowModes.Truncate;
	}
}
