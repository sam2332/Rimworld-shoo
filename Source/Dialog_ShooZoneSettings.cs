using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Simple dialog window for configuring individual Shoo Zone settings
    /// </summary>
    public class Dialog_ShooZoneSettings : Window
    {
        private Zone_Shoo zone;
        private ShooZoneSettings workingSettings;
        
        public override Vector2 InitialSize => new Vector2(400f, 300f);
        
        public Dialog_ShooZoneSettings(Zone_Shoo zone)
        {
            this.zone = zone;
            this.workingSettings = new ShooZoneSettings(zone);
            this.workingSettings.CopyFrom(zone.settings);
            
            forcePause = true;
            doCloseX = true;
            doCloseButton = true;
            closeOnClickedOutside = false;
            absorbInputAroundWindow = true;
        }
        
        public override void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            
            // Title
            listing.Label("ShooZoneSettings".Translate());
            listing.Gap();
            
            // Animal type filters
            listing.Label("ShooZoneAnimalTypes".Translate());
            listing.CheckboxLabeled("ShooZoneAllowWild".Translate(), ref workingSettings.allowWild);
            listing.CheckboxLabeled("ShooZoneAllowTamed".Translate(), ref workingSettings.allowTamed);
            listing.CheckboxLabeled("ShooZoneAllowBonded".Translate(), ref workingSettings.allowBonded);
            
            listing.Gap();
            
            // Simple buttons
            if (listing.ButtonText("ShooZoneSelectAll".Translate()))
            {
                workingSettings.SetAllowAll(true);
            }
            if (listing.ButtonText("ShooZoneSelectNone".Translate()))
            {
                workingSettings.SetAllowAll(false);
            }
            
            listing.Gap();
            
            // Apply button
            if (listing.ButtonText("Accept".Translate()))
            {
                zone.settings.CopyFrom(workingSettings);
                Close();
            }
            
            listing.End();
        }
    }
}
