using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Patches to integrate Shoo Zone into RimWorld's systems
    /// </summary>
    [StaticConstructorOnStartup]
    public static class ShooZonePatches
    {
        static ShooZonePatches()
        {
            var harmony = new Harmony("programmerlily.shoozone");
            harmony.PatchAll();
        }
    }
    
    /// <summary>
    /// Add global Shoo zone toggle to PlaySettings toolbar
    /// </summary>
    [HarmonyPatch(typeof(PlaySettings), "DoPlaySettingsGlobalControls")]
    public static class PlaySettings_DoPlaySettingsGlobalControls_Patch
    {
        public static void Postfix(WidgetRow row)
        {
            if (row == null) return;
            
            // Add our Shoo zone toggle after the existing controls
            bool showShooZones = ShooZoneOverlayHandler.ShowShooZonesToggle;
            
            if (row.ButtonIcon(TexButton.ShowZones, "ShooZoneToggleTooltip".Translate()))
            {
                ShooZoneOverlayHandler.ToggleShooZoneVisibility();
            }
        }
    }
}
