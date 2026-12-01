using HarmonyLib;
using UnityEngine;

namespace MinecraftStrongholdLevelFix;

// Both native custom-item and valuable trackers call this positioning method.
[HarmonyPatch(typeof(Map), nameof(Map.CustomPositionSet))]
internal static class StrongholdMapMarkerPatch
{
    [HarmonyPostfix]
    private static void Postfix(Map __instance, Transform transformTarget, Transform transformSource)
    {
        if (!Plugin.IsStrongholdLevel()) return;

        // Use the same target-height sample as the native trackers' alpha logic.
        MapLayer layer = __instance.GetLayerParent(transformSource.position.y + 1f);
        Vector3 position = transformTarget.position;
        // Floor drawings are just above zero; masks are at 0.1. Keep the icon
        // visible over revealed floors but underneath that layer's room mask.
        position.y = layer.transform.position.y + 0.02f;
        transformTarget.position = position;

        MapCustomEntity marker = transformTarget.GetComponent<MapCustomEntity>();
        if (!marker || !marker.mapCustom) return;
        RoomVolumeCheck check = transformSource.GetComponentInParent<RoomVolumeCheck>();
        if (!check || check.CurrentRooms == null) return;
        foreach (RoomVolume room in check.CurrentRooms)
        {
            // Native RoomVolume.SetExplored drives MapModule.Hide and destroys
            // the mask after its animation. Let that lifecycle own revelation.
            if (room && room.MapModule)
            {
                marker.mapCustom.Hide();
                return;
            }
        }
    }
}

// Register the existing cosmetic icon through native MapCustom.Start/AddToMap.
// Room-mask revelation above controls visibility; item discovery stays native.
[HarmonyPatch(typeof(CosmeticWorldObject), "Start")]
internal static class StrongholdCosmeticMapRegistrationPatch
{
    [HarmonyPostfix]
    private static void Postfix(CosmeticWorldObject __instance)
    {
        if (!Plugin.IsStrongholdLevel()) return;
        ValuableDiscoverCustom discovery = __instance.GetComponent<ValuableDiscoverCustom>();
        if (!discovery || !discovery.hasCustomMap || discovery.customMap == null) return;
        foreach (MapCustom marker in discovery.customMap)
        {
            if (!marker) continue;
            marker.autoAdd = true;
            marker.enabled = true;
        }
    }
}

// Native DiscoverRPC also calls Add. Retain the already registered cosmetic icon.
[HarmonyPatch(typeof(MapCustom), nameof(MapCustom.Add))]
internal static class StrongholdCosmeticMapDuplicatePatch
{
    [HarmonyPrefix]
    private static bool Prefix(MapCustom __instance, MapCustomEntity ___mapCustomEntity)
    {
        if (!Plugin.IsStrongholdLevel() || !__instance.GetComponentInParent<CosmeticWorldObject>()) return true;
        return !___mapCustomEntity;
    }
}
