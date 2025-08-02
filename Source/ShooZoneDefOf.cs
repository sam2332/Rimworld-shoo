using RimWorld;
using Verse;

namespace ShooZone
{
    /// <summary>
    /// DefOf references for Shoo Zone mod
    /// </summary>
    [DefOf]
    public static class ShooZoneDefOf
    {
        // Job def for shooing animals
        public static JobDef ShooAnimal;
        
        // Work type for animal shooing (use existing Handling work type)
        public static WorkTypeDef Handling;
        
        static ShooZoneDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(ShooZoneDefOf));
        }
    }
}
