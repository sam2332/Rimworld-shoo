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
            // Start with mod settings defaults, or sensible defaults
            var modSettings = LoadedModManager.GetMod<ShooZoneMod>()?.GetSettings<ShooZoneModSettings>();
            if (modSettings != null)
            {
                allowWild = modSettings.defaultAllowWild;
                allowTamed = modSettings.defaultAllowTamed;
                allowBonded = modSettings.defaultAllowBonded;
            }
        }
        
        public void ExposeData()
        {
            Scribe_Values.Look(ref allowWild, "allowWild", true);
            Scribe_Values.Look(ref allowTamed, "allowTamed", false);
            Scribe_Values.Look(ref allowBonded, "allowBonded", false);
        }
        
        public void CopyFrom(ShooZoneSettings other)
        {
            allowWild = other.allowWild;
            allowTamed = other.allowTamed;
            allowBonded = other.allowBonded;
        }
    }
}
