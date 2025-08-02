using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// A zone that defines areas where colonists should shoo animals away.
    /// Normally invisible but can be made visible with the global overlay toggle.
    /// </summary>
    public class Zone_Shoo : Zone
    {
        // Zone settings for filtering animals
        public ShooZoneSettings settings;

        public override bool IsMultiselectable => ShouldBeSelectable();

        protected override Color NextZoneColor => ShooZoneColorUtility.NextShooZoneColor();

        public Zone_Shoo()
        {
            settings = new ShooZoneSettings(this);
            // Start hidden by default
            Hidden = true;
        }

        public Zone_Shoo(ZoneManager zoneManager) : base(GetDefaultLabel(), zoneManager)
        {
            settings = new ShooZoneSettings(this);
            // Start hidden by default
            Hidden = true;
        }

        private static string GetDefaultLabel()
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

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref settings, "settings", this);
            
            // Ensure settings exist after loading
            if (settings == null)
            {
                settings = new ShooZoneSettings(this);
            }
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo gizmo in base.GetGizmos())
            {
                yield return gizmo;
            }

            // Add Shoo Settings button
            yield return new Command_Action
            {
                defaultLabel = TryTranslate("ShooSettings", "Shoo Settings"),
                defaultDesc = TryTranslate("ShooSettingsDesc", "Configure which animals should be shooed from this zone."),
                icon = ContentFinder<Texture2D>.Get("UI/Commands/ShooSettings"),
                action = () =>
                {
                    Find.WindowStack.Add(new Dialog_ShooZoneSettings(this));
                }
            };
        }

        public override string GetInspectString()
        {
            var parts = new List<string>();

            if (!string.IsNullOrEmpty(base.GetInspectString()))
            {
                parts.Add(base.GetInspectString());
            }

            // Add info about configured animals
            var allowedCount = settings.GetAllowedAnimalKinds().Count();
            parts.Add(TryTranslate("ShooZoneAllowedAnimals", "Allowed animals: {0} species").Replace("{0}", allowedCount.ToString()));

            if (settings.allowWild)
                parts.Add(TryTranslate("ShooZoneAllowsWild", "Allows wild animals"));
            if (settings.allowTamed)
                parts.Add(TryTranslate("ShooZoneAllowsTamed", "Allows tamed animals"));
            if (settings.allowBonded)
                parts.Add(TryTranslate("ShooZoneAllowsBonded", "Allows bonded animals"));

            return string.Join("\n", parts);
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

        /// <summary>
        /// Check if this zone should be selectable (clickable) based on overlay settings
        /// </summary>
        public bool ShouldBeSelectable()
        {
            // Zone should only be selectable when overlay is visible
            return ShooZoneOverlayHandler.ShouldShowShooZones;
        }

        /// <summary>
        /// Check if the given animal should be shooed from this zone
        /// </summary>
        public bool ShouldShooAnimal(Pawn animal)
        {
            if (animal == null || !animal.AnimalOrWildMan())
            {
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal?.NameShortColored ?? "null"} - Not an animal");
                return false;
            }

            // Check tame/wild/bonded status
            if (animal.Faction != null && animal.Faction.IsPlayer)
            {
                // Tamed animal
                if (animal.relations?.GetFirstDirectRelationPawn(PawnRelationDefOf.Bond) != null)
                {
                    // Bonded
                    Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Bonded animal, allowBonded: {settings.allowBonded}");
                    if (!settings.allowBonded)
                        return false;
                }
                else
                {
                    // Tamed but not bonded
                    Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Tamed animal, allowTamed: {settings.allowTamed}");
                    if (!settings.allowTamed)
                        return false;
                }
            }
            else
            {
                // Wild animal
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Wild animal, allowWild: {settings.allowWild}");
                if (!settings.allowWild)
                    return false;
            }

            // Check if this animal kind is allowed
            bool kindAllowed = settings.IsAnimalKindAllowed(animal.kindDef);
            Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Kind {animal.kindDef?.defName} allowed: {kindAllowed}");
            return kindAllowed;
        }
    }
}
