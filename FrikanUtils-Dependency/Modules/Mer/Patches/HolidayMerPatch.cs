using System;
using System.Collections.Generic;
using System.Reflection;
using FrikanUtils.Utilities;
using HarmonyLib;
using LabApi.Features.Console;
using MapGeneration.Holidays;
using MER.Features.Objects;
using MER.Features.Serializable.Schematics;
using Utils.NonAllocLINQ;

namespace FrikanUtils.Modules.Mer.Patches;

[HarmonyPatch]
internal static class HolidayMerPatch
{
    internal static readonly List<SchematicObject> ApplicableSchematics = [];
    
    [HarmonyPrepare]
    public static bool OnPrepare(MethodBase _)
    {
        return ModuleManager.ModuleEnabled(AvailableModules.Mer);
    }

    [HarmonyPatch(nameof(SchematicObject), nameof(SchematicObject.CreateRecursiveFromID))]
    [HarmonyPrefix]
    // ReSharper disable once InconsistentNaming
    // Cannot use types in method signature as MER might be missing
    public static bool OnCreateObject(object __instance, int id, object blocks)
    {
        if (__instance is not SchematicObject schematicObject
            || blocks is not List<SchematicBlockData> schematicBlocks)
        {
            return true;
        }
        
        // If it isn't applicable, no additional checks are needed
        if (!ApplicableSchematics.Contains(schematicObject))
        {
            return true;
        }

        if (!schematicBlocks.TryGetFirst(x => x.ObjectId == id, out var block))
        {
            return true;
        }

        var separatorIndex = block.Name.IndexOf(';');
        if (separatorIndex < 0)
        {
            // The separator is not even included, so no need to check holidays
            return true;
        }

        var split = block.Name.Substring(0, separatorIndex).Split(',');
        foreach (var holiday in split)
        {
            if (Enum.TryParse(holiday, true, out HolidayType type) && type.IsActive())
            {
                return true;
            }
        }

        return false;
    }
}