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
        private Vector2 scrollPosition = Vector2.zero;
        
        public override Vector2 InitialSize => new Vector2(500f, 600f);
        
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
            
            // Animal species selection
            listing.Label(TryTranslate("ShooZoneAllowedSpecies", "Allowed Species"));
            
            // Quick select buttons
            Rect buttonRect = listing.GetRect(30f);
            Rect selectAllRect = new Rect(buttonRect.x, buttonRect.y, buttonRect.width / 2 - 5f, buttonRect.height);
            Rect selectNoneRect = new Rect(buttonRect.x + buttonRect.width / 2 + 5f, buttonRect.y, buttonRect.width / 2 - 5f, buttonRect.height);
            
            if (Widgets.ButtonText(selectAllRect, TryTranslate("ShooZoneSelectAll", "Select All")))
            {
                workingSettings.SetAllowAll(true);
            }
            if (Widgets.ButtonText(selectNoneRect, TryTranslate("ShooZoneSelectNone", "Select None")))
            {
                workingSettings.SetAllowAll(false);
            }
            
            listing.Gap();
            
            // Species list with scrollable area
            Rect scrollAreaRect = listing.GetRect(300f);
            Rect scrollContentRect = new Rect(0f, 0f, scrollAreaRect.width - 20f, 0f);
            
            var animalKinds = DefDatabase<PawnKindDef>.AllDefs.Where(pk => pk.RaceProps.Animal).OrderBy(pk => pk.label).ToList();
            scrollContentRect.height = animalKinds.Count * 25f;
            
            Widgets.BeginScrollView(scrollAreaRect, ref scrollPosition, scrollContentRect);
            
            float curY = 0f;
            foreach (var animalKind in animalKinds)
            {
                Rect checkRect = new Rect(0f, curY, scrollContentRect.width, 24f);
                bool isAllowed = workingSettings.IsAnimalKindAllowed(animalKind);
                bool wasAllowed = isAllowed;
                
                Widgets.CheckboxLabeled(checkRect, animalKind.label.CapitalizeFirst(), ref isAllowed);
                
                if (isAllowed != wasAllowed)
                {
                    workingSettings.SetAnimalKindAllowed(animalKind, isAllowed);
                }
                
                curY += 25f;
            }
            
            Widgets.EndScrollView();
            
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
