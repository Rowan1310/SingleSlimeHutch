
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Utilities;
using StardewValley;

namespace SingleSlimeHutch;

internal static class DeluxeGrabberFixSlimeBallPatch
{
    private const string DeluxeGrabberFixId = "Rafia.DeluxeGrabberFix";

    private static bool Applied;

    internal static void Apply(Harmony harmony, IModHelper helper)
    {
        if (Applied)
            return;

        if (!helper.ModRegistry.IsLoaded(DeluxeGrabberFixId))
        {
            ModEntry.Log.Log(
                "DeluxeGrabberFix was not detected. Its integration patch was skipped.",
                LogLevel.Info
            );

            return;
        }

        Type grabberType = AccessTools.TypeByName(
            "DeluxeGrabberFix.Grabbers.SlimeHutchGrabber"
        );

        if (grabberType == null)
        {
            ModEntry.Log.Log(
                "Could not find DeluxeGrabberFix SlimeHutchGrabber type.",
                LogLevel.Warn
            );

            return;
        }

        MethodInfo target = AccessTools.Method(
            grabberType,
            "GrabObject",
            new[]
            {
                typeof(Microsoft.Xna.Framework.Vector2),
                typeof(StardewValley.Object)
            }
        );

        if (target == null)
        {
            ModEntry.Log.Log(
                "Could not find DeluxeGrabberFix SlimeHutchGrabber.GrabObject method.",
                LogLevel.Warn
            );

            return;
        }

        harmony.Patch(
            target,
            transpiler: new HarmonyMethod(
                typeof(DeluxeGrabberFixSlimeBallPatch),
                nameof(Transpiler)
            )
        );

        Applied = true;

        ModEntry.Log.Log(
            "DeluxeGrabberFix integration applied: Slime Ball yield changed to 50-70 while preserving its original Petrified Slime logic.",
            LogLevel.Info
        );
    }

    private static bool TryReadInt(
        CodeInstruction instruction,
        out int value
    )
    {
        value = 0;

        if (instruction.opcode == OpCodes.Ldc_I4_M1)
        {
            value = -1;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_0)
        {
            value = 0;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_1)
        {
            value = 1;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_2)
        {
            value = 2;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_3)
        {
            value = 3;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_4)
        {
            value = 4;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_5)
        {
            value = 5;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_6)
        {
            value = 6;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_7)
        {
            value = 7;
            return true;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_8)
        {
            value = 8;
            return true;
        }

        if (
            instruction.opcode == OpCodes.Ldc_I4_S &&
            instruction.operand is sbyte shortValue
        )
        {
            value = shortValue;
            return true;
        }

        if (
            instruction.opcode == OpCodes.Ldc_I4 &&
            instruction.operand is int intValue
        )
        {
            value = intValue;
            return true;
        }

        return false;
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions
    )
    {
        List<CodeInstruction> codes = instructions.ToList();

        MethodInfo randomNext = AccessTools.Method(
            typeof(Random),
            nameof(Random.Next),
            new[] { typeof(int), typeof(int) }
        );

        List<int> matches = new();

        for (int i = 2; i < codes.Count; i++)
        {
            if (codes[i].Calls(randomNext))
                matches.Add(i);
        }

        if (matches.Count != 1)
        {
            ModEntry.Log.Log(
                $"DeluxeGrabberFix transpiler: expected one Random.Next(int, int) call, found {matches.Count}. Original method was preserved.",
                LogLevel.Error
            );

            return codes;
        }

        int callIndex = matches[0];

        if (
            !TryReadInt(codes[callIndex - 2], out int min) ||
            !TryReadInt(codes[callIndex - 1], out int max) ||
            min != 10 ||
            max != 21
        )
        {
            ModEntry.Log.Log(
                "DeluxeGrabberFix transpiler: expected Random.Next(10, 21) was not found. Original method was preserved.",
                LogLevel.Error
            );

            return codes;
        }

        // Change Random.Next(10, 21) to Random.Next(50, 71).
        // This preserves the original random generator and all
        // subsequent Petrified Slime drop calculations.

        codes[callIndex - 2].opcode = OpCodes.Ldc_I4_S;
        codes[callIndex - 2].operand = (sbyte)50;

        codes[callIndex - 1].opcode = OpCodes.Ldc_I4_S;
        codes[callIndex - 1].operand = (sbyte)71;

        ModEntry.Log.Log(
            "DeluxeGrabberFix Slime Ball yield successfully patched: Random.Next(50, 71).",
            LogLevel.Info
        );

        return codes;
    }
}
