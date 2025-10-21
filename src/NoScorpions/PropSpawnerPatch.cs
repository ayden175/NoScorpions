using HarmonyLib;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

namespace NoScorpions;

public class PropSpawnerPatch
{
    [HarmonyPatch(typeof(SingleItemSpawner), nameof(SingleItemSpawner.TrySpawnItems))]
    [HarmonyPrefix]
    static bool TrySpawnItemsPrefix(SingleItemSpawner __instance, ref List<PhotonView> __result)
    {
        Plugin.Log.LogDebug("SingleItemSpawner.TrySpawnItems called. Preventing item spawn.");
        if (__instance.prefab != null)
        {
            Plugin.Log.LogDebug($"Prefab attempted to spawn: {__instance.prefab.name}");
            if (__instance.prefab.GetComponent<Scorpion>() != null)
            {
                Plugin.Log.LogDebug("Scorpion spawn prevented.");
                __result = new List<PhotonView>();
                return false;
            }
        }
        return true;
    }

    [HarmonyPatch(typeof(Mob), nameof(Mob.Awake))]
    [HarmonyPrefix]
    static bool AwakePrefix(Mob __instance)
    {
        if (__instance is Scorpion)
        {
            Plugin.Log.LogDebug("Scorpion Awake called.");
        }
        
        return true;
    }
}