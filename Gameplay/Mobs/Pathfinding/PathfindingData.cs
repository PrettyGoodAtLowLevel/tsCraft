using OpenTK.Mathematics;

namespace OurCraft.Gameplay.Mobs.Pathfinding
{
    //represents what type of path node we are dealing with
    public enum PathNodeType
    {
        Default,    //horizontal movement
        Drop,       //dropping down
        Jump,       //jumping up over a block
    }

    //represents a single node in the pathfinding search
    public class PathNode
    {
        public Vector3i Position;

        //cost from the start node to this node
        public float GCost;

        //estimated cost from this node to the target
        public float HCost;

        //total estimated cost
        public float FCost => GCost + HCost;

        //the node that led to this node
        public PathNode? Parent;

        //the type of node
        public PathNodeType NodeType;
    }

    //represents a completed path node
    public class CompletedPathNode
    {
        public Vector3i position;
        public PathNodeType type;
    }

    //represents a potential node for pathfinding, basically the same as completed path node, but a different name
    public class PotentialPathNode
    {
        public Vector3i position;
        public PathNodeType type;
    }

    //represents a completed path
    public class MobPath
    { 
        //a list of all path positions
        public List<CompletedPathNode> Positions = []; 

        //final position
        public Vector3i FinalPosition;
    }
}