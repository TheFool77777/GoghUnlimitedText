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
        private const float MissionViewportInsetX = 40f;
        private const float MissionComfortMargin = 28f;
        private const float MissionBoundsMargin = 160f;
        private const float MissionMaxWidthCap = 1200f;

        private static float _nextScanTime;
        private static readonly Dictionary<int, DynamicMissionInput> DynamicMissionInputs =
            new Dictionary<int, DynamicMissionInput>();
        private static readonly List<int> StaleKeys = new List<int>();

        private sealed class DynamicMissionInput
        {
            public TMP_InputField Field;
            public RectTransform InputBoxRect;
            public RectTransform ContainerRect;
            public RectTransform LayoutParentRect;
            public RectTransform BoundsRect;
            public HorizontalAlignmentOptions OriginalAlignment;
            public float OriginalTextAnchoredX;
            public float HorizontalInset;
            public float BaseInputWidth;
            public float ExtraContainerWidth;
            public float LastAppliedWidth;
            public float LastMaxWidth;
            public string LastMeasuredText;
            public bool LastFocused;
            public bool WasOverflowing;
        }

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
            UpdateDynamicFields();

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
            if (text != null)
            {
                if (text.overflowMode != TextOverflowModes.Overflow)
                {
                    (changes ??= new List<string>()).Add($"overflow {text.overflowMode}->Overflow");
                    text.overflowMode = TextOverflowModes.Overflow;
                }

                if (text.enableAutoSizing)
                {
                    float targetSize = text.fontSizeMax > 0f
                        ? text.fontSizeMax
                        : (field.pointSize > 0f ? field.pointSize : text.fontSize);
                    text.enableAutoSizing = false;
                    if (targetSize > 0f) text.fontSize = targetSize;
                    if (field.isActiveAndEnabled && !CanvasUpdateRegistry.IsRebuildingGraphics())
                        text.ForceMeshUpdate(false, false);
                    (changes ??= new List<string>()).Add($"autoSize->off(size={text.fontSize:0.#})");
                }
            }

            if (TryRegisterDynamicMissionInput(field))
            {
                (changes ??= new List<string>()).Add("dynamicWidth");
            }

            if (changes == null) return 0;

            if (GoghUnlimitedTextMod.VerboseLog)
            {
                MelonLogger.Msg($"[UnlimitedText] {source} {PathOf(field.gameObject)} :: {string.Join(", ", changes)}");
            }

            return changes.Count;
        }

        private static bool TryRegisterDynamicMissionInput(TMP_InputField field)
        {
            if (field == null || field.gameObject == null || !field.gameObject.scene.IsValid())
                return false;

            int id = field.GetInstanceID();
            if (DynamicMissionInputs.ContainsKey(id)) return false;

            Transform cursor = field.transform;
            RectTransform inputBoxRect = null;
            for (int depth = 0; cursor != null && depth < 5; depth++)
            {
                if (cursor.name == "P_MyMissionInputFieldObject")
                {
                    inputBoxRect = cursor.TryCast<RectTransform>();
                    break;
                }
                cursor = cursor.parent;
            }

            if (inputBoxRect == null || inputBoxRect.parent == null) return false;

            RectTransform containerRect = inputBoxRect.parent.TryCast<RectTransform>();
            if (containerRect == null || containerRect.name != "P_MyMissionUIObject") return false;

            RectTransform layoutParentRect = containerRect.parent != null
                ? containerRect.parent.TryCast<RectTransform>()
                : null;
            RectTransform boundsRect = layoutParentRect != null && layoutParentRect.parent != null
                ? layoutParentRect.parent.TryCast<RectTransform>()
                : null;

            float baseInputWidth = inputBoxRect.sizeDelta.x;
            if (baseInputWidth <= 1f) baseInputWidth = 340f;
            float extraWidth = containerRect.sizeDelta.x - baseInputWidth;
            if (extraWidth < 0f) extraWidth = 88f;

            TMP_Text text = field.textComponent;
            RectTransform viewport = field.textViewport;
            float horizontalInset = MissionViewportInsetX;

            if (viewport != null && text != null)
            {
                if (Mathf.Abs(viewport.sizeDelta.x) < 1f)
                    viewport.sizeDelta = new Vector2(-MissionViewportInsetX, viewport.sizeDelta.y);

                horizontalInset = Mathf.Max(0f, -viewport.sizeDelta.x);

                RectMask2D mask = viewport.GetComponent<RectMask2D>();
                if (mask != null)
                {
                    Vector4 pad = mask.padding;
                    if (pad.x < 0f || pad.z < 0f)
                        mask.padding = new Vector4(0f, pad.y, 0f, pad.w);
                }

                RectTransform textRt = text.rectTransform;
                if (textRt != null && textRt.sizeDelta.x < 0f)
                    textRt.sizeDelta = new Vector2(0f, textRt.sizeDelta.y);

                Graphic placeholder = field.placeholder;
                if (placeholder != null && placeholder.rectTransform != null && placeholder.rectTransform.sizeDelta.x < 0f)
                    placeholder.rectTransform.sizeDelta = new Vector2(0f, placeholder.rectTransform.sizeDelta.y);

                field.AssignPositioningIfNeeded();
            }

            DynamicMissionInputs[id] = new DynamicMissionInput
            {
                Field = field,
                InputBoxRect = inputBoxRect,
                ContainerRect = containerRect,
                LayoutParentRect = layoutParentRect,
                BoundsRect = boundsRect,
                OriginalAlignment = text != null ? text.horizontalAlignment : HorizontalAlignmentOptions.Center,
                OriginalTextAnchoredX = text != null && text.rectTransform != null ? text.rectTransform.anchoredPosition.x : 0f,
                HorizontalInset = horizontalInset,
                BaseInputWidth = baseInputWidth,
                ExtraContainerWidth = extraWidth,
                LastAppliedWidth = baseInputWidth,
                LastMaxWidth = -1f,
                LastMeasuredText = null,
                LastFocused = false,
                WasOverflowing = false
            };

            return true;
        }

        private static void UpdateDynamicFields()
        {
            if (DynamicMissionInputs.Count == 0) return;
            if (CanvasUpdateRegistry.IsRebuildingLayout() || CanvasUpdateRegistry.IsRebuildingGraphics()) return;

            StaleKeys.Clear();
            foreach (KeyValuePair<int, DynamicMissionInput> kv in DynamicMissionInputs)
            {
                DynamicMissionInput state = kv.Value;
                if (state.Field == null || state.InputBoxRect == null || state.ContainerRect == null)
                {
                    StaleKeys.Add(kv.Key);
                    continue;
                }

                try
                {
                    UpdateDynamicField(state);
                }
                catch (Exception e)
                {
                    if (GoghUnlimitedTextMod.VerboseLog)
                        MelonLogger.Warning($"[UnlimitedText] dynamic resize failed: {e.Message}");
                }
            }

            for (int i = 0; i < StaleKeys.Count; i++)
                DynamicMissionInputs.Remove(StaleKeys[i]);
        }

        private static void UpdateDynamicField(DynamicMissionInput state)
        {
            TMP_InputField field = state.Field;
            if (!field.gameObject.activeInHierarchy) return;

            TMP_Text text = field.textComponent;
            if (text == null) return;

            if (text.enableAutoSizing)
            {
                float targetSize = text.fontSizeMax > 0f
                    ? text.fontSizeMax
                    : (field.pointSize > 0f ? field.pointSize : text.fontSize);
                text.enableAutoSizing = false;
                if (targetSize > 0f) text.fontSize = targetSize;
            }

            bool isFocused = field.isFocused;
            string rawText = field.text ?? string.Empty;
            string comp = isFocused ? (field.compositionString ?? string.Empty) : string.Empty;
            string measureText = comp.Length > 0 ? rawText + comp : rawText;

            float boundsWidth = state.BoundsRect != null ? state.BoundsRect.rect.width : 0f;
            if (boundsWidth <= 0f) boundsWidth = 1856f;
            float maxInputWidth = Mathf.Clamp(
                boundsWidth - state.ExtraContainerWidth - MissionBoundsMargin,
                state.BaseInputWidth,
                MissionMaxWidthCap);

            if (measureText == state.LastMeasuredText
                && Mathf.Approximately(maxInputWidth, state.LastMaxWidth)
                && isFocused == state.LastFocused)
            {
                return;
            }

            float prefWidth = measureText.Length == 0 ? 0f : text.GetPreferredValues(measureText).x;
            float neededWidth = prefWidth + state.HorizontalInset + MissionComfortMargin;
            float targetWidth = Mathf.Clamp(Mathf.Ceil(neededWidth), state.BaseInputWidth, maxInputWidth);
            float viewportWidth = Mathf.Max(1f, targetWidth - state.HorizontalInset);
            bool isOverflowing = prefWidth > (viewportWidth - 8f);

            bool widthChanged = false;
            if (Mathf.Abs(targetWidth - state.LastAppliedWidth) >= 1f
                || Mathf.Abs(state.InputBoxRect.sizeDelta.x - targetWidth) >= 1f)
            {
                state.InputBoxRect.sizeDelta = new Vector2(targetWidth, state.InputBoxRect.sizeDelta.y);
                state.ContainerRect.sizeDelta = new Vector2(
                    targetWidth + state.ExtraContainerWidth,
                    state.ContainerRect.sizeDelta.y);
                state.LastAppliedWidth = targetWidth;
                LayoutRebuilder.ForceRebuildLayoutImmediate(state.ContainerRect);
                if (state.LayoutParentRect != null)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(state.LayoutParentRect);
                widthChanged = true;
            }

            HorizontalAlignmentOptions desiredAlign = isOverflowing
                ? HorizontalAlignmentOptions.Left
                : state.OriginalAlignment;
            bool alignChanged = text.horizontalAlignment != desiredAlign;
            if (alignChanged)
                text.horizontalAlignment = desiredAlign;

            bool posReset = false;
            RectTransform textRt = text.rectTransform;
            if (textRt != null)
            {
                if (!isOverflowing)
                {
                    if (Mathf.Abs(textRt.anchoredPosition.x - state.OriginalTextAnchoredX) > 0.01f)
                    {
                        textRt.anchoredPosition = new Vector2(state.OriginalTextAnchoredX, textRt.anchoredPosition.y);
                        posReset = true;
                    }
                }
                else if (!state.WasOverflowing)
                {
                    textRt.anchoredPosition = new Vector2(0f, textRt.anchoredPosition.y);
                    posReset = true;
                }
            }

            if (widthChanged || alignChanged || posReset || (isOverflowing && !state.WasOverflowing))
            {
                text.ForceMeshUpdate(false, false);
                field.AssignPositioningIfNeeded();
                field.m_forceRectTransformAdjustment = true;
                field.MarkGeometryAsDirty();
            }

            state.LastMeasuredText = measureText;
            state.LastMaxWidth = maxInputWidth;
            state.LastFocused = isFocused;
            state.WasOverflowing = isOverflowing;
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
