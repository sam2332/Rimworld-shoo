using System;
using System.Collections.Generic;
using System.Linq;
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
        public static void Postfix(WidgetRow row, bool worldView)
        {
            if (row == null || worldView) return; // Only show on map view, not world view
            
            // Add our Shoo zone toggle after the existing controls
            bool showShooZones = ShooZoneOverlayHandler.ShowShooZonesToggle;
            
            string tooltip = TryTranslate("ShooZoneToggleTooltip", "Toggle visibility of shoo zones.\n\nShoo zones are normally invisible to avoid visual clutter. Use this to see where they are placed for editing or planning.");
            row.ToggleableIcon(ref showShooZones, TexButton.ShowZones, tooltip, SoundDefOf.Mouseover_ButtonToggle);
            
            // Update the setting if it changed
            if (showShooZones != ShooZoneOverlayHandler.ShowShooZonesToggle)
            {
                ShooZoneOverlayHandler.ToggleShooZoneVisibility();
            }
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

    /// <summary>
    /// Patch to prevent mouse selection of hidden Shoo zones when overlay is disabled
    /// </summary>
    [HarmonyPatch(typeof(Selector), "Select", typeof(object), typeof(bool), typeof(bool))]
    public static class Selector_Select_Patch
    {
        public static bool Prefix(object obj, bool playSound = true, bool forceDesignatorDeselect = true)
        {
            // Prevent selection of non-selectable Shoo zones
            if (obj is Zone_Shoo shooZone && !shooZone.ShouldBeSelectable())
            {
                return false; // Skip the selection
            }
            
            return true; // Continue with normal selection
        }
    }

    /// <summary>
    /// Patch to prevent multi-selection of hidden Shoo zones when overlay is disabled
    /// </summary>
    [HarmonyPatch(typeof(ThingSelectionUtility), "MultiSelectableZonesInScreenRectDistinct")]
    public static class ThingSelectionUtility_MultiSelectableZonesInScreenRectDistinct_Patch
    {
        public static void Postfix(ref IEnumerable<Zone> __result, Rect rect, Zone matchType = null)
        {
            if (__result == null) return;

            // Filter out Shoo zones that shouldn't be selectable
            __result = __result.Where(zone =>
            {
                if (zone is Zone_Shoo shooZone)
                {
                    return shooZone.ShouldBeSelectable();
                }
                return true;
            });
        }
    }

    /// <summary>
    /// Patch to fix zone visibility after loading a save game.
    /// The ShooZoneOverlayHandler.showShooZones static field gets reset to false when loading,
    /// but zones might be saved with Hidden = false. This ensures consistency.
    /// </summary>
    [HarmonyPatch(typeof(ZoneManager), "ExposeData")]
    public static class ZoneManager_ExposeData_Patch
    {
        public static void Postfix(ZoneManager __instance)
        {
            // Only run during load, after zones have been loaded
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // Ensure all Shoo zones have correct Hidden state based on overlay setting
                foreach (Zone zone in __instance.AllZones)
                {
                    if (zone is Zone_Shoo shooZone)
                    {
                        // ShooZoneOverlayHandler.showShooZones is false by default after loading
                        // So make sure zones are hidden to match the overlay state
                        shooZone.Hidden = !ShooZoneOverlayHandler.ShowShooZonesToggle;
                    }
                }
            }
        }
    }
}
