using HarmonyLib;
using System.Collections.Generic;
using Photon.Pun;

namespace NoScorpions;

public class SingleItemSpawnerPatch
{
    [HarmonyPatch(typeof(SingleItemSpawner), nameof(SingleItemSpawner.TrySpawnItems))]
    [HarmonyPrefix]
    static bool TrySpawnItemsPrefix(SingleItemSpawner __instance, ref List<PhotonView> __result)
    {
        if (__instance.prefab != null)
        {
            if (__instance.prefab.GetComponent<Scorpion>() != null)
            {
                Plugin.Log.LogDebug("Scorpion spawn prevented.");
                __result = new List<PhotonView>();
                return false;
            }
        }
        return true;
    }
}