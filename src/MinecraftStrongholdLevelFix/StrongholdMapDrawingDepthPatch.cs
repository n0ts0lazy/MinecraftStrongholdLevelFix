using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// Native AddFloor/AddWall call this once for their newly generated map object.
// Source geometry, marker dimensions in X/Z and room exploration stay native.
[HarmonyPatch(typeof(Map), "MapObjectSetup")]
internal static class StrongholdMapDrawingDepthPatch
{
    [HarmonyPrefix]
    private static void Prefix(Map __instance, GameObject _object)
    {
        if (!Plugin.IsStrongholdLevel()) return;
        Transform graphic = _object.transform;
        Vector3 position = graphic.localPosition;
        // Layer ownership already records height. Flatten within that band so
        // the second step cannot project through the native room mask at 0.1.
        position.y = 0f;
        graphic.localPosition = position;

        // The native wall mesh is 0.4 units high, with Stronghold local Y scales
        // up to 2. Its unscaled top crosses the room/question graphics at
        // 0.1/0.13. Apply the existing map scale to drawing height only.
        Vector3 scale = graphic.localScale;
        scale.y *= __instance.Scale;
        graphic.localScale = scale;
    }
}
