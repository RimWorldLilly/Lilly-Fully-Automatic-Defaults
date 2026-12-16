using HarmonyLib;
using Verse;

namespace Lilly.FullyAutomaticDefaults
{
    public sealed class LillyFullyAutomaticDefaultsMod : Mod
    {
        public static FullyAutomaticDefaultsSettings Settings;

        public LillyFullyAutomaticDefaultsMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<FullyAutomaticDefaultsSettings>();

            Harmony harmony = new Harmony("Lilly.FullyAutomaticDefaults");
            Patches.Install(harmony);
        }

        public override string SettingsCategory()
        {
            return "Lilly - Fully Automatic Defaults";
        }

        public override void DoSettingsWindowContents(UnityEngine.Rect inRect)
        {
            Settings.DoWindowContents(inRect);
        }
    }
}
