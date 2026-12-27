using OpenTK.Mathematics;
using OurCraft.Blocks.BlockStates;
using OurCraft.Blocks.Meshing;
using OurCraft.Physics.PhysicsData;
using OurCraft.TerrainGeneration.StructureInfo;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Blocks.BlockData
{
    //tightly packed neighbor block state data
    public struct NeighborBlocks
    {
        public BlockState thisState, bottom, top, front, back, right, left;
    }

    public enum BlockEntityRenderType
    {
        ChunkMesh, SeparateRenderer, Dynamic
    }

    //this is the actual logic that we point to once we have a blockstate
    public abstract class Block
    {
        //internal block data
        protected string name = "";       
        protected ushort id = 0;

        //properties
        public BlockState DefaultState => StateContainer?.DefaultState ?? new BlockState(id, 0); //block id with no meta
        public List<IBlockProperty> Properties = [];
        public Dictionary<IBlockProperty, byte> PropertyLookup = [];
        public BlockStateContainer StateContainer = new();

        //physics
        public bool detectsCollision = false;
        public bool physicsSolid = false;
        public bool isFluid = false;
        public bool climbable = false;

        public float friction = 10.0f;
        public float wallFriction = 0.0f;
        public float bounce = 0.0f;

        //visuals
        public BlockShape blockShape;
        public BlockEntityRenderType blockEntityRenderType;
        public bool IsRenderSolid = true;

        //lighting
        public bool isLightSource = false;
        public bool blocksLight = false;
        public Vector3i blockLightLevel = Vector3i.Zero;
        public int skyLightAttenuation = 15;

        //globals
        public static readonly BlockState AIR;
        static Block() { AIR = new BlockState(0); }

        //ctr
        public Block(string name, BlockShape shape)
        {
            this.name = name;
            blockShape = shape;
        }

        //required data
        public void SetID(ushort id) { this.id = id; }
        public ushort GetID() { return id; }
        public virtual bool RequiresScheduledTicks => false;
        public virtual bool RequiresRandomTicks => false;
        public virtual bool HasBlockEntity => false;
        public virtual BlockEntity CreateBlockEntity(BlockState state, Vector3i globalPosition) { throw new InvalidOperationException(); }

        //world and player interactions
        public virtual void OnInteract(Vector3i pos, ChunkManager world, BlockState state) { }
        public virtual void RandomTick(Vector3i pos, ChunkManager world, BlockState state) { }
        public virtual void ScheduledTick(Vector3i pos, ChunkManager world, BlockState state) { }
        public virtual void OnNeighborChanged(Vector3i pos, ChunkManager world, BlockState state) { }
        public virtual void OnPlaced(Vector3i pos, ChunkManager world, BlockState state) { }
        public virtual void OnRemoved(Vector3i pos, ChunkManager world, BlockState state) { }

        //determines each block's way of changing the chunk block state data when placed
        public virtual void PlaceBlockState(Vector3i globalPos, Vector3i hitNormal, BlockState thisBlock, ChunkManager world) { }
        //determines which block state will be placed in the world if block was placed by player
        public virtual CollisionShape GetPredictedCollisionShape(Vector3 globalPos, Vector3 hitNormal, BlockState thisBlock, ChunkManager world) 
        { return DefaultState.GetCollisionShape(); }

        //block state
        public virtual void DebugState(BlockState state) { Console.Write("\n" + DefaultState.Name); }
        public string GetBlockName() => name;
        public bool HasProperty(IBlockProperty prop) => PropertyLookup.ContainsKey(prop);
        //rotations are very common metadata so included here
        public virtual ushort RotateMeta(ushort meta, StructureRotationType rotation) => meta;
        
        //lighting
        public virtual bool IsLightSource(BlockState state) => isLightSource; 
        public virtual bool IsLightPassable(BlockState state) => !blocksLight;
        public virtual Vector3i GetLightSourceLevel(BlockState state) => blockLightLevel;
        public virtual int GetSkyLightAttenuation(BlockState state) => skyLightAttenuation;
        public virtual bool AOSolid(BlockState state) => false;

        //physics
        public virtual bool DetectsCollision(BlockState state) => detectsCollision; //detects collisions
        public virtual bool IsPhysicsSolid(BlockState state) => physicsSolid;   //cant walk past
        public virtual bool IsFluid(BlockState state) => isFluid;
        public virtual CollisionShape GetCollisionShape(BlockState state) => CollisionShapeData.Empty;
        public virtual BlockPhysics GetBlockPhysics(BlockState state)
        {
            BlockPhysics physics = new()
            { friction = friction, bounce = bounce, wallFriction = wallFriction };
            return physics;
        }

        public virtual bool Replaceable(BlockState blockState)
        {
            return false;
        }
    }
}