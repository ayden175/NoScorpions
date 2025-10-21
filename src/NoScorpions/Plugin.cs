using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace NoScorpions;

// This BepInAutoPlugin attribute comes from the Hamunii.BepInEx.AutoPlugin
// NuGet package, and it will generate the BepInPlugin attribute for you!
// For more info, see https://github.com/Hamunii/BepInEx.AutoPlugin
[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;

    private readonly Harmony _harmony = new(Id);

    private void Awake()
    {
        Log = Logger;
        Log.LogInfo($"Plugin {Name} is loaded!");

        _harmony.PatchAll(typeof(SingleItemSpawnerPatch));
        Log.LogInfo("Harmony patch SingleItemSpawnerPatch applied.");
    }
}
