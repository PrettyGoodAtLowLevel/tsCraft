using OpenTK.Mathematics;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Pathfinding.PathfindingTypes
{
    //represents ground pathfinding for mobs
    public class GroundPathfinding
    {        
        //gets all positions that the mob can move to
        public static List<PotentialPathNode> GetValidNeighbors(Vector3i currentPosition, MobDefinition mobDef, ChunkManager world)
        {
            List<PotentialPathNode> neighbors = [];

            Vector3i[] directions =
            [
                new( 1, 0, 0 ),
                new(-1, 0, 0 ),
                new( 0, 0, 1 ),
                new( 0, 0,-1 ),

                new( 1, 0, 1 ),
                new( 1, 0,-1 ),
                new(-1, 0, 1 ),
                new(-1, 0,-1 ),
            ];

            foreach (Vector3i direction in directions)
            {
                Vector3i horizontalPosition = currentPosition + direction;
                Vector3i jumpPos = horizontalPosition + Vector3i.UnitY;

                //try moving normally
                if (MobPathfinding.MobCanStandAt(world, horizontalPosition, mobDef)
                && MobPathfinding.CanMoveTo(world, currentPosition, horizontalPosition, mobDef))
                {
                    neighbors.Add(new PotentialPathNode { position = horizontalPosition, type = PathNodeType.Default });
                    continue;
                }

                //try to jump              
                if (MobPathfinding.MobCanStandAt(world, jumpPos, mobDef)
                && MobPathfinding.CanMoveTo(world, currentPosition, jumpPos, mobDef))
                {
                    neighbors.Add(new PotentialPathNode { position = jumpPos, type = PathNodeType.Jump });
                    continue;
                }

                //try to drop down
                for (int i = 1; i <= 3; i++)
                {
                    Vector3i dropPos = horizontalPosition - (Vector3i.UnitY * i);
                    if (MobPathfinding.MobCanStandAt(world, dropPos, mobDef)
                    && MobPathfinding.MobCanOccupy(world, dropPos + Vector3i.UnitY, mobDef)
                    && MobPathfinding.CanMoveTo(world, currentPosition, dropPos, mobDef))
                    {
                        neighbors.Add(new PotentialPathNode { position = dropPos, type = PathNodeType.Drop });
                        continue;
                    }
                }
            }
            return neighbors;
        }
    }
}
