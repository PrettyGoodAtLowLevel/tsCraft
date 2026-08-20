using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.Meshing;

namespace OurCraft.Blocks.BlockTypes
{
    //empty block
    public class AirBlock : Block
    {
        public AirBlock(string name, BlockShape shape): base(name, shape)
        {
            IsRenderSolid = false;
        }

        //light can pass through air, durr
        public override bool IsLightPassable(BlockState state)
        {
            return true;
        }

        //air lets skylight fully pass
        public override int GetSkyLightAttenuation(BlockState state)
        {
            return 0;
        }

        public override bool Replaceable(BlockState blockState)
        {
            return true;
        }
    }
}
