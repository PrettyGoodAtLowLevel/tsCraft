using OpenTK.Mathematics;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Blocks.BlockData;
using OurCraft.TerrainGeneration.StructureInfo;
using OurCraft.World.WorldData;

namespace OurCraft.World.WorldGeneration.TerrainGen
{
    //helper for placing structure pieces and structures in chunks
    public static class StructurePlacer
    {
        //temporary current structure placer
        public static void PlaceStructures(Chunk chunk)
        {
            foreach (var instance in chunk.placedStructures) instance.Structure.PlaceStructureInChunk(instance, chunk);
        }

        //places a structure piece in a chunk, only sets overlapping blocks for optimization
        public static void PlacePieceInChunk(Vector3i worldPos, int yPosition, string structurePath, Chunk chunk, StructureRotationType rotation = StructureRotationType.NORTH)
        {
            using BinaryReader reader = new(File.OpenRead(structurePath));

            int width = reader.ReadInt32();
            int height = reader.ReadInt32();
            int depth = reader.ReadInt32();

            if (!TryGetIntersection(worldPos, chunk, width, depth,
            rotation, out IntersectionData intersection)) return;

            //read palette and block count
            ushort[] palette = ReadPalette(reader);

            reader.ReadInt32();
            long blocksStart = reader.BaseStream.Position;

            ReadIntersection(reader, blocksStart, palette, chunk, intersection, width, height, depth, rotation, yPosition);
        }

        //places the blocks after calculating all intersection volume and offset
        private static void ReadIntersection(BinaryReader reader, long blocksStart, ushort[] palette,
        Chunk chunk, IntersectionData intersection, int width, int height, int depth,
        StructureRotationType rotation, int yPosition)
        {
            BlockState structureVoid = BlockRegistry.GetDefaultBlockState("Structure Void");

            //convert overlap into stored coordinate bounds
            int storedMinX, storedMaxX;
            int storedMinZ, storedMaxZ;

            switch (rotation)
            {
                case StructureRotationType.NORTH:
                    storedMinX = intersection.StoredMinX - intersection.StructMinX;
                    storedMaxX = intersection.StoredMaxX - intersection.StructMinX;

                    storedMinZ = intersection.StoredMinZ - intersection.StructMinZ;
                    storedMaxZ = intersection.StoredMaxZ - intersection.StructMinZ;
                    break;

                case StructureRotationType.EAST:
                    storedMinX = intersection.StoredMinZ - intersection.StructMinZ;
                    storedMaxX = intersection.StoredMaxZ - intersection.StructMinZ;

                    storedMinZ = depth - (intersection.StoredMaxX - intersection.StructMinX);
                    storedMaxZ = depth - (intersection.StoredMinX - intersection.StructMinX);
                    break;

                case StructureRotationType.SOUTH:
                    storedMinX = width - (intersection.StoredMaxX - intersection.StructMinX);
                    storedMaxX = width - (intersection.StoredMinX - intersection.StructMinX);

                    storedMinZ = depth - (intersection.StoredMaxZ - intersection.StructMinZ);
                    storedMaxZ = depth - (intersection.StoredMinZ - intersection.StructMinZ);
                    break;

                case StructureRotationType.WEST:
                    storedMinX = width - (intersection.StoredMaxZ - intersection.StructMinZ);
                    storedMaxX = width - (intersection.StoredMinZ - intersection.StructMinZ);

                    storedMinZ = intersection.StoredMinX - intersection.StructMinX;
                    storedMaxZ = intersection.StoredMaxX - intersection.StructMinX;
                    break;

                default: return;
            }

            storedMinX = Math.Clamp(storedMinX, 0, width);
            storedMaxX = Math.Clamp(storedMaxX, 0, width);
            storedMinZ = Math.Clamp(storedMinZ, 0, depth);
            storedMaxZ = Math.Clamp(storedMaxZ, 0, depth);

            const int BlockSize = 4; //ushort palette + ushort meta
            for (int y = 0; y < height; y++)
            {
                for (int z = storedMinZ; z < storedMaxZ; z++)
                {
                    //seek to first needed block in this row.
                    long index = ((long)y * depth + z) * width + storedMinX;
                    reader.BaseStream.Position = blocksStart + index * BlockSize;

                    for (int x = storedMinX; x < storedMaxX; x++)
                    {
                        ushort paletteIndex = reader.ReadUInt16();
                        ushort meta = reader.ReadUInt16();

                        RotateStoredCoordinate(x, z, width, depth, rotation, out int rx, out int rz);
                        int worldX = intersection.StructMinX + rx;
                        int worldZ = intersection.StructMinZ + rz;

                        int localX = worldX - intersection.ChunkMinX;
                        int localZ = worldZ - intersection.ChunkMinZ;

                        ushort rotatedMeta = new BlockState(palette[paletteIndex], meta).RotateMeta(rotation);
                        BlockState state = new BlockState(palette[paletteIndex], rotatedMeta);
                        if (state == structureVoid) continue;
                        chunk.SetBlockUnsafe(new Vector3i(localX, yPosition + y, localZ), state);
                    }
                }
            }
        }

