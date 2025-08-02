using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Settings for a Shoo Zone that determine which animals should be shooed.
    /// Similar to StorageSettings but for animal filtering.
    /// </summary>
    public class ShooZoneSettings : IExposable
    {
        private Zone_Shoo zone;
        
        // Animal type filtering
        public bool allowWild = true;
        public bool allowTamed = false;
        public bool allowBonded = false;
        
        // Animal kind filtering - similar to ThingFilter
        private HashSet<PawnKindDef> allowedAnimalKinds;
        
        public ShooZoneSettings()
        {
            InitializeDefaults();
        }
        
        public ShooZoneSettings(Zone_Shoo zone)
        {
            this.zone = zone;
            InitializeDefaults();
        }
        
        private void InitializeDefaults()
        {
            allowedAnimalKinds = new HashSet<PawnKindDef>();
            
            // Start with mod settings defaults, or all animals if no mod settings yet
            var modSettings = LoadedModManager.GetMod<ShooZoneMod>()?.GetSettings<ShooZoneModSettings>();
            if (modSettings != null)
            {
                allowWild = modSettings.defaultAllowWild;
                allowTamed = modSettings.defaultAllowTamed;
                allowBonded = modSettings.defaultAllowBonded;
                
                // Copy default allowed animals
                foreach (var animalKind in modSettings.GetDefaultAllowedAnimals())
                {
                    allowedAnimalKinds.Add(animalKind);
                }
            }
            else
            {
                // Fallback - allow all animal kinds
                foreach (var animalKind in DefDatabase<PawnKindDef>.AllDefs.Where(pk => pk.RaceProps.Animal))
                {
                    allowedAnimalKinds.Add(animalKind);
                }
            }
        }
        
        public void ExposeData()
        {
            Scribe_Values.Look(ref allowWild, "allowWild", true);
            Scribe_Values.Look(ref allowTamed, "allowTamed", false);
            Scribe_Values.Look(ref allowBonded, "allowBonded", false);
            
            Scribe_Collections.Look(ref allowedAnimalKinds, "allowedAnimalKinds", LookMode.Def);
            
            if (allowedAnimalKinds == null)
            {
                InitializeDefaults();
            }
        }
        
        public void CopyFrom(ShooZoneSettings other)
        {
            allowWild = other.allowWild;
            allowTamed = other.allowTamed;
            allowBonded = other.allowBonded;
            
            allowedAnimalKinds.Clear();
            foreach (var animalKind in other.allowedAnimalKinds)
            {
                allowedAnimalKinds.Add(animalKind);
            }
        }
        
        public bool IsAnimalKindAllowed(PawnKindDef animalKind)
        {
            return allowedAnimalKinds.Contains(animalKind);
        }
        
        public void SetAnimalKindAllowed(PawnKindDef animalKind, bool allowed)
        {
            if (allowed)
            {
                allowedAnimalKinds.Add(animalKind);
            }
            else
            {
                allowedAnimalKinds.Remove(animalKind);
            }
        }
        
        public IEnumerable<PawnKindDef> GetAllowedAnimalKinds()
        {
            return allowedAnimalKinds;
        }
        
        public void SetAllowAll(bool allow)
        {
            allowedAnimalKinds.Clear();
            if (allow)
            {
                foreach (var animalKind in DefDatabase<PawnKindDef>.AllDefs.Where(pk => pk.RaceProps.Animal))
                {
                    allowedAnimalKinds.Add(animalKind);
                }
            }
        }
        
        public bool AllowsAnyAnimal()
        {
            return allowedAnimalKinds.Any();
        }
    }
}
