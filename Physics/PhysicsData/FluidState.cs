using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.BlockStates;
using OurCraft.Blocks.BlockTypes;

namespace OurCraft.Physics.PhysicsData
{
    //represents fluid data in the world
    public readonly struct FluidState : IEquatable<FluidState>
    {
        public FluidLevel Level { get; }
        public bool Falling { get; }
        public bool flowing { get; }

        //default ctor
        public FluidState(FluidLevel level, bool falling, bool isFlowing = true)
        {
            Level = level;
            Falling = falling;
            flowing = isFlowing;
        }

        //creates from ushort
        public static FluidState FromMetadata(ushort metadata)
        {
            return new FluidState(FluidBlock.waterLevel.Decode(metadata), FluidBlock.falling.Decode(metadata), FluidBlock.flowing.Decode(metadata));
        }

        //converts to ushort
        public ushort ToMetadataUShort()
        {
            ushort metadata = 0;
            metadata = FluidBlock.waterLevel.Encode(metadata, Level);
            metadata = FluidBlock.falling.Encode(metadata, Falling);
            metadata = FluidBlock.flowing.Encode(metadata, flowing);
            return metadata;
        }

        //level conversion
        public static int GetSimulationLevel(FluidState fluid)
        {
            if (fluid.Level == FluidLevel.Full) return 8;
            return 8 - (int)fluid.Level;
        }

        public static FluidLevel FromSimulationLevel(int level)
        {
            level = Math.Clamp(level, 1, 8);
            if (level == 8) return FluidLevel.Full;
            return (FluidLevel)(8 - level);
        }

        //read fluid state
        public static FluidState ReadFluidState(BlockState state)
        {
            ushort meta = state.MetaData;
            return new FluidState(FluidBlock.waterLevel.Decode(meta), FluidBlock.falling.Decode(meta), FluidBlock.flowing.Decode(meta));
        }

        public bool Equals(FluidState other) =>
        Level == other.Level && Falling == other.Falling && flowing == other.flowing;
        public override bool Equals(object? obj) => obj is FluidState && Equals(obj);      
        public override int GetHashCode() => HashCode.Combine(Level, Falling, flowing);
    }

    //recomputation/retraction
    public struct FluidRecomputeResult
    {
        public bool HasFluid;
        public int Level;
        public bool Falling;
    }

    //represents horizontal support for fluid
    public struct HorizontalSupport
    {
        public int StrongestLevel;
        public int StrongestCount;
    }

    //represents a found fluid path
    public struct FluidPathResult
    {
        public bool Found;
        public bool North;
        public bool South;
        public bool East;
        public bool West;

        public FluidPathResult(bool found, bool north, bool south, bool east, bool west)
        {
            this.Found = found;
            this.North = north;
            this.South = south;
            this.East = east;
            this.West = west;
        }
    }
}