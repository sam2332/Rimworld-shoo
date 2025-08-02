using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ShooZone
{
    /// <summary>
    /// Job driver that handles the animation and logic for shooing animals away
    /// </summary>
    public class JobDriver_ShooAnimal : JobDriver
    {
        private const TargetIndex AnimalIndex = TargetIndex.A;
        private const int ShooingDuration = 120; // 2 seconds at 60 ticks per second
        private const int WatchingDuration = 300; // 5 seconds to watch the animal flee
        private const float ShooRange = 4f; // How close the colonist needs to be
        private const float FleeDistance = 30f; // How far the animal should flee
        
        protected Pawn Animal => job?.targetA.IsValid == true ? job.targetA.Thing as Pawn : null;
        
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            if (job == null || Animal == null)
                return false;
                
            return pawn.Reserve(Animal, job, 1, -1, null, errorOnFailed);
        }
        
        protected override IEnumerable<Toil> MakeNewToils()
        {
            // Basic null checks
            if (job == null || pawn == null || Animal == null)
                yield break;
            
            // Fail if animal is invalid
            this.FailOnDespawnedOrNull(AnimalIndex);
            
            // Fail if animal is no longer in a shoo zone or shouldn't be shooed
            this.FailOn(() => !ShouldContinueShooingAnimal());
            
            // Go to the animal
            yield return Toils_Goto.GotoThing(AnimalIndex, PathEndMode.Touch)
                .FailOnSomeonePhysicallyInteracting(AnimalIndex);
            
            // Perform the shooing action
            Toil shooToil = new Toil
            {
                initAction = () =>
                {
                    // Make sure we're facing the animal
                    if (Animal != null && pawn?.rotationTracker != null)
                        pawn.rotationTracker.FaceTarget(Animal);
                },
                tickAction = () =>
                {
                    // Continue facing the animal during shooing
                    if (Animal != null && pawn?.rotationTracker != null)
                    {
                        pawn.rotationTracker.FaceTarget(Animal);
                        
                        // Show "Shoo!" text at the beginning and then every 2 seconds
                        int ticksLeft = pawn.jobs?.curDriver?.ticksLeftThisToil ?? 0;
                        int totalTicks = ShooingDuration;
                        int ticksElapsed = totalTicks - ticksLeft;
                        
                        if (ticksElapsed == 1 || ticksElapsed % 120 == 0)
                        {
                            if (pawn.DrawPos != null && pawn.Map != null)
                                MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "Shoo!", Color.white, 2f);
                        }
                    }
                },
                handlingFacing = true,
                defaultCompleteMode = ToilCompleteMode.Delay,
                defaultDuration = ShooingDuration
            };
            
            // Make the animal start fleeing when shooing finishes
            shooToil.AddFinishAction(() =>
            {
                StartAnimalFleeing();
            });
            
            yield return shooToil;
            
            // Watch and ensure the animal leaves the zone
            Toil watchToil = new Toil
            {
                initAction = () =>
                {
                    // Face the fleeing animal
                    if (Animal != null && pawn?.rotationTracker != null)
                        pawn.rotationTracker.FaceTarget(Animal);
                },
                tickAction = () =>
                {
                    // Keep watching the animal silently
                    if (Animal != null && pawn?.rotationTracker != null)
                    {
                        pawn.rotationTracker.FaceTarget(Animal);
                    }
                },
                handlingFacing = true,
                defaultCompleteMode = ToilCompleteMode.Delay,
                defaultDuration = WatchingDuration
            };
            
            // End early if animal leaves the zone
            watchToil.AddFailCondition(() => 
            {
                if (Animal == null || !Animal.Spawned) return true;
                Zone_Shoo shooZone = Animal.Position.GetZone(Animal.Map) as Zone_Shoo;
                return shooZone == null; // Success if animal left the zone
            });
            
            // Complete the job when watching is done
            watchToil.AddFinishAction(() =>
            {
                CompleteShooingJob();
            });
            
            yield return watchToil;
        }
        
        private bool ShouldContinueShooingAnimal()
        {
            if (Animal == null || !Animal.Spawned || Animal.Map != pawn.Map)
                return false;
                
            if (Animal.Downed || Animal.Dead)
                return false;
                
            // Check if animal is still in a shoo zone
            Zone_Shoo shooZone = Animal.Position.GetZone(Animal.Map) as Zone_Shoo;
            if (shooZone == null)
                return false;
                
            return shooZone.ShouldShooAnimal(Animal);
        }
        
        private void StartAnimalFleeing()
        {
            if (Animal == null || !Animal.Spawned) return;
            
            // Make the animal flee away from the shoo zone
            IntVec3 fleeDirection = CalculateFleeDirection();
            IntVec3 fleeTarget = Animal.Position + fleeDirection;
            
            // Ensure flee target is valid and within map bounds
            if (!fleeTarget.InBounds(Animal.Map) || !fleeTarget.Walkable(Animal.Map))
            {
                // Try to find a valid nearby cell
                if (!CellFinder.TryFindRandomCellNear(Animal.Position, Animal.Map, 15, 
                    c => c.Walkable(Animal.Map) && !(c.GetZone(Animal.Map) is Zone_Shoo), out fleeTarget))
                {
                    // Fallback: just move away from the pawn
                    fleeTarget = Animal.Position + (Animal.Position - pawn.Position);
                    if (!fleeTarget.InBounds(Animal.Map) || !fleeTarget.Walkable(Animal.Map))
                    {
                        return; // Give up if we can't find anywhere to flee
                    }
                }
            }
            
            // Force the animal to flee
            try
            {
                Job fleeJob = JobMaker.MakeJob(JobDefOf.Goto, fleeTarget);
                fleeJob.locomotionUrgency = LocomotionUrgency.Sprint;
                fleeJob.expiryInterval = 2500; // About 40 seconds
                fleeJob.checkOverrideOnExpire = true;
                
                Animal.jobs?.TryTakeOrderedJob(fleeJob, JobTag.Misc);
            }
            catch
            {
                // If job assignment fails, try mental state approach
                try
                {
                    Animal.mindState?.mentalBreaker?.TryDoRandomMoodCausedMentalBreak();
                }
                catch
                {
                    // Last resort: just push the animal away
                    if (Animal.pather?.Moving == false)
                    {
                        Animal.pather?.StartPath(fleeTarget, PathEndMode.OnCell);
                    }
                }
            }
        }
        
        private void CompleteShooingJob()
        {
            if (Animal == null || pawn == null) return;
            
            // Add experience based on mod settings
            var settings = ShooZoneModSettings.Settings;
            if (settings.enableExperienceGain)
            {
                // Add animal skill experience
                if (settings.animalSkillExperience > 0)
                    pawn.skills?.Learn(SkillDefOf.Animals, settings.animalSkillExperience);
                
                // Add social skill experience
                if (settings.socialSkillExperience > 0)
                    pawn.skills?.Learn(SkillDefOf.Social, settings.socialSkillExperience);
            }
            
            // Show success message
            if (PawnUtility.ShouldSendNotificationAbout(pawn))
            {
                string message;
                try
                {
                    message = "ShooSuccessful".Translate(pawn.NameShortColored, Animal.NameShortColored);
                }
                catch
                {
                    message = $"{pawn.NameShortColored} successfully shooed {Animal.NameShortColored} away.";
                }
                
                Messages.Message(message, pawn, MessageTypeDefOf.TaskCompletion, false);
            }
        }
        
        private void FinishShooingAnimal()
        {
            // This method is kept for backwards compatibility but now just calls the split methods
            StartAnimalFleeing();
            CompleteShooingJob();
        }
        
        private IntVec3 CalculateFleeDirection()
        {
            // Find the closest edge of the current shoo zone
            Zone_Shoo currentZone = Animal.Position.GetZone(Animal.Map) as Zone_Shoo;
            if (currentZone == null)
            {
                // Default to random direction if no zone
                return GenRadial.RadialPattern[Rand.Range(1, 8)];
            }
            
            // Find the direction towards the nearest zone edge
            IntVec3 animalPos = Animal.Position;
            IntVec3 nearestEdge = animalPos;
            float shortestDistance = float.MaxValue;
            
            // Check all cells adjacent to the zone to find the nearest exit
            foreach (IntVec3 cell in currentZone.cells)
            {
                foreach (IntVec3 adjacent in GenAdjFast.AdjacentCells8Way(cell))
                {
                    if (adjacent.InBounds(Animal.Map) && 
                        adjacent.GetZone(Animal.Map) != currentZone)
                    {
                        float distance = animalPos.DistanceToSquared(adjacent);
                        if (distance < shortestDistance)
                        {
                            shortestDistance = distance;
                            nearestEdge = adjacent;
                        }
                    }
                }
            }
            
            // Calculate direction from animal to nearest edge
            IntVec3 direction = (nearestEdge - animalPos);
            
            // Extend the direction for a proper flee distance
            if (direction.LengthHorizontalSquared > 0)
            {
                // Convert to vector3, normalize, then back to IntVec3
                Vector3 directionVector = direction.ToVector3();
                directionVector = directionVector.normalized * FleeDistance;
                return directionVector.ToIntVec3();
            }
            
            // Fallback to random direction
            return (GenRadial.RadialPattern[Rand.Range(1, 8)].ToVector3() * FleeDistance).ToIntVec3();
        }
    }
}
