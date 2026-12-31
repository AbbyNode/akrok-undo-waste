
using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using CardData = Cards.CardRealtimeData;
using CardTargetData = Cards.Data.CardTargetData;

namespace GrukliBloodForBloodAnyTarget
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid =
            "com.akrok.grukli.bloodforbloodanytarget";

        public const string PluginName =
            "Grukli Blood for Blood Any Target";

        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;

            new Harmony(PluginGuid).PatchAll();

            Logger.LogInfo(
                "Loaded: Blood for Blood Any Target."
            );
        }
    }

    [HarmonyPatch(typeof(Globals), "GetCardData",
        new[] { typeof(string), typeof(bool) })]
    internal static class BloodForBloodTargetPatch
    {
        private static readonly FieldInfo TargetDataField =
            AccessTools.Field(typeof(CardData), "targetData");

        private static readonly FieldInfo TargetPositionField =
            AccessTools.Field(
                typeof(CardTargetData), "targetPosition"
            );

        private static bool loggedSuccess = false;
        private static bool loggedError = false;

        private static void Postfix(string __0, CardData __result)
        {
            if (__result == null || !IsBloodForBlood(__0))
                return;

            if (TargetDataField == null ||
                TargetPositionField == null)
            {
                if (!loggedError)
                {
                    Plugin.Log.LogError(
                        "Could not locate targetData or targetPosition."
                    );

                    loggedError = true;
                }

                return;
            }

            try
            {
                object targetData =
                    TargetDataField.GetValue(__result);

                if (targetData == null)
                    return;

                TargetPositionField.SetValue(
                    targetData,
                    Enums.CardTargetPosition.Anywhere
                );

                if (!loggedSuccess)
                {
                    Plugin.Log.LogInfo(
                        "Successfully set Blood for Blood target " +
                        "position to Anywhere."
                    );

                    loggedSuccess = true;
                }
            }
            catch (Exception ex)
            {
                if (!loggedError)
                {
                    Plugin.Log.LogError(
                        "Failed to change Blood for Blood targeting: " +
                        ex
                    );

                    loggedError = true;
                }
            }
        }

        private static bool IsBloodForBlood(string cardId)
        {
            return cardId != null &&
                cardId.StartsWith(
                    "bloodforblood",
                    StringComparison.OrdinalIgnoreCase
                );
        }
    }
}
