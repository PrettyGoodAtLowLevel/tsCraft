using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.BlockEntities;
using OurCraft.Blocks.Meshing;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Blocks.BlockTypes
{
    public class ChestBlock : DefaultBlock
    {
        //adds the properties to THIS instance of the block
        public ChestBlock(string name, BlockShape shape) : base(name, shape) { }

        public override BlockEntity CreateBlockEntity(BlockState state, Vector3i globalPosition)
        {
            return new ChestBlockEntity
            {
                GlobalPosition = globalPosition,
            };
        }

        public override void PlaceBlockState(Vector3 globalPos, Vector3 hitNormal, BlockState thisBlock, ChunkManager world)
        {
            WorldBlockData.SetBlock(globalPos + hitNormal, DefaultState, world);
        }

        public override void OnPlaced(Vector3i pos, ChunkManager world, BlockState state)
        {
            BlockEntity? ent = WorldBlockData.TryGetBlockEntity(pos, world);
            if (ent == null) return;
        }

        public override bool HasBlockEntity => true;
    }
}
