using System;
using BepInEx;
using HarmonyLib;

namespace GrukliBloodForBloodAnyTarget
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.akrok.grukli.bloodforbloodanytarget";
        public const string PluginName = "Grukli Blood for Blood Any Target";
        public const string PluginVersion = "1.0.0";

        private void Awake()
        {
            new Harmony(PluginGuid).PatchAll();
            Logger.LogInfo("Loaded: Blood for Blood can target any monster.");
        }
    }

    [HarmonyPatch(typeof(Globals), "GetCardData", new[] { typeof(string), typeof(bool) })]
    internal static class BloodForBloodTargetPatch
    {
        private static void Postfix(string __0, CardData __result)
        {
            if (__result != null && IsBloodForBlood(__0))
            {
                __result.TargetPosition = Enums.CardTargetPosition.Anywhere;
            }
        }

        private static bool IsBloodForBlood(string cardId)
        {
            return cardId != null &&
                   cardId.StartsWith("bloodforblood", StringComparison.OrdinalIgnoreCase);
        }
    }
}
