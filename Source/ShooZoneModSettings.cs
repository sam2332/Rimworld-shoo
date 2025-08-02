using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Mod settings for Shoo Zone
    /// </summary>
    public class ShooZoneModSettings : ModSettings
    {
        // Static access to settings
        public static ShooZoneModSettings Settings => LoadedModManager.GetMod<ShooZoneMod>().GetSettings<ShooZoneModSettings>();
        // Default settings for new zones
        public bool defaultAllowWild = true;
        public bool defaultAllowTamed = false;
        public bool defaultAllowBonded = false;
        
        // Global behavior settings
        public int defaultFleeDistance = 30;
        public int defaultMaxShooAttempts = 4;
        public bool allowFenceOverride = true;
        public bool enableAggressionReactions = true;
        
        // Experience gain settings
        public float animalSkillExperience = 25f;
        public float socialSkillExperience = 15f;
        public bool enableExperienceGain = true;
        
        // Default allowed animals (stored as defNames for serialization)
        private HashSet<string> defaultAllowedAnimalDefNames = new HashSet<string>();
        
        public ShooZoneModSettings()
        {
            // Initialize with all animals allowed by default
            ResetToDefaults();
        }
        
        public override void ExposeData()
        {
            Scribe_Values.Look(ref defaultAllowWild, "defaultAllowWild", true);
            Scribe_Values.Look(ref defaultAllowTamed, "defaultAllowTamed", false);
            Scribe_Values.Look(ref defaultAllowBonded, "defaultAllowBonded", false);
            Scribe_Values.Look(ref defaultFleeDistance, "defaultFleeDistance", 30);
            Scribe_Values.Look(ref defaultMaxShooAttempts, "defaultMaxShooAttempts", 4);
            Scribe_Values.Look(ref allowFenceOverride, "allowFenceOverride", true);
            Scribe_Values.Look(ref enableAggressionReactions, "enableAggressionReactions", true);
            Scribe_Values.Look(ref animalSkillExperience, "animalSkillExperience", 25f);
            Scribe_Values.Look(ref socialSkillExperience, "socialSkillExperience", 15f);
            Scribe_Values.Look(ref enableExperienceGain, "enableExperienceGain", true);
            
            Scribe_Collections.Look(ref defaultAllowedAnimalDefNames, "defaultAllowedAnimalDefNames");
            
            if (defaultAllowedAnimalDefNames == null)
            {
                defaultAllowedAnimalDefNames = new HashSet<string>();
                ResetToDefaults();
            }
        }
        
        public void ResetToDefaults()
        {
            defaultAllowWild = true;
            defaultAllowTamed = false;
            defaultAllowBonded = false;
            defaultFleeDistance = 30;
            defaultMaxShooAttempts = 4;
            allowFenceOverride = true;
            enableAggressionReactions = true;
            animalSkillExperience = 25f;
            socialSkillExperience = 15f;
            enableExperienceGain = true;
            
            // Allow all animals by default
            defaultAllowedAnimalDefNames.Clear();
            foreach (var animalKind in DefDatabase<PawnKindDef>.AllDefs.Where(pk => pk.RaceProps.Animal))
            {
                defaultAllowedAnimalDefNames.Add(animalKind.defName);
            }
        }
        
        public IEnumerable<PawnKindDef> GetDefaultAllowedAnimals()
        {
            foreach (var defName in defaultAllowedAnimalDefNames)
            {
                var def = DefDatabase<PawnKindDef>.GetNamedSilentFail(defName);
                if (def != null)
                {
                    yield return def;
                }
            }
        }
        
        public void SetDefaultAnimalAllowed(PawnKindDef animalKind, bool allowed)
        {
            if (allowed)
            {
                defaultAllowedAnimalDefNames.Add(animalKind.defName);
            }
            else
            {
                defaultAllowedAnimalDefNames.Remove(animalKind.defName);
            }
        }
        
        public bool IsDefaultAnimalAllowed(PawnKindDef animalKind)
        {
            return defaultAllowedAnimalDefNames.Contains(animalKind.defName);
        }
    }
    
    /// <summary>
    /// Main mod class for Shoo Zone
    /// </summary>
    public class ShooZoneMod : Mod
    {
        private ShooZoneModSettings settings;
        
        public ShooZoneMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<ShooZoneModSettings>();
        }
        
        public override string SettingsCategory()
        {
            return "ShooZoneModName".Translate();
        }
        
        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            
            // Default zone settings
            listingStandard.Label("ShooZoneDefaultSettings".Translate());
            listingStandard.CheckboxLabeled("ShooZoneDefaultAllowWild".Translate(), ref settings.defaultAllowWild);
            listingStandard.CheckboxLabeled("ShooZoneDefaultAllowTamed".Translate(), ref settings.defaultAllowTamed);
            listingStandard.CheckboxLabeled("ShooZoneDefaultAllowBonded".Translate(), ref settings.defaultAllowBonded);
            
            listingStandard.Gap();
            
            // Behavior settings
            listingStandard.Label("ShooZoneBehaviorSettings".Translate());
            
            // Flee distance slider
            listingStandard.Label("ShooZoneFleeDistance".Translate() + ": " + settings.defaultFleeDistance);
            settings.defaultFleeDistance = (int)listingStandard.Slider(settings.defaultFleeDistance, 10, 50);
            
            // Max shoo attempts slider
            listingStandard.Label("ShooZoneMaxAttempts".Translate() + ": " + settings.defaultMaxShooAttempts);
            settings.defaultMaxShooAttempts = (int)listingStandard.Slider(settings.defaultMaxShooAttempts, 1, 10);
            
            listingStandard.CheckboxLabeled("ShooZoneAllowFenceOverride".Translate(), ref settings.allowFenceOverride);
            listingStandard.CheckboxLabeled("ShooZoneEnableAggressionReactions".Translate(), ref settings.enableAggressionReactions);
            
            listingStandard.Gap();
            
            // Experience gain settings
            listingStandard.Label("ShooZoneExperienceSettings".Translate());
            listingStandard.CheckboxLabeled("ShooZoneEnableExperienceGain".Translate(), ref settings.enableExperienceGain);
            
            if (settings.enableExperienceGain)
            {
                // Animal skill experience slider
                listingStandard.Label("ShooZoneAnimalSkillExperience".Translate() + ": " + settings.animalSkillExperience.ToString("F0"));
                settings.animalSkillExperience = listingStandard.Slider(settings.animalSkillExperience, 0f, 100f);
                
                // Social skill experience slider
                listingStandard.Label("ShooZoneSocialSkillExperience".Translate() + ": " + settings.socialSkillExperience.ToString("F0"));
                settings.socialSkillExperience = listingStandard.Slider(settings.socialSkillExperience, 0f, 100f);
            }
            
            listingStandard.Gap();
            listingStandard.Gap();
            
            // Reset button
            if (listingStandard.ButtonText("ShooZoneResetToDefaults".Translate()))
            {
                settings.ResetToDefaults();
            }
            
            listingStandard.Gap();
            
            listingStandard.End();
            base.DoSettingsWindowContents(inRect);
        }
    }
}
