
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace SingleSlimeHutch;

internal sealed class ModEntry : Mod
{
    internal static IMonitor Log { get; private set; }

    private Harmony HarmonyInstance;

    public override void Entry(IModHelper helper)
    {
        Log = Monitor;

        try
        {
            HarmonyInstance = new Harmony(ModManifest.UniqueID);

            // Register our normal Stardew patches.
            HarmonyInstance.PatchAll(Assembly.GetExecutingAssembly());

            // Wait until all mods have finished loading.
            helper.Events.GameLoop.GameLaunched += OnGameLaunched;

            Monitor.Log(
                "SingleSlimeHutch initialized. Manual Slime Ball yield: 50-70 Slime.",
                LogLevel.Info
            );
        }
        catch (Exception ex)
        {
            Monitor.Log(
                $"Failed to initialize patches: {ex}",
                LogLevel.Error
            );
        }
    }

    private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
    {
        try
        {
            DeluxeGrabberFixSlimeBallPatch.Apply(HarmonyInstance, Helper);
        }
        catch (Exception ex)
        {
            Monitor.Log(
                $"Failed to integrate with DeluxeGrabberFix: {ex}",
                LogLevel.Error
            );
        }
    }
}
