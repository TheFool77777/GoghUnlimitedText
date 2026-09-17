using MelonLoader;
using MelonLoader.Preferences;

[assembly: MelonInfo(typeof(GoghUnlimitedText.GoghUnlimitedTextMod),
    GoghUnlimitedText.GoghUnlimitedTextMod.Name,
    GoghUnlimitedText.GoghUnlimitedTextMod.Version,
    "TheFool77777",
    "https://github.com/TheFool77777/GoghUnlimitedText")]
[assembly: MelonGame("gogh Japan", "gogh")]
[assembly: MelonColor(255, 96, 205, 255)]

namespace GoghUnlimitedText
{
    public sealed class GoghUnlimitedTextMod : MelonMod
    {
        public const string Name = "GoghUnlimitedText";
        public const string Version = "0.1.0";

        private static MelonPreferences_Entry<bool> _enabled;
        private static MelonPreferences_Entry<bool> _verboseLog;

        internal static bool Enabled => _enabled?.Value ?? true;
        internal static bool VerboseLog => _verboseLog?.Value ?? false;

        public override void OnInitializeMelon()
        {
            MelonPreferences_Category category = MelonPreferences.CreateCategory(
                "GoghUnlimitedText", "Gogh Unlimited Text");

            _enabled = category.CreateEntry(
                "Enabled", true, "Enable unlimited text",
                "Removes the character limits gogh puts on chat, profile and mission input fields.",
                false, false, null, null);
            _verboseLog = category.CreateEntry(
                "VerboseLog", false, "Verbose logging",
                "Logs every patch and every field the plugin touches.",
                false, false, null, null);

            if (!Enabled)
            {
                LoggerInstance.Msg("Unlimited text: disabled in config");
                return;
            }

            UnlimitedTextFeature.Initialize(HarmonyInstance);
            LoggerInstance.Msg($"{Name} {Version} loaded.");
        }

        public override void OnUpdate()
        {
            if (Enabled) UnlimitedTextFeature.Update();
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (Enabled) UnlimitedTextFeature.OnSceneLoaded();
        }
    }
}
