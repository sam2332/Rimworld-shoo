using RimWorld;

namespace ShooZone
{
    /// <summary>
    /// DefOf references for Shoo Zone mod
    /// </summary>
    [DefOf]
    public static class ShooZoneDefOf
    {
        // Our designator def
        public static DesignatorDef Zone_Shoo;
        
        static ShooZoneDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ShooZoneDefOf));
        }
    }
}
