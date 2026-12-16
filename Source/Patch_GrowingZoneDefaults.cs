using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.FullyAutomaticDefaults
{
    internal static class Patch_GrowingZoneDefaults
    {
        private static readonly HashSet<Zone_Growing> InitializedZones =
            new HashSet<Zone_Growing>();

        private static readonly System.Type ManagerType =
            AccessTools.TypeByName("FullyAutomaticGrowingZone.FullyAutomaticGrowingZoneManager");

        private static readonly MethodInfo GetManagerMethod =
            ManagerType == null
                ? null
                : AccessTools.Method(typeof(Map), "GetComponent", new System.Type[0])
                    ?.MakeGenericMethod(ManagerType);

        public static void Postfix(Zone_Growing __instance, IntVec3 c)
        {
            // Zone_Growing.AddCell can also run while loading saved zone data.
            // Saved settings must remain authoritative.
            if (Scribe.mode != LoadSaveMode.Inactive || __instance == null)
                return;

            Map map = __instance.Map;
            if (map == null || ManagerType == null || GetManagerMethod == null)
                return;

            object manager = GetManagerMethod.Invoke(map, null);
            if (manager == null || !InitializedZones.Add(__instance))
                return;

            FullyAutomaticDefaultsSettings settings = LillyFullyAutomaticDefaultsMod.Settings;
            if (settings == null)
                return;

            bool changed = false;

            HashSet<Zone_Growing> autoSowZones =
                AccessTools.Field(ManagerType, "autoSowZones")?.GetValue(manager) as HashSet<Zone_Growing>;
            HashSet<Zone_Growing> autoHarvestZones =
                AccessTools.Field(ManagerType, "autoHarvestZones")?.GetValue(manager) as HashSet<Zone_Growing>;
            HashSet<Zone_Growing> autoStoreZones =
                AccessTools.Field(ManagerType, "autoStoreZones")?.GetValue(manager) as HashSet<Zone_Growing>;

            if (settings.growingAutoSow && autoSowZones != null)
            {
                changed |= autoSowZones.Add(__instance);

                HashSet<IntVec3> pendingCells =
                    AccessTools.Field(ManagerType, "pendingCellsToSow")?.GetValue(manager) as HashSet<IntVec3>;

                if (pendingCells != null)
                {
                    foreach (IntVec3 cell in __instance.Cells)
                        pendingCells.Add(cell);
                }
            }

            if (settings.growingAutoHarvest && autoHarvestZones != null)
                changed |= autoHarvestZones.Add(__instance);

            if (settings.growingAutoStore && autoStoreZones != null)
                changed |= autoStoreZones.Add(__instance);

            if (changed)
                AccessTools.Method(ManagerType, "RebuildActiveCache")?.Invoke(manager, null);
        }
    }
}
