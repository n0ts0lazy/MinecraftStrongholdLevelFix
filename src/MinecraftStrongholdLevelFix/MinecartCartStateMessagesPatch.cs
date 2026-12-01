using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(PhysGrabCart), "StateMessages")]
internal static class MinecartCartStateMessagesPatch
{
	[HarmonyPrefix]
	private static bool Prefix(PhysGrabCart __instance)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((Component)__instance).GetComponent<MinecartReplacementMarker>() == (Object)null)
		{
			return true;
		}
		PhysGrabObject component = ((Component)__instance).GetComponent<PhysGrabObject>();
		if ((bool?)AccessTools.Field(typeof(PhysGrabObject), "grabbedLocal")?.GetValue(component) == true)
		{
			string text = AccessTools.Field(typeof(PhysGrabCart), "currentState")?.GetValue(__instance)?.ToString();
			bool flag = text == "Handled";
			ItemInfoExtraUI.instance.ItemInfoText(flag ? "Mode: Strong" : "Mode: Weak", flag ? new Color(0.2f, 0.8f, 0.1f) : new Color(1f, 0.46f, 0f));
		}
		return false;
	}
}
