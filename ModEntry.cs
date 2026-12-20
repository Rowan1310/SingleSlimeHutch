
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI;

namespace SingleSlimeHutch;

internal sealed class ModEntry : Mod
{
    internal static IMonitor Log { get; private set; }

    public override void Entry(IModHelper helper)
    {
        Log = Monitor;

        try
        {
            var harmony = new Harmony(ModManifest.UniqueID);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

            Monitor.Log(
                "SingleSlimeHutch patches registered. Target behavior: one slime, up to 10 Slime Balls when the hutch has water, and 50-70 Slime per ball.",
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
}
