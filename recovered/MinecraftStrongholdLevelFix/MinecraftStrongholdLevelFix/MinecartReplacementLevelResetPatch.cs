using HarmonyLib;

namespace MinecraftStrongholdLevelFix;

[HarmonyPatch(typeof(RunManager), "ChangeLevel")]
internal static class MinecartReplacementLevelResetPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		MinecartReplacementController.ResetForLevelLoad();
	}
}
