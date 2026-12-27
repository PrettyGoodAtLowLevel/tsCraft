using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.Meshing;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Blocks.BlockTypes
{
    //one state, full cuboid block 1m^3 size
    public class DefaultBlock : Block
    {
        public DefaultBlock(string name, BlockShape shape) : base(name, shape) { }

        public override void PlaceBlockState(Vector3i globalPos, Vector3i hitNormal, BlockState thisBlock, ChunkManager world)
        {
            WorldBlockData.SetBlockState(globalPos + hitNormal, DefaultState, world);
        }

        public override bool IsLightPassable(BlockState state) => !blocksLight;
        public override bool IsLightSource(BlockState state) => isLightSource;
        public override Vector3i GetLightSourceLevel(BlockState state) => blockLightLevel;       
        public override int GetSkyLightAttenuation(BlockState state) => skyLightAttenuation;
        public override bool AOSolid(BlockState state) => true;                      
        public override bool IsFluid(BlockState state) => isFluid;
        public override bool DetectsCollision(BlockState state) => detectsCollision;      
        public override bool IsPhysicsSolid(BlockState state) => physicsSolid;
        public override CollisionShape GetCollisionShape(BlockState state) => CollisionShapeData.FullBlock;
        public override BlockPhysics GetBlockPhysics(BlockState state)
        {
            return new BlockPhysics()
            { 
                friction = this.friction, wallFriction = this.wallFriction,
                bounce = this.bounce, 
                isFluid = this.isFluid, isClimbable = this.climbable
            };
        }
    }
}