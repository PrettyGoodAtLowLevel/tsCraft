using OpenTK.Mathematics;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Pathfinding.PathfindingTypes
{
    //contains helpers for getting positions for air pathfinding mobs
    public class AirPathfinding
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
                new( 0, 1, 0 ),
                new( 0,-1, 0 ),
            ];

            foreach (Vector3i direction in directions)
            {
                Vector3i horizontalPosition = currentPosition + direction;

                //try moving normally
                if (MobPathfinding.MobCanOccupy(world, horizontalPosition, mobDef))
                {
                    neighbors.Add(new PotentialPathNode { position = horizontalPosition, type = PathNodeType.Default });
                    continue;
                }
            }
            return neighbors;
        }
    }
}
