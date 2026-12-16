using Verse;

namespace Lilly.FullyAutomaticDefaults
{
    public sealed class FullyAutomaticDefaultsSettings : ModSettings
    {
        public bool growingAutoSow = true;
        public bool growingAutoHarvest = true;
        public bool growingAutoStore = true;

        public bool hydroAutoSow = true;
        public bool hydroAutoHarvest = true;
        public bool hydroAutoStore = true;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref growingAutoSow, "growingAutoSow", true);
            Scribe_Values.Look(ref growingAutoHarvest, "growingAutoHarvest", true);
            Scribe_Values.Look(ref growingAutoStore, "growingAutoStore", true);

            Scribe_Values.Look(ref hydroAutoSow, "hydroAutoSow", true);
            Scribe_Values.Look(ref hydroAutoHarvest, "hydroAutoHarvest", true);
            Scribe_Values.Look(ref hydroAutoStore, "hydroAutoStore", true);

            base.ExposeData();
        }

        public void DoWindowContents(UnityEngine.Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label("완전자동 재배 구역");
            listing.CheckboxLabeled("자동 파종", ref growingAutoSow);
            listing.CheckboxLabeled("자동 수확", ref growingAutoHarvest);
            listing.CheckboxLabeled("자동 저장", ref growingAutoStore);

            listing.GapLine();

            listing.Label("완전자동 수경재배기");
            listing.CheckboxLabeled("자동 파종", ref hydroAutoSow);
            listing.CheckboxLabeled("자동 수확", ref hydroAutoHarvest);
            listing.CheckboxLabeled("자동 저장", ref hydroAutoStore);

            listing.End();
        }
    }
}
