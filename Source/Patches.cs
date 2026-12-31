using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace Lilly.FullyAutomaticDefaults
{
    internal static class Patches
    {
        public static void Install(Harmony harmony)
        {
            InstallGrowingZonePatch(harmony);
            InstallGrowingZoneRemovalPatch(harmony);
            InstallHydroponicsPatch(harmony);
        }

        private static void InstallGrowingZonePatch(Harmony harmony)
        {
            MethodInfo target = AccessTools.Method(
                typeof(Zone_Growing),
                "AddCell",
                new[] { typeof(IntVec3) });

            MethodInfo postfix = AccessTools.Method(
                typeof(Patch_GrowingZoneDefaults),
                nameof(Patch_GrowingZoneDefaults.Postfix));

            if (target == null || postfix == null)
            {
                Log.Warning("[Lilly Fully Automatic Defaults] Could not locate Zone_Growing.AddCell.");
                return;
            }

            harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        }

        private static void InstallGrowingZoneRemovalPatch(Harmony harmony)
        {
            MethodInfo target = AccessTools.Method(
                typeof(ZoneManager),
                "DeregisterZone",
                new[] { typeof(Zone) });

            MethodInfo prefix = AccessTools.Method(
                typeof(Patch_GrowingZoneDefaults),
                nameof(Patch_GrowingZoneDefaults.PrefixZoneRemoval));

            if (target == null || prefix == null)
            {
                Log.Warning("[Lilly Fully Automatic Defaults] Could not locate ZoneManager.DeregisterZone; zone tracking will be released when its map is collected.");
                return;
            }

            harmony.Patch(target, prefix: new HarmonyMethod(prefix));
        }

        private static void InstallHydroponicsPatch(Harmony harmony)
        {
            Type compType = AccessTools.TypeByName(
                "FullyAutoHydroponicsThingComp.ThingComp_FullyAutoHydroponics");

            if (compType == null)
            {
                Log.Warning("[Lilly Fully Automatic Defaults] FullyAutomaticHydroponics is not loaded; hydroponics defaults will be skipped.");
                return;
            }

            MethodInfo target = AccessTools.Method(compType, "PostPostMake");
            MethodInfo postfix = AccessTools.Method(
                typeof(Patch_HydroponicsDefaults),
                nameof(Patch_HydroponicsDefaults.Postfix));

            if (target == null || postfix == null)
            {
                Log.Warning("[Lilly Fully Automatic Defaults] Could not locate the hydroponics component initialization method.");
                return;
            }

            harmony.Patch(target, postfix: new HarmonyMethod(postfix));
        }
    }
}
