using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace Lilly.FullyAutomaticDefaults
{
    internal static class Patch_HydroponicsDefaults
    {
        private static readonly System.Type CompType =
            AccessTools.TypeByName("FullyAutoHydroponicsThingComp.ThingComp_FullyAutoHydroponics");

        private static readonly FieldInfo AutoSowField =
            CompType == null ? null : AccessTools.Field(CompType, "autoSow");

        private static readonly FieldInfo AutoHarvestField =
            CompType == null ? null : AccessTools.Field(CompType, "autoHarvest");

        private static readonly FieldInfo AutoStoreField =
            CompType == null ? null : AccessTools.Field(CompType, "autoStore");

        public static void Postfix(object __instance)
        {
            // PostPostMake is also called during deserialization in some creation paths.
            // Do not replace values while Scribe is loading a saved building.
            if (Scribe.mode != LoadSaveMode.Inactive || __instance == null)
                return;

            FullyAutomaticDefaultsSettings settings = LillyFullyAutomaticDefaultsMod.Settings;
            if (settings == null)
                return;

            AutoSowField?.SetValue(__instance, settings.hydroAutoSow);
            AutoHarvestField?.SetValue(__instance, settings.hydroAutoHarvest);
            AutoStoreField?.SetValue(__instance, settings.hydroAutoStore);
        }
    }
}
