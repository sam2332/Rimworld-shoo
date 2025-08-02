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

        public Zone_Shoo(ZoneManager zoneManager) : base("ShooZone".Translate(), zoneManager)
        {
            settings = new ShooZoneSettings(this);
            // Start hidden by default
            Hidden = true;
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
                defaultLabel = "ShooSettings".Translate(),
                defaultDesc = "ShooSettingsDesc".Translate(),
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
            parts.Add("ShooZoneAllowedAnimals".Translate(allowedCount));

            if (settings.allowWild)
                parts.Add("ShooZoneAllowsWild".Translate());
            if (settings.allowTamed)
                parts.Add("ShooZoneAllowsTamed".Translate());
            if (settings.allowBonded)
                parts.Add("ShooZoneAllowsBonded".Translate());

            return string.Join("\n", parts);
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
                return false;

            // Check tame/wild/bonded status
            if (animal.Faction != null && animal.Faction.IsPlayer)
            {
                // Tamed animal
                if (animal.relations?.GetFirstDirectRelationPawn(PawnRelationDefOf.Bond) != null)
                {
                    // Bonded
                    if (!settings.allowBonded)
                        return false;
                }
                else
                {
                    // Tamed but not bonded
                    if (!settings.allowTamed)
                        return false;
                }
            }
            else
            {
                // Wild animal
                if (!settings.allowWild)
                    return false;
            }

            // Check if this animal kind is allowed
            return settings.IsAnimalKindAllowed(animal.kindDef);
        }
    }
}
