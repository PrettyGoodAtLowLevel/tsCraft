using OpenTK.Mathematics;
using OurCraft.Blocks.Block_Properties;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.Meshing;
using OurCraft.Terrain_Generation.StructureInfo;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Blocks.Block_Implementations
{
    //like a full block, but can be face in different axises
    public class BlockLog : DefaultBlock
    {
        //specifies the direction the log is oriented
        public static readonly EnumProperty<Axis> AXIS;

        //initializes the bits for a Log block implementation
        static BlockLog()
        {
            var layout = new PropertyLayoutBuilder();
            AXIS = layout.AddEnum<Axis>();
        }

        //adds the properties to THIS instance of the block
        public BlockLog(string name, BlockShape shape): base(name, shape)
        {
            Properties.Add(AXIS);
            PropertyLookup.Add(AXIS, 0);
        }

        //just add regular block to chunk, switch axis based on hit normal
        public override void PlaceBlockState(Vector3 globalPos, Vector3 hitNormal, BlockState thisBlock, ChunkManager world)
        {
            Axis axis = Axis.Y;
            if (Math.Abs(hitNormal.Y) > 0.5f) axis = Axis.Y;
            else if (Math.Abs(hitNormal.X) > 0.5f) axis = Axis.X;
            else if (Math.Abs(hitNormal.Z) > 0.5f) axis = Axis.Z;

            var stateToPlace = DefaultState.With(AXIS, axis); 
            WorldData.SetBlockState(globalPos + hitNormal, stateToPlace, world);
        }

        public override ushort RotateMeta(ushort meta, StructureRotationType rotation)
        {
            if (rotation == StructureRotationType.NORTH || rotation == StructureRotationType.SOUTH) return meta;          

            return AXIS.Decode(meta) switch
            {
                Axis.X => AXIS.Encode(meta, Axis.Z),
                Axis.Z => AXIS.Encode(meta, Axis.X),
                _ => meta //y axis
            };
        }

        //interprets the axis of the log block
        public override void DebugState(BlockState thisBlock)
        {
            base.DebugState(thisBlock);
            Axis axis = thisBlock.GetProperty(AXIS);
            Console.WriteLine(", Axis: " + axis.ToString());
        }
    }
}
