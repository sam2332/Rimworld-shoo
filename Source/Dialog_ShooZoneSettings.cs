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
            listing.Label(TryTranslate("ShooZoneSettings", "Shoo Settings"));
            listing.Gap();
            
            // Animal type filters
            listing.Label(TryTranslate("ShooZoneAnimalTypes", "Animal Types"));
            listing.CheckboxLabeled(TryTranslate("ShooZoneAllowWild", "Shoo wild animals"), ref workingSettings.allowWild);
            listing.CheckboxLabeled(TryTranslate("ShooZoneAllowTamed", "Shoo tamed animals"), ref workingSettings.allowTamed);
            listing.CheckboxLabeled(TryTranslate("ShooZoneAllowBonded", "Shoo bonded animals"), ref workingSettings.allowBonded);
            
            listing.Gap();
            
            // Simple buttons
            if (listing.ButtonText(TryTranslate("ShooZoneSelectAll", "Select All")))
            {
                workingSettings.SetAllowAll(true);
            }
            if (listing.ButtonText(TryTranslate("ShooZoneSelectNone", "Select None")))
            {
                workingSettings.SetAllowAll(false);
            }
            
            listing.Gap();
            
            // Apply button
            if (listing.ButtonText(TryTranslate("Accept", "Accept")))
            {
                zone.settings.CopyFrom(workingSettings);
                Close();
            }
            
            listing.End();
        }

        private static string TryTranslate(string key, string fallback)
        {
            try
            {
                return key.Translate();
            }
            catch
            {
                return fallback;
            }
        }
    }
}
