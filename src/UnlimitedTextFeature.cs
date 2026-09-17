using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppTMPro;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace GoghUnlimitedText
{
    internal sealed class UnlimitedTextFeature
    {
        private const float ScanInterval = 2f;
        private static float _nextScanTime;

        public static void Initialize(HarmonyLib.Harmony harmony)
        {
            PatchSetter(harmony, typeof(TMP_InputField), "characterLimit", nameof(ForceZeroPrefix));
            PatchSetter(harmony, typeof(InputField), "characterLimit", nameof(ForceZeroPrefix));
            PatchMethod(harmony, typeof(TMP_InputField), "OnEnable", nameof(TmpEnablePostfix), true);

            PatchGameMethod(harmony, "BehaviourAssemblyDefinition",
                "Common.Prefabs.CommonInputField.CommonInputFieldBehaviour",
                "SetInputTextLengthLimit", nameof(ForceZeroPrefix));
            PatchGameMethod(harmony, "BehaviourAssemblyDefinition",
                "Common.Prefabs.CommonValidationInputField.CommonValidationInputFieldBehaviour",
                "SetInputTextLengthLimit", nameof(ForceMaxPrefix));
            PatchGameMethod(harmony, "BehaviourAssemblyDefinition",
                "Project.HomeScene.RoomScene.TextChatObject.TextChatInputFieldObject.TextChatInputLengthDisplayBehaviour",
                "InitBehaviour", nameof(ForceMaxPrefix));
            PatchGameMethod(harmony, "PresenterAssemblyDefinition",
                "Project.HomeScene.RoomMultiScene.MyMissionUIObject.MyMissionInputFieldObject.MyMissionInputFieldObjectPresenter",
                "IsOverMaxLength", nameof(NeverOverLengthPostfix), true);
            PatchGameMethod(harmony, "PresenterAssemblyDefinition",
                "Project.HomeScene.RoomMultiScene.MyMissionUIObject.MyMissionInputFieldObject.MyMissionInputFieldObjectPresenter",
                "ShortenString", nameof(NoShortenPostfix), true);
        }

        public static void Update()
        {
            if (Time.unscaledTime < _nextScanTime) return;
            _nextScanTime = Time.unscaledTime + ScanInterval;
            Scan();
        }

        public static void OnSceneLoaded() => _nextScanTime = 0f;

        internal static int Unlock(TMP_InputField field, string source)
        {
            List<string> changes = null;
            int limit = field.m_CharacterLimit;
            if (limit != 0)
            {
                field.m_CharacterLimit = 0;
                field.characterLimit = 0;
                (changes ??= new List<string>()).Add($"charLimit {limit}->0");
            }

            TMP_Text text = field.textComponent;
            if (text != null && text.overflowMode != TextOverflowModes.Overflow)
            {
                (changes ??= new List<string>()).Add($"overflow {text.overflowMode}->Overflow");
                text.overflowMode = TextOverflowModes.Overflow;
            }

            if (changes == null) return 0;

            if (GoghUnlimitedTextMod.VerboseLog)
            {
                MelonLogger.Msg($"[UnlimitedText] {source} {PathOf(field.gameObject)} :: {string.Join(", ", changes)}");
            }

            return changes.Count;
        }

        private static int UnlockLegacy(InputField field)
        {
            int limit = field.m_CharacterLimit;
            if (limit == 0) return 0;

            field.m_CharacterLimit = 0;
            field.characterLimit = 0;
            if (GoghUnlimitedTextMod.VerboseLog)
            {
                MelonLogger.Msg($"[UnlimitedText] scan {PathOf(field.gameObject)} :: uGUI charLimit {limit}->0");
            }

            return 1;
        }

        private static void Scan()
        {
            int changed = 0;

            foreach (UnityEngine.Object candidate in Resources.FindObjectsOfTypeAll(Il2CppType.Of<TMP_InputField>()))
            {
                try
                {
                    TMP_InputField field = candidate == null ? null : candidate.TryCast<TMP_InputField>();
                    if (field != null) changed += Unlock(field, "scan");
                }
                catch (Exception e)
                {
                    if (GoghUnlimitedTextMod.VerboseLog)
                        MelonLogger.Warning($"[UnlimitedText] TMP unlock failed: {e.Message}");
                }
            }

            foreach (UnityEngine.Object candidate in Resources.FindObjectsOfTypeAll(Il2CppType.Of<InputField>()))
            {
                try
                {
                    InputField field = candidate == null ? null : candidate.TryCast<InputField>();
                    if (field != null) changed += UnlockLegacy(field);
                }
                catch (Exception e)
                {
                    if (GoghUnlimitedTextMod.VerboseLog)
                        MelonLogger.Warning($"[UnlimitedText] uGUI unlock failed: {e.Message}");
                }
            }

            if (changed > 0 && GoghUnlimitedTextMod.VerboseLog)
                MelonLogger.Msg($"[UnlimitedText] unlocked {changed} restriction(s)");
        }

        internal static void ForceZeroPrefix(ref int __0) => __0 = 0;
        internal static void ForceMaxPrefix(ref int __0) => __0 = int.MaxValue;
        internal static void NeverOverLengthPostfix(ref bool __result) => __result = false;
        internal static void NoShortenPostfix(string __0, ref string __result) => __result = __0;

        internal static void TmpEnablePostfix(TMP_InputField __instance)
        {
            try
            {
                if (__instance != null) Unlock(__instance, "OnEnable");
            }
            catch
            {
                // A UI lifecycle hook must never break the game's OnEnable.
            }
        }

        private static void PatchSetter(HarmonyLib.Harmony harmony, Type type, string property, string patch)
        {
            Apply(harmony, AccessTools.PropertySetter(type, property),
                $"{type.Name}.set_{property}", patch, false);
        }

        private static void PatchMethod(HarmonyLib.Harmony harmony, Type type, string method, string patch, bool postfix = false)
        {
            Apply(harmony, AccessTools.Method(type, method), $"{type.Name}.{method}", patch, postfix);
        }

        private static void PatchGameMethod(HarmonyLib.Harmony harmony, string assembly, string typeName,
            string method, string patch, bool postfix = false)
        {
            Type type = GameTypes.Resolve(assembly, typeName);
            if (type == null)
            {
                MelonLogger.Warning($"[UnlimitedText] type not found: {typeName} (skipping {method})");
                return;
            }

            Apply(harmony, AccessTools.Method(type, method), $"{type.Name}.{method}", patch, postfix);
        }

        private static void Apply(HarmonyLib.Harmony harmony, MethodBase target, string label,
            string patch, bool postfix)
        {
            if (target == null)
            {
                MelonLogger.Warning($"[UnlimitedText] method not found: {label}");
                return;
            }

            try
            {
                HarmonyMethod method = new HarmonyMethod(
                    AccessTools.Method(typeof(UnlimitedTextFeature), patch));
                harmony.Patch(target,
                    prefix: postfix ? null : method,
                    postfix: postfix ? method : null);

                if (GoghUnlimitedTextMod.VerboseLog)
                    MelonLogger.Msg($"[UnlimitedText] patched {label} -> {patch}");
            }
            catch (Exception e)
            {
                MelonLogger.Warning($"[UnlimitedText] failed to patch {label}: {e.Message}");
            }
        }

        private static string PathOf(GameObject go)
        {
            if (go == null) return "<null>";

            string path = go.name;
            Transform parent = go.transform.parent;
            for (int depth = 0; parent != null && depth < 8; depth++)
            {
                path = parent.gameObject.name + "/" + path;
                parent = parent.parent;
            }

            return path;
        }
    }
}
