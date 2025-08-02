using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Handles the global toggle for Shoo Zone overlay visibility.
    /// Similar to OverlayDrawHandler but specifically for Shoo zones.
    /// </summary>
    public static class ShooZoneOverlayHandler
    {
        private static int lastShooZoneDrawFrame = -1;
        
        // Global setting for Shoo zone visibility
        private static bool showShooZones = false;
        
        public static bool ShouldShowShooZones
        {
            get
            {
                // Show if globally enabled OR if we drew zones this frame (during placement)
                return showShooZones || (Time.frameCount <= lastShooZoneDrawFrame + 1);
            }
        }
        
        public static bool ShowShooZonesToggle
        {
            get => showShooZones;
            set => showShooZones = value;
        }
        
        /// <summary>
        /// Call this to show Shoo zones for this frame (used during zone placement)
        /// </summary>
        public static void DrawShooZonesThisFrame()
        {
            lastShooZoneDrawFrame = Time.frameCount;
        }
        
        /// <summary>
        /// Toggle the global Shoo zone visibility
        /// </summary>
        public static void ToggleShooZoneVisibility()
        {
            showShooZones = !showShooZones;
            
            // Update Hidden property on all Shoo zones
            if (Current.ProgramState == ProgramState.Playing && Find.CurrentMap != null)
            {
                foreach (Zone zone in Find.CurrentMap.zoneManager.AllZones)
                {
                    if (zone is Zone_Shoo shooZone)
                    {
                        // Show zones when overlay is enabled, hide when disabled
                        shooZone.Hidden = !showShooZones;
                    }
                }
                
                // If turning overlay off, deselect any currently selected Shoo zones
                if (!showShooZones && Find.Selector.SelectedZone is Zone_Shoo)
                {
                    Find.Selector.ClearSelection();
                }
                
                // Force map mesh regeneration to update zone visibility
                Find.CurrentMap.mapDrawer.RegenerateEverythingNow();
            }
        }
    }
}
