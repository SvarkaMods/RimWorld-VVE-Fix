using HarmonyLib;
using Verse;
using System;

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

    // Патч применяется ТОЛЬКО если у игрока установлен мод Customize Weapon (CWF)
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

    // Точечный фильтр лога (глушим только ошибки VVE/VF, не затрагивая чужие моды)
    [HarmonyPatch(typeof(Log), nameof(Log.Error))]
    public static class Patch_Log_Filter
    {
        public static bool Prefix(string text)
        {
            if (text == null) return true;

            if (text.Contains("RNShot50Cal") ||
                text.Contains("VVE_GarageAutoDoor") ||
                (text.Contains("Could not resolve cross-reference") && (text.Contains("VVE_") || text.Contains("VF_"))))
            {
                return false;
            }
            return true;
        }
    }

    // Глушим предупреждения о переводе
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
}
                                                                                                                                                                                             �>                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      
