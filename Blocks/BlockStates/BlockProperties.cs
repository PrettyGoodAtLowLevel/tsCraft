//contains a list of block state properties that block states can implement
namespace OurCraft.Blocks.BlockStates
{
    //for log rotation
    public enum Axis : byte 
    {
        X = 0,
        Y = 1,
        Z = 2,
    }

    //for slab tytes
    public enum SlabType : byte 
    {
        Bottom = 0,
        Top = 1,
        Double = 2
    }

    //for water levels
    public enum FluidLevel : byte
    {
        Full = 0,
        Level7 = 1,
        Level6 = 2,
        Level5 = 3,
        Level4 = 4,
        Level3 = 5,
        Level2 = 6,
        Level1 = 7,
    }
}
