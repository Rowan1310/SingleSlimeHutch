
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using StardewValley;

namespace SingleSlimeHutch;

[HarmonyPatch(typeof(SlimeHutch), "isFull")]
internal static class SlimeHutchCapacityPatch
{
    private static bool Prefix(
        SlimeHutch __instance,
        ref bool __result
    )
    {
        __result = __instance.characters.Count >= 1;
        return false;
    }
}

[HarmonyPatch(typeof(SlimeHutch), nameof(SlimeHutch.DayUpdate))]
internal static class SlimeHutchProductionPatch
{
    private static readonly MethodInfo VanillaMin =
        AccessTools.Method(
            typeof(Math),
            nameof(Math.Min),
            new[] { typeof(int), typeof(int) }
        );

    private static readonly MethodInfo Replacement =
        AccessTools.Method(
            typeof(SlimeHutchProductionPatch),
            nameof(GetDailySlimeBallCount)
        );

    private static int GetDailySlimeBallCount(
        int vanillaCount,
        int waters
    )
    {
        return waters > 0 ? 10 : 0;
    }

    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions
    )
    {
        List<CodeInstruction> codes = instructions.ToList();

        int matches = codes.Count(
            code => code.Calls(VanillaMin)
        );

        if (matches != 1)
        {
            ModEntry.Log?.Log(
                $"SlimeHutch.DayUpdate: expected exactly one Math.Min(int, int) call, found {matches}. Production patch was skipped.",
                StardewModdingAPI.LogLevel.Error
            );

            return codes;
        }

        foreach (CodeInstruction code in codes)
        {
            if (code.Calls(VanillaMin))
            {
                code.opcode = OpCodes.Call;
                code.operand = Replacement;
                break;
            }
        }

        ModEntry.Log?.Log(
            "SlimeHutch.DayUpdate production patch applied.",
            StardewModdingAPI.LogLevel.Info
        );

        return codes;
    }
}

[HarmonyPatch]
internal static class SlimeBallContentsPatch
{
    private static MethodBase TargetMethod()
    {
        return AccessTools.Method(
            typeof(StardewValley.Object),
            "CheckForActionOnSlimeBall",
            new[] { typeof(Farmer), typeof(bool) }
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

        List<int> calls = new();

        for (int i = 2; i < codes.Count; i++)
        {
            if (codes[i].Calls(randomNext))
            {
                calls.Add(i);
            }
        }

        if (calls.Count != 1)
        {
            ModEntry.Log?.Log(
                $"CheckForActionOnSlimeBall: expected exactly one Random.Next(int, int) call, found {calls.Count}. Contents patch was skipped.",
                StardewModdingAPI.LogLevel.Error
            );

            return codes;
        }

        int callIndex = calls[0];

        if (
            !TryReadInt(codes[callIndex - 2], out int min) ||
            !TryReadInt(codes[callIndex - 1], out int max) ||
            min != 10 ||
            max != 21
        )
        {
            ModEntry.Log?.Log(
                "CheckForActionOnSlimeBall: expected Random.Next(10, 21) IL pattern was not found.",
                StardewModdingAPI.LogLevel.Error
            );

            return codes;
        }

        codes[callIndex - 2].opcode = OpCodes.Ldc_I4_S;
        codes[callIndex - 2].operand = (sbyte)50;

        codes[callIndex - 1].opcode = OpCodes.Ldc_I4_S;
        codes[callIndex - 1].operand = (sbyte)71;

        ModEntry.Log?.Log(
            "Slime Ball contents patch applied: Random.Next(50, 71).",
            StardewModdingAPI.LogLevel.Info
        );

        return codes;
    }
}
