using OpenTK.Mathematics;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Pathfinding
{
    //handles mob pathfinding
    public static class AStarPathfinding
    {
        //finds a path between two positions for a mob
        public static MobPath FindPath(Vector3i start, Vector3i target, MobDefinition mobDef, ChunkManager world, float tolerance = 0.5f, bool useYTolerance = false)
        {
            //nodes that have been discovered but not fully processed
            List<PathNode> openSet = new();

            //positions that have already been fully processed
            HashSet<Vector3i> closedSet = new();

            //keeps track of the PathNode associated with each position
            Dictionary<Vector3i, PathNode> allNodes = new();

            //create the starting node
            PathNode startNode = new()
            {
                Position = start,
                GCost = 0,
                HCost = MobPathfinding.CalculateHeuristic(start, target, mobDef),
                Parent = null
            };

            //initialize search set
            allNodes[start] = startNode;
            openSet.Add(startNode);

            //create nodes and processsed count
            PathNode closestNode = startNode;
            int processed = 0;

            //go through all nodes
            while (openSet.Count > 0)
            {
                //if processed over 500 nodes, pick closest path
                processed++;

                if (processed > 500)
                {
                    return ReconstructPath(closestNode);
                }

                //get closest node, check if close enough to target
                PathNode currentNode = GetLowestFCostNode(openSet);
                if (IsWithinTolerance(currentNode.Position, target, tolerance, useYTolerance))
                {
                    return ReconstructPath(currentNode);
                }

                openSet.Remove(currentNode);
                closedSet.Add(currentNode.Position);

                //get all valid neighbors and loop through them
                List<PotentialPathNode> neighbors = MobPathfinding.GetValidNeighbors(currentNode.Position, mobDef, world);
                foreach (PotentialPathNode neighborPosition in neighbors)
                {
                    if (closedSet.Contains(neighborPosition.position)) continue;

                    //calculate node cost
                    float movementCost = MobPathfinding.GetMovementCost(neighborPosition.position, currentNode.Position, neighborPosition, mobDef);
                    float newGCost = currentNode.GCost + movementCost;

                    //add node to all nodes
                    PathNode neighborNode;
                    if (allNodes.TryGetValue(neighborPosition.position, out PathNode? existingNode))
                    {
                        neighborNode = existingNode;
                    }
                    else
                    {
                        neighborNode = new PathNode()
                        {
                            Position = neighborPosition.position,
                            NodeType = neighborPosition.type
                        };
                        allNodes[neighborPosition.position] = neighborNode;
                    }

                    //add nodes to calculated set
                    if (!openSet.Contains(neighborNode) || newGCost < neighborNode.GCost)
                    {
                        neighborNode.Parent = currentNode;
                        neighborNode.GCost = newGCost;
                        neighborNode.HCost = MobPathfinding.CalculateHeuristic(neighborPosition.position, target, mobDef);

                        if (!openSet.Contains(neighborNode))
                        {
                            openSet.Add(neighborNode);
                        }

                        //keep track of the node physically closest to the target
                        if (neighborNode.HCost < closestNode.HCost)
                        {
                            closestNode = neighborNode;
                        }
                    }
                }
            }

            //no complete path was found, return the path that got closest to the target
            return ReconstructPath(closestNode);
        }

        //checks if the current position is close enough to the target
        public static bool IsWithinTolerance(Vector3i position, Vector3i target, float tolerance, bool useYTolerance)
        {
            float xDistance = Math.Abs(position.X - target.X);
            float zDistance = Math.Abs(position.Z - target.Z);

            if (useYTolerance)
            {
                float yDistance = Math.Abs(position.Y - target.Y);
                return xDistance <= tolerance && yDistance <= tolerance && zDistance <= tolerance;
            }
            return xDistance <= tolerance && zDistance <= tolerance;
        }

        //gets the node with the lowest F cost
        private static PathNode GetLowestFCostNode(List<PathNode> openSet)
        {
            PathNode lowestNode = openSet[0];

            foreach (PathNode node in openSet)
            {
                if (node.FCost < lowestNode.FCost)
                {
                    lowestNode = node;
                }
                else if (node.FCost == lowestNode.FCost && node.HCost < lowestNode.HCost)
                {
                    //if two nodes have the same F cost, prefer the one closer to the target
                    lowestNode = node;
                }
            }
            return lowestNode;
        }

        //constructs the final path by following parent nodes
        private static MobPath ReconstructPath(PathNode endNode)
        {
            MobPath path = new();
            PathNode? currentNode = endNode;

            //follow the parents backwards
            while (currentNode != null)
            {
                path.Positions.Add(new CompletedPathNode
                { 
                    position = currentNode.Position, type = currentNode.NodeType
                });

                currentNode = currentNode.Parent;
            }

            //we built the path backwards, so reverse it
            path.Positions.Reverse();
            path.FinalPosition = endNode.Position;
            return path;
        }
    }
}