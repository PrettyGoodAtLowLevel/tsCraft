using OpenTK.Mathematics;

namespace OurCraft.Blocks.BlockData
{
    //scheduled block tick, used for delayed block updates
    public readonly struct ScheduledBlockTick
    {
        public readonly Vector3i Position;
        public readonly long ExecuteTick;
        public readonly BlockState Block;

        public ScheduledBlockTick(Vector3i position, BlockState block, long executeTick)
        {
            Position = position;
            Block = block;
            ExecuteTick = executeTick;
        }
    }
}
