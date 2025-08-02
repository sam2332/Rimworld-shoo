using RimWorld;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Global toggle gizmo for Shoo Zone overlay visibility.
    /// This appears in the main UI toolbar similar to zone visibility toggle.
    /// </summary>
    public class Gizmo_ShooZoneToggle : Gizmo
    {
        public override bool Visible => true;

        public Gizmo_ShooZoneToggle()
        {
            // order = -100f; // High priority to appear early in toolbar - NOT AVAILABLE IN GIZMO BASE
        }

        public override GizmoResult GizmoOnGUI(Vector2 topLeft, float maxWidth, GizmoRenderParms parms)
        {
            Rect rect = new Rect(topLeft.x, topLeft.y, GetWidth(maxWidth), 75f);
            
            bool isActive = ShooZoneOverlayHandler.ShowShooZonesToggle;
            
            // Create texture for button
            Texture2D icon = ContentFinder<Texture2D>.Get("UI/Commands/ShowShooZones", false);
            if (icon == null)
            {
                // Fallback icon if texture not found
                icon = TexButton.ShowZones;
            }
            
            // Draw button using simple approach
            if (Widgets.ButtonImage(rect, icon))
            {
                ShooZoneOverlayHandler.ToggleShooZoneVisibility();
                return new GizmoResult(GizmoState.Interacted);
            }
            
            // Handle tooltip
            string tooltip = "ShooZoneToggleTooltip".Translate();
            TooltipHandler.TipRegion(rect, tooltip);
            
            // Handle hotkey
            if (KeyBindingDefOf.Misc8.KeyDownEvent) // Using Misc8 for Shoo zone toggle
            {
                ShooZoneOverlayHandler.ToggleShooZoneVisibility();
                return new GizmoResult(GizmoState.Interacted);
            }
            
            return new GizmoResult(GizmoState.Clear);
        }

        public override float GetWidth(float maxWidth)
        {
            return 75f; // Standard gizmo width
        }
    }
}
