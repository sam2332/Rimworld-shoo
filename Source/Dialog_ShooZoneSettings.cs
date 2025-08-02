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
        
        public override Vector2 InitialSize => new Vector2(400f, 280f);
        
        public Dialog_ShooZoneSettings(Zone_Shoo zone)
        {
            this.zone = zone;
            this.workingSettings = new ShooZoneSettings(zone);
            this.workingSettings.CopyFrom(zone.settings);
            
            forcePause = true;
            doCloseX = true;
            doCloseButton = false; // Disable automatic close button - we'll handle this ourselves
            closeOnClickedOutside = false;
            absorbInputAroundWindow = true;
        }
        
        public override void DoWindowContents(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            
            // Title
            listing.Label(TryTranslate("ShooSettings", "Shoo Settings"));
            listing.Gap();
            
            // Animal type filters
            listing.Label(TryTranslate("ShooZoneAnimalTypes", "Animal Types"));
            listing.CheckboxLabeled(TryTranslate("ShooZoneAllowWild", "Shoo wild animals"), ref workingSettings.allowWild);
            listing.CheckboxLabeled(TryTranslate("ShooZoneAllowTamed", "Shoo tamed animals"), ref workingSettings.allowTamed);
            listing.CheckboxLabeled(TryTranslate("ShooZoneAllowBonded", "Shoo bonded animals"), ref workingSettings.allowBonded);
            
            listing.Gap();
            listing.Gap();
            listing.Gap(); // Extra spacing before buttons
            
            // Button area - Accept and Cancel side by side
            Rect buttonRect = listing.GetRect(30f);
            float buttonWidth = (buttonRect.width - 10f) / 2f; // Two buttons with 10px gap
            
            Rect acceptRect = new Rect(buttonRect.x, buttonRect.y, buttonWidth, buttonRect.height);
            Rect cancelRect = new Rect(buttonRect.x + buttonWidth + 10f, buttonRect.y, buttonWidth, buttonRect.height);
            
            if (Widgets.ButtonText(acceptRect, "Accept".Translate()))
            {
                zone.settings.CopyFrom(workingSettings);
                Close();
            }
            
            if (Widgets.ButtonText(cancelRect, "Cancel".Translate()))
            {
                Close(); // Close without saving changes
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
