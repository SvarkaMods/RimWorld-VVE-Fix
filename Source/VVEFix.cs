using HarmonyLib;
using Verse;
using RimWorld;
using System;
using System.Collections.Generic;

namespace VVEFixDLL
{
    [StaticConstructorOnStartup]
    public static class Main
    {
        static Main()
        {
            var harmony = new Harmony("DeepSeek.VVE.Fix.Doors");
            harmony.PatchAll();
        }
    }

    [HarmonyPatch(typeof(ThingDef), nameof(ThingDef.Named))]
    public static class Patch_ThingDef_Named
    {
        public static bool Prefix(string defName, ref ThingDef __result)
        {
            if (defName == null || !defName.StartsWith("VVE_GarageAutoDoor", StringComparison.Ordinal))
                return true;

            if (defName == "VVE_GarageAutoDoorOpenedOpened")
            {
                __result = DefDatabase<ThingDef>.GetNamedSilentFail("VVE_GarageAutoDoorOpened");
                if (__result != null) return false;
            }
            else if (defName == "VVE_GarageAutoDoorLargeOpenedOpened")
            {
                __result = DefDatabase<ThingDef>.GetNamedSilentFail("VVE_GarageAutoDoorLargeOpened");
                if (__result != null) return false;
            }
            else if (defName == "VVE_GarageAutoDoorSmallOpenedOpened")
            {
                __result = DefDatabase<ThingDef>.GetNamedSilentFail("VVE_GarageAutoDoorSmallOpened");
                if (__result != null) return false;
            }
            return true;
        }
    }

    [HarmonyPatch("CWF.CompAbilityProvider", "PruneStoredStates")]
    public static class Patch_CWF_Optimization
    {
        public static bool Prepare() => AccessTools.TypeByName("CWF.CompAbilityProvider") != null;

        public static Exception Finalizer(Exception __exception)
        {
            if (__exception is NullReferenceException) return null;
            return __exception;
        }
    }

    [HarmonyPatch(typeof(Log), nameof(Log.Error))]
    public static class Patch_Log_Filter
    {
        public static bool Prefix(string text)
        {
            if (text == null) return true;

            if (text.IndexOf("VVE_GarageAutoDoor", StringComparison.Ordinal) >= 0 ||
                text.IndexOf("VVE_Scytheman", StringComparison.Ordinal) >= 0)
            {
                return false;
            }
            return true;
        }
    }

    public static class DesignatorFilter
    {
        public static bool IsBrokenDesignator(Designator d)
        {
            if (d is Designator_Build build && build.PlacingDef != null)
            {
                if (build.PlacingDef.defName != null && build.PlacingDef.defName.Contains("Scytheman"))
                    return true;
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(DesignationCategoryDef), nameof(DesignationCategoryDef.AllResolvedDesignators), MethodType.Getter)]
    public static class Patch_RemoveEmptyVehicleSquare_All
    {
        public static void Postfix(ref List<Designator> __result)
        {
            if (__result != null && __result.Count > 0)
                __result.RemoveAll(DesignatorFilter.IsBrokenDesignator);
        }
    }
}