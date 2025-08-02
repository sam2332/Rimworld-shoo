using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// Utility for managing Shoo Zone colors, similar to ZoneColorUtility
    /// </summary>
    [StaticConstructorOnStartup]
    public static class ShooZoneColorUtility
    {
        private static List<Color> shooZoneColors;
        private static int nextShooZoneColorIndex;
        private const float ZoneOpacity = 0.09f;

        static ShooZoneColorUtility()
        {
            shooZoneColors = new List<Color>();
            nextShooZoneColorIndex = 0;
            
            foreach (Color color in ShooZoneColors())
            {
                Color shooColor = new Color(color.r, color.g, color.b, ZoneOpacity);
                shooZoneColors.Add(shooColor);
            }
        }

        public static Color NextShooZoneColor()
        {
            Color result = shooZoneColors[nextShooZoneColorIndex];
            nextShooZoneColorIndex++;
            if (nextShooZoneColorIndex >= shooZoneColors.Count)
            {
                nextShooZoneColorIndex = 0;
            }
            return result;
        }

        private static IEnumerable<Color> ShooZoneColors()
        {
            // Shoo zone colors - use orange/yellow/red tones to suggest warning/caution
            yield return new Color(1f, 0.5f, 0f);     // Orange
            yield return new Color(1f, 0.8f, 0f);     // Gold
            yield return new Color(1f, 0.3f, 0f);     // Red-orange
            yield return new Color(1f, 0.9f, 0.2f);   // Yellow
            yield return new Color(0.9f, 0.4f, 0f);   // Dark orange
            yield return new Color(1f, 0.6f, 0.1f);   // Light orange
            yield return new Color(0.8f, 0.5f, 0f);   // Brown-orange
            yield return new Color(1f, 0.7f, 0f);     // Amber
        }
    }
}
