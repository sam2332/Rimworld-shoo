using RimWorld;

namespace ShooZone
{
    /// <summary>
    /// DefOf references for Shoo Zone mod (if needed for future expansion)
    /// </summary>
    [DefOf]
    public static class ShooZoneDefOf
    {
        // For now, we don't need any specific DefOf references
        // Zones work through designators in DesignationCategoryDef
        
        static ShooZoneDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ShooZoneDefOf));
        }
    }
}
