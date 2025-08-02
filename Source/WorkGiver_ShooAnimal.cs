using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ShooZone
{
    /// <summary>
    /// WorkGiver that finds animals in Shoo zones and assigns colonists to shoo them away
    /// </summary>
    public class WorkGiver_ShooAnimal : WorkGiver_Scanner
    {
        public override PathEndMode PathEndMode => PathEndMode.Touch;
        
        public override bool Prioritized => true;
        
        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            if (pawn?.Map == null) yield break;
            
            Log.Message($"[ShooZone] PotentialWorkThingsGlobal called for {pawn.NameShortColored}");
            
            // Find all animals that are in shoo zones and should be shooed
            foreach (Pawn animal in pawn.Map.mapPawns.AllPawnsSpawned)
            {
                if (ShouldShooAnimal(pawn, animal))
                {
                    Log.Message($"[ShooZone] Found potential target: {animal.NameShortColored}");
                    yield return animal;
                }
            }
        }
        
        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            // Skip if there are no shoo zones or no animals to shoo
            if (pawn?.Map == null) return true;
            
            var shooZones = pawn.Map.zoneManager.AllZones.OfType<Zone_Shoo>().ToList();
            if (!shooZones.Any())
            {
                Log.Message($"[ShooZone] ShouldSkip: No shoo zones found");
                return true;
            }
            
            bool hasValidZones = shooZones.Any(zone => zone.cells.Any() && zone.settings.AllowsAnyAnimal());
            if (!hasValidZones)
            {
                Log.Message($"[ShooZone] ShouldSkip: No valid shoo zones with animals allowed");
                return true;
            }
            
            Log.Message($"[ShooZone] ShouldSkip: Found {shooZones.Count} shoo zones, should not skip");
            return false;
        }
        
        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!(t is Pawn animal)) return false;
            
            bool shouldShoo = ShouldShooAnimal(pawn, animal);
            bool canShoo = CanShooAnimal(pawn, animal, forced);
            
            Log.Message($"[ShooZone] HasJobOnThing: {animal.NameShortColored} - ShouldShoo: {shouldShoo}, CanShoo: {canShoo}");
            
            return shouldShoo && canShoo;
        }
        
        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            if (!(t is Pawn animal)) return null;
            
            if (!ShouldShooAnimal(pawn, animal) || 
                !CanShooAnimal(pawn, animal, forced))
            {
                return null;
            }
            
            return JobMaker.MakeJob(ShooZoneDefOf.ShooAnimal, animal);
        }
        
        public override float GetPriority(Pawn pawn, TargetInfo target)
        {
            if (!(target.Thing is Pawn animal)) return 0f;
            
            // Higher priority for animals that have been in the zone longer
            // or are more problematic (predators, etc.)
            float priority = 0.5f;
            
            // Increase priority for dangerous animals
            if (animal.RaceProps.predator)
            {
                priority += 0.3f;
            }
            
            // Increase priority for wild animals vs tamed
            if (animal.Faction == null)
            {
                priority += 0.2f;
            }
            
            // Distance factor - closer animals get higher priority
            float distance = pawn.Position.DistanceTo(animal.Position);
            priority += UnityEngine.Mathf.Max(0f, (50f - distance) / 50f * 0.3f);
            
            return priority;
        }
        
        private bool ShouldShooAnimal(Pawn colonist, Pawn animal)
        {
            if (animal == null || !animal.Spawned || animal.Map != colonist.Map)
            {
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal?.NameShortColored ?? "null"} - Failed basic checks");
                return false;
            }
                
            // Don't shoo non-animals
            if (!animal.AnimalOrWildMan())
            {
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Not an animal");
                return false;
            }
                
            // Don't shoo downed or dead animals
            if (animal.Downed || animal.Dead)
            {
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Downed or dead");
                return false;
            }
                
            // Don't shoo if the animal is already fleeing
            if (animal.MentalStateDef == MentalStateDefOf.PanicFlee)
            {
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Already fleeing");
                return false;
            }
                
            // Check if animal is in any shoo zone
            Zone_Shoo shooZone = animal.Position.GetZone(animal.Map) as Zone_Shoo;
            if (shooZone == null)
            {
                Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - Not in a shoo zone");
                return false;
            }
                
            // Check if the zone settings allow shooing this animal
            bool shouldShoo = shooZone.ShouldShooAnimal(animal);
            Log.Message($"[ShooZone] ShouldShooAnimal: {animal.NameShortColored} - In shoo zone, zone allows: {shouldShoo}");
            return shouldShoo;
        }
        
        private bool CanShooAnimal(Pawn colonist, Pawn animal, bool forced)
        {
            // Check if colonist can reach and reserve the animal
            if (!colonist.CanReserveAndReach(animal, PathEndMode.Touch, Danger.Some, 1, -1, null, forced))
            {
                Log.Message($"[ShooZone] CanShooAnimal: {colonist.NameShortColored} cannot reach/reserve {animal.NameShortColored}");
                return false;
            }
            
            // Don't shoo animals that are already being handled by someone else
            if (animal.jobs?.curJob != null && 
                (animal.jobs.curJob.def == JobDefOf.Follow || 
                 animal.jobs.curJob.def == JobDefOf.Wait_Combat))
            {
                Log.Message($"[ShooZone] CanShooAnimal: {animal.NameShortColored} is being handled by someone else");
                return false;
            }
            
            // Check if animal is in a mental state that would make shooing ineffective
            if (animal.InMentalState && animal.MentalStateDef.blockNormalThoughts)
            {
                Log.Message($"[ShooZone] CanShooAnimal: {animal.NameShortColored} is in blocking mental state");
                return false;
            }
            
            Log.Message($"[ShooZone] CanShooAnimal: {colonist.NameShortColored} can shoo {animal.NameShortColored}");
            return true;
        }
    }
}
