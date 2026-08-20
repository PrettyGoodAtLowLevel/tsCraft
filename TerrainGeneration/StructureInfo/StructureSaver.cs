using OpenTK.Mathematics;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Blocks.BlockData;
using OurCraft.World.WorldData.ChunkManaging;
using System.Diagnostics;

namespace OurCraft.TerrainGeneration.StructureInfo
{
    //halper for saving and loading structures
    public class StructureSaver
    {
        //saves any structure to a file
        public static void SaveStructure(Vector3i origin, int height, int depth, int width, ChunkManager world, string path)
        {
            Stopwatch sw = Stopwatch.StartNew();
            List<SavedBlock> blocks = new();

            //structure-local palette
            List<string> palette = new();
            Dictionary<string, ushort> paletteLookup = new();

            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < depth; z++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        BlockState state = WorldBlockData.GetBlockState(new Vector3i(origin.X + x, origin.Y + y, origin.Z + z), world);
                        string blockName = state.Name;
                        if (!paletteLookup.TryGetValue(blockName, out ushort paletteIndex))
                        {
                            paletteIndex = (ushort)palette.Count;

                            palette.Add(blockName);
                            paletteLookup.Add(blockName, paletteIndex);
                        }

                        blocks.Add(new SavedBlock
                        {
                            X = (ushort)x,
                            Y = (ushort)y,
                            Z = (ushort)z,
                            PaletteIndex = paletteIndex,
                            MetaData = state.MetaData
                        });
                    }
                }
            }

            using BinaryWriter writer = new(File.Open(path, FileMode.Create));

            //structure size
            writer.Write(width);
            writer.Write(height);
            writer.Write(depth);

            //palette
            writer.Write(palette.Count);
            foreach (string blockName in palette) writer.Write(blockName);

            //blocks
            writer.Write(blocks.Count);
            foreach (SavedBlock block in blocks)
            {
                writer.Write(block.PaletteIndex);
                writer.Write(block.MetaData);
            }

            Console.WriteLine($"Total Save Structure Time: {sw.ElapsedMilliseconds} ms");
        }

        //called after terrain generation, allows to place a structure into the world
        public static void PlaceStructureInWorld(Vector3i destination, string path, ChunkManager world, StructureRotationType rotation = StructureRotationType.NORTH)
        {
            Stopwatch sw = Stopwatch.StartNew();

            using BinaryReader reader = new(File.OpenRead(path));

            int width = reader.ReadInt32();
            int height = reader.ReadInt32();
            int depth = reader.ReadInt32();

            //read palette
            int paletteCount = reader.ReadInt32();

            ushort[] palette = new ushort[paletteCount];

            for (int i = 0; i < paletteCount; i++)
            {
                string blockName = reader.ReadString();
                palette[i] = BlockRegistry.GetBlockID(blockName);
            }

            //read blocks
            int count = reader.ReadInt32();

            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < depth; z++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        ushort paletteIndex = reader.ReadUInt16();
                        ushort meta = reader.ReadUInt16();

                        int rx = x;
                        int rz = z;

                        switch (rotation)
                        {
                            //default orientation
                            case StructureRotationType.NORTH:
                                rx = x;
                                rz = z;
                                break;

                            //90° clockwise
                            case StructureRotationType.EAST:
                                rx = depth - 1 - z;
                                rz = x;
                                break;

                            //180°
                            case StructureRotationType.SOUTH:
                                rx = width - 1 - x;
                                rz = depth - 1 - z;
                                break;

                            //270° clockwise
                            case StructureRotationType.WEST:
                                rx = z;
                                rz = width - 1 - x;
                                break;
                        }

                        ushort rotatedMeta = new BlockState(palette[paletteIndex], meta).RotateMeta(rotation);
                        BlockState state = new BlockState(palette[paletteIndex], rotatedMeta);
                        WorldBlockData.SetBlock(new Vector3i(destination.X + rx, destination.Y + y, destination.Z + rz), state, world);
                    }
                }
            }

            Console.WriteLine($"Total Place Structure Time: {sw.ElapsedMilliseconds} ms");
        }
    }
}
