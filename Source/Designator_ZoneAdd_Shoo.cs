using RimWorld;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Designator for placing Shoo zones, similar to other zone designators
    /// </summary>
    public class Designator_ZoneAdd_Shoo : Designator_ZoneAdd
    {
        protected override string NewZoneLabel => GetShooZoneLabel();

        private static string GetShooZoneLabel()
        {
            // Use a fallback if translations aren't loaded yet
            try
            {
                return "ShooZone".Translate();
            }
            catch
            {
                return "shoo zone";
            }
        }

        public Designator_ZoneAdd_Shoo()
        {
            zoneTypeToPlace = typeof(Zone_Shoo);
            defaultLabel = GetShooZoneLabel();
            defaultDesc = GetShooZoneDescription();
            icon = ContentFinder<Texture2D>.Get("UI/Designators/ZoneCreate_Shoo");
            tutorTag = "ZoneAdd_Shoo";
            hotKey = KeyBindingDefOf.Misc7; // Using Misc7 since others are taken
            soundSucceeded = SoundDefOf.Designate_ZoneAdd;
        }

        private static string GetShooZoneDescription()
        {
            try
            {
                return "DesignatorShooZoneDesc".Translate();
            }
            catch
            {
                return "Create a zone where colonists will shoo away unwanted animals.";
            }
        }

        protected override Zone MakeNewZone()
        {
            return new Zone_Shoo(Map.zoneManager);
        }

        public override void Selected()
        {
            base.Selected();
            // Show Shoo zones while placing them
            ShooZoneOverlayHandler.DrawShooZonesThisFrame();
        }

        public override void SelectedUpdate()
        {
            base.SelectedUpdate();
            // Keep showing Shoo zones while this designator is selected
            ShooZoneOverlayHandler.DrawShooZonesThisFrame();
        }
    }
}