        //calculates the intersection data and returns if intersecting or not
        public static bool TryGetIntersection(Vector3i worldPos, Chunk chunk, int width, int depth,
        StructureRotationType rotation,  out IntersectionData data)
        {
            int rotatedWidth = rotation is StructureRotationType.NORTH or StructureRotationType.SOUTH ? width : depth;
            int rotatedDepth = rotation is StructureRotationType.NORTH or StructureRotationType.SOUTH ? depth : width;

            //structure bounds in world coordinates
            int structMinX = worldPos.X;
            int structMinZ = worldPos.Z;
            int structMaxX = structMinX + rotatedWidth;
            int structMaxZ = structMinZ + rotatedDepth;

            //chunk bounds
            int chunkMinX = chunk.ChunkPos.X * Chunk.CHUNK_WIDTH;
            int chunkMinZ = chunk.ChunkPos.Z * Chunk.CHUNK_WIDTH;
            int chunkMaxX = chunkMinX + Chunk.CHUNK_WIDTH;
            int chunkMaxZ = chunkMinZ + Chunk.CHUNK_WIDTH;

            //world-space overlap
            int overlapMinX = Math.Max(structMinX, chunkMinX);
            int overlapMaxX = Math.Min(structMaxX, chunkMaxX);

            int overlapMinZ = Math.Max(structMinZ, chunkMinZ);
            int overlapMaxZ = Math.Min(structMaxZ, chunkMaxZ);

            data = new IntersectionData(chunkMinX, chunkMinZ, structMinX, structMinZ,
            overlapMinX, overlapMaxX, overlapMinZ, overlapMaxZ);

            if (overlapMinX >= overlapMaxX || overlapMinZ >= overlapMaxZ) return false;
            else return true;
        }

        //helper for reading pallete of a structure file
        private static ushort[] ReadPalette(BinaryReader reader)
        {
            int paletteCount = reader.ReadInt32();
            ushort[] palette = new ushort[paletteCount];

            for (int i = 0; i < paletteCount; i++) palette[i] = BlockRegistry.GetBlockID(reader.ReadString());
            return palette;
        }

        //helper for dealing with rotations when calculating structure bounds
        private static void RotateStoredCoordinate(int x, int z, int width, int depth,
        StructureRotationType rotation, out int rx, out int rz)
        {
            switch (rotation)
            {
                default:
                case StructureRotationType.NORTH:
                rx = x; rz = z; break;

                case StructureRotationType.EAST:
                rx = depth - 1 - z; rz = x; break;

                case StructureRotationType.SOUTH:
                rx = width - 1 - x; rz = depth - 1 - z; break;

                case StructureRotationType.WEST:
                rx = z; rz = width - 1 - x; break;
            }
        }
    }

    //intersection data about a structure piece in a chunk
    public readonly struct IntersectionData
    {
        public readonly int ChunkMinX;
        public readonly int ChunkMinZ;

        public readonly int StructMinX;
        public readonly int StructMinZ;

        public readonly int StoredMinX;
        public readonly int StoredMaxX;

        public readonly int StoredMinZ;
        public readonly int StoredMaxZ;

        public IntersectionData(int chunkMinX, int chunkMinZ, int structMinX, int structMinZ, 
        int storedMinX, int storedMaxX, int storedMinZ, int storedMaxZ)
        {
            ChunkMinX = chunkMinX;
            ChunkMinZ = chunkMinZ;
            StructMinX = structMinX;
            StructMinZ = structMinZ;
            StoredMinX = storedMinX;
            StoredMaxX = storedMaxX;
            StoredMinZ = storedMinZ;
            StoredMaxZ = storedMaxZ;
        }
    }
}
