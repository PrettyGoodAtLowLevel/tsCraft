using OpenTK.Mathematics;
using OurCraft.Gameplay.Mobs.Pathfinding.PathfindingTypes;
using OurCraft.Physics.PhysicsData;
using OurCraft.Physics.System;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Pathfinding
{
    //contains helpers for calculating paths for different types of mobs
    public class MobPathfinding
    {  
        //calculates an estimated distance between two positions
        public static float CalculateHeuristic(Vector3i from, Vector3i to, MobDefinition mobDef)
        {
            int xDistance = Math.Abs(from.X - to.X);
            int yDistance = Math.Abs(from.Y - to.Y);
            int zDistance = Math.Abs(from.Z - to.Z);

            return xDistance + (yDistance * 0.55f) + zDistance;
        }

        //gets the cost of moving between two positions
        public static float GetMovementCost(Vector3i movePos, Vector3i prevPos, PotentialPathNode node, MobDefinition mobDef)
        {
            //currently treat straight as 1, diagonal as sqrt 2
            Vector3i dist = movePos - prevPos;

            //total distance
            float distCost = dist.X != 0 && dist.Z != 0 ? 1.1f : 1.0f;

            //type of movement dictates extra cost
            float moveCost = node.type == PathNodeType.Default ? 0 :
            node.type == PathNodeType.Jump ? 0.5f : 0.75f;

            //eventually place mob movement cost logic here
            float mobPrefCost = GetMobMovementCost(movePos, prevPos, node, mobDef);

            //combine all costs for total movement cost
            return distCost + moveCost + mobPrefCost;
        }

        //gets all positions that the mob can move to
        public static List<PotentialPathNode> GetValidNeighbors(Vector3i currentPosition, MobDefinition mobDef, ChunkManager world)
        {
            return mobDef.PathfindingType switch
            {
                MobPathfindingType.Ground => GroundPathfinding.GetValidNeighbors(currentPosition, mobDef, world),
                MobPathfindingType.Flying => AirPathfinding.GetValidNeighbors(currentPosition, mobDef, world),
                _ => GroundPathfinding.GetValidNeighbors(currentPosition, mobDef, world),
            };
        }

        //gets the cost of a mob moving
        private static float GetMobMovementCost(Vector3i movePos, Vector3i prevPos, PotentialPathNode node, MobDefinition mobDef)
        {
            return 1.0f;
        }

        //checks if a mob can stand somewhere
        public static bool MobCanStandAt(ChunkManager world, Vector3i position, MobDefinition mobDef, float dropDistance = 0.5f)
        {
            return PhysicsHelpers.MobCanStandAt(world, position, mobDef, dropDistance);
        }

        //checks if a mob can occupy a spot without colliding
        public static bool MobCanOccupy(ChunkManager world, Vector3i position, MobDefinition mobDef)
        {
            AABB box = new()
            {
                min = new Vector3d(-mobDef.Width / 2, 0, -mobDef.Width / 2) + position,
                max = new Vector3d(mobDef.Width / 2, mobDef.Height, mobDef.Width / 2) + position
            };

            return !PhysicsHelpers.BoxCollidesWorld(world, box.Offset(new Vector3d(0.5, 0, 0.5)));
        }

        //checks if a mob can move to a position
        public static bool CanMoveTo(ChunkManager world, Vector3i from, Vector3i to, MobDefinition mobDef)
        {
            Vector3i delta = to - from;

            //don't allow completely arbitrary path nodes
            if (Math.Abs(delta.X) > 1 || Math.Abs(delta.Z) > 1)
            {
                return false;
            }

            //destination must be occupiable
            if (!MobCanOccupy(world, to, mobDef))
            {
                return false;
            }

            //horizontal movement
            if (delta.Y == 0)
            {
                return CanMoveHorizontally(world, from, to, mobDef);
            }

            //jumping
            if (delta.Y > 0)
            {
                return CanJumpTo(world, from, to, mobDef);
            }

            //falling
            return CanDropTo(world, from, to, mobDef);
        }

        //checks if a mob can move horizontally to a position
        private static bool CanMoveHorizontally(ChunkManager world, Vector3i from, Vector3i to,  MobDefinition mobDef)
        {
            Vector3i delta = to - from;

            //straight movement
            if (delta.X == 0 || delta.Z == 0)
            {
                return MobCanOccupy(world, to, mobDef);
            }

            //diagonal movement
            Vector3i xStep = from + new Vector3i(delta.X, 0, 0);
            Vector3i zStep = from + new Vector3i(0, 0, delta.Z);

            return MobCanOccupy(world, xStep, mobDef) 
            && MobCanOccupy(world, zStep, mobDef) && MobCanOccupy(world, to, mobDef);
        }

        //checks if a mob can jump to a location
        public static bool CanJumpTo(ChunkManager world, Vector3i from, Vector3i to, MobDefinition mobDef)
        {
            //must actually move upward
            if (to.Y <= from.Y) return false;

            //only allow a one-block jump for now
            if (to.Y - from.Y > 1) return false;

            //the mob needs enough clearance to rise
            Vector3i jumpPosition = from + Vector3i.UnitY;
            if (!MobCanOccupy(world, jumpPosition, mobDef))  return false;

            //make sure the horizontal portion isnt cutting through a corner          
            if (!CanMoveHorizontally(world, jumpPosition, to, mobDef))
            {
                return false;
            }

            //finally make sure the destination itself is valid
            return MobCanOccupy(world, to, mobDef);
        }

        //checks if a mob can drop to a location
        public static bool CanDropTo(ChunkManager world, Vector3i from, Vector3i to, MobDefinition mobDef)
        {
            //must actually move downward
            if (to.Y >= from.Y) return false;

            //dont allow arbitrary huge drops
            if (from.Y - to.Y > 3) return false;
            Vector3i horizontalDestination = new(to.X, from.Y, to.Z);

            //check if we can get horizontally over the destination
            if (!CanMoveHorizontally(world, from, horizontalDestination, mobDef))
            {
                return false;
            }

            //check the spaces the mob falls through
            int dropDistance = from.Y - to.Y;

            for (int i = 1; i < dropDistance; i++)
            {
                Vector3i fallPosition = new(horizontalDestination.X, from.Y - i, horizontalDestination.Z);
                if (!MobCanOccupy(world, fallPosition, mobDef)) return false;
            }

            //check if the mob can actually occupy the landing position
            return MobCanOccupy(world, to, mobDef);
        }
    }
}