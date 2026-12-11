using HarmonyLib;
using Verse;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;

namespace VVEFixDLL
{
    [StaticConstructorOnStartup]
    public static class Main
    {
        static Main()
        {
            var harmony = new Harmony("DeepSeek.VVE.Fix.Doors");
            harmony.PatchAll();
            ForcePurgeScytheman();
        }

        // ������������� �������� Scytheman � ��� ����� �� ��� ������ � ���� ���� ��� ������
        private static void ForcePurgeScytheman()
        {
            try
            {
                // 1. ������ ��� ������ �� ���� �������� ������������� (������� ������ �������)
                foreach (var cat in DefDatabase<DesignationCategoryDef>.AllDefsListForReading)
                {
                    if (cat == null) continue;

                    var resolvedList = Traverse.Create(cat).Field("resolvedDesignators").GetValue<List<Designator>>();
                    if (resolvedList != null)
                    {
                        resolvedList.RemoveAll(IsBrokenOrScytheman);
                    }
                }

                // 2. ������� ����� �� ���� VehicleBuildDef ����� ���������
                var vehicleBuildDefType = AccessTools.TypeByName("Vehicles.VehicleBuildDef");
                if (vehicleBuildDefType != null)
                {
                    var dbType = typeof(DefDatabase<>).MakeGenericType(vehicleBuildDefType);
                    var allDefs = Traverse.Create(dbType).Property("AllDefsListForReading").GetValue<System.Collections.IList>();
                    var removeMethod = AccessTools.Method(dbType, "Remove");

                    if (allDefs != null && removeMethod != null)
                    {
                        var toRemove = new List<object>();
                        foreach (var def in allDefs)
                        {
                            var d = def as Def;
                            var thingToSpawn = Traverse.Create(def).Field("thingToSpawn").GetValue();
                            if ((d?.defName != null && d.defName.Contains("Scytheman")) || thingToSpawn == null)
                            {
                                toRemove.Add(def);
                            }
                        }

                        foreach (var badDef in toRemove)
                        {
                            removeMethod.Invoke(null, new[] { badDef });
                        }
                    }
                }
            }
            catch { }
        }

        public static bool IsBrokenOrScytheman(Designator d)
        {
            if (d is Designator_Build build && build.PlacingDef != null)
            {
                if (build.PlacingDef.defName != null && build.PlacingDef.defName.Contains("Scytheman"))
                    return true;

                if (build.PlacingDef.GetType().Name == "VehicleBuildDef")
                {
                    var thingToSpawn = Traverse.Create(build.PlacingDef).Field("thingToSpawn").GetValue();
                    if (thingToSpawn == null) return true;
                }
            }
            return false;
        }
    }

    [HarmonyPatch(typeof(ThingDef), nameof(ThingDef.Named))]
    public static class Patch_ThingDef_Named
    {
        public static bool Prefix(string defName, ref ThingDef __result)
        {
            try
            {
                if (defName == "VVE_GarageAutoDoorOpenedOpened")
                {
                    __result = DefDatabase<ThingDef>.GetNamedSilentFail("VVE_GarageAutoDoorOpened");
                    if (__result != null) return false;
                }
                if (defName == "VVE_GarageAutoDoorLargeOpenedOpened")
                {
                    __result = DefDatabase<ThingDef>.GetNamedSilentFail("VVE_GarageAutoDoorLargeOpened");
                    if (__result != null) return false;
                }
                if (defName == "VVE_GarageAutoDoorSmallOpenedOpened")
                {
                    __result = DefDatabase<ThingDef>.GetNamedSilentFail("VVE_GarageAutoDoorSmallOpened");
                    if (__result != null) return false;
                }
            }
            catch { }
            return true;
        }
    }

    // ���� ����������� ������ ���� � ������ ���������� ��� Customize Weapon (CWF)
    [HarmonyPatch("CWF.CompAbilityProvider", "PruneStoredStates")]
    public static class Patch_CWF_Optimization
    {
        public static bool Prepare()
        {
            return AccessTools.TypeByName("CWF.CompAbilityProvider") != null;
        }

        public static Exception Finalizer(Exception __exception)
        {
            return null;
        }
    }

    // �������� ������ ���� (������ ������ ������ VVE/VF, �� ���������� ����� ����)
    [HarmonyPatch(typeof(Log), nameof(Log.Error))]
    public static class Patch_Log_Filter
    {
        public static bool Prefix(string text)
        {
            if (text == null) return true;

            if (text.Contains("RNShot50Cal") ||
                text.Contains("VVE_GarageAutoDoor") ||
                text.Contains("Scytheman") ||
                (text.Contains("Could not resolve cross-reference") && (text.Contains("VVE_") || text.Contains("VF_"))))
            {
                return false;
            }
            return true;
        }
    }

    // ������ �������������� � ��������
    [HarmonyPatch(typeof(Log), nameof(Log.Warning))]
    public static class Patch_Log_Warning_Filter
    {
        public static bool Prefix(string text)
        {
            if (text != null && (text.Contains("Translation data for language") || text.Contains("Translation report")))
            {
                return false;
            }
            return true;
        }
    }

    // ���������: �������� ������ ������� ��� ����� ������� ������ ������ �������
    [HarmonyPatch(typeof(DesignationCategoryDef), nameof(DesignationCategoryDef.ResolvedAllowedDesignators), MethodType.Getter)]
    public static class Patch_RemoveEmptyVehicleSquare_Resolved
    {
        public static void Postfix(ref IEnumerable<Designator> __result)
        {
            if (__result != null)
                __result = __result.Where(d => !Main.IsBrokenOrScytheman(d));
        }
    }

    [HarmonyPatch(typeof(DesignationCategoryDef), nameof(DesignationCategoryDef.AllResolvedDesignators), MethodType.Getter)]
    public static class Patch_RemoveEmptyVehicleSquare_All
    {
        public static void Postfix(ref List<Designator> __result)
        {
            if (__result != null)
                __result.RemoveAll(Main.IsBrokenOrScytheman);
        }
    }
}
                                          
