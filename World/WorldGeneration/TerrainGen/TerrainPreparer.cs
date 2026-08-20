using OpenTK.Mathematics;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Blocks.BlockData;
using OurCraft.TerrainGeneration;
using OurCraft.TerrainGeneration.StructureInfo;
using OurCraft.World.WorldData;
using OurCraft.TerrainGeneration.Data;

namespace OurCraft.World.WorldGeneration.TerrainGen
{
    //contains helpers for preparing terrain in chunks for structures, during world gen
    public static class TerrainPreparer
    {
        //simply places a foundational support to a structure
        public static void BuildFoundation(Chunk chunk, Vector3i worldStartPos, int yPos, int width, int depth, StructureRotationType rotation, BlockState block)
        {
            if (!StructurePlacer.TryGetIntersection(worldStartPos, chunk, width, depth, rotation, out IntersectionData intersection)) return;

            //iterate only the overlapping footprint in world space.
            for (int worldX = intersection.StoredMinX; worldX < intersection.StoredMaxX; worldX++)
            {
                int localX = worldX - intersection.ChunkMinX;

                for (int worldZ = intersection.StoredMinZ; worldZ < intersection.StoredMaxZ; worldZ++)
                {
                    int localZ = worldZ - intersection.ChunkMinZ;

                    //build downward from the structure floor.
                    for (int y = yPos - 1; y >= 0; y--)
                    {
                        Vector3i localPos = new(localX, y, localZ);
                        BlockState state = chunk.GetBlockStateUnsafe(localX, y, localZ);

                        //stop once we hit solid ground.
                        if (state.IsPhysicsSolid) break;
                        chunk.SetBlockUnsafe(localPos, block);
                    }
                }
            }
        }

        //similar to buildfoundation, but samples biome blocks, slower than first method but usually looks more natural
        public static void BuildNaturalSupport(Chunk chunk, Vector3i worldStartPos, int yPos, int width, int depth, StructureRotationType rotation)
        {
            if (!StructurePlacer.TryGetIntersection(worldStartPos, chunk, width, depth, rotation, out IntersectionData intersection)) return;
            BlockState stone = BlockRegistry.GetDefaultBlockState("Stone");

            for (int worldX = intersection.StoredMinX; worldX < intersection.StoredMaxX; worldX++)
            {
                for (int worldZ = intersection.StoredMinZ; worldZ < intersection.StoredMaxZ; worldZ++)
                {
                    int localX = worldX - intersection.ChunkMinX;
                    int localZ = worldZ - intersection.ChunkMinZ;

                    Biome biome = OverworldGenerator.GetBiome(worldX, worldZ);

                    for (int y = yPos - 1; y >= 0; y--)
                    {
                        int depthBelowSurface = yPos - y - 1;

                        BlockState state = chunk.GetBlockStateUnsafe(localX, y, localZ);
                        if (state.IsPhysicsSolid) break;

                        BlockState blockSurface = OverworldGenerator.GetSurfaceBlock(biome, y);
                        BlockState blockSubSurface = OverworldGenerator.GetSubSurfaceBlock(biome, y);
                        BlockState block = depthBelowSurface > 3 ? stone : depthBelowSurface >= 1 ? blockSubSurface : blockSurface;

                        chunk.SetBlockUnsafe(new Vector3i(localX, y, localZ), block);
                    }
                }
            }
        }

        //helper for building village like roads
        public static void BuildSmoothRoad(Chunk chunk, Vector3i worldStartPos, int width, int depth, StructureRotationType rotation, BlockState pathBlock)
        {
            if (!StructurePlacer.TryGetIntersection(worldStartPos, chunk, width, depth, rotation, out IntersectionData intersection)) return;

            for (int worldX = intersection.StoredMinX; worldX < intersection.StoredMaxX; worldX++)
            {
                int localX = worldX - intersection.ChunkMinX;

                for (int worldZ = intersection.StoredMinZ; worldZ < intersection.StoredMaxZ; worldZ++)
                {
                    int localZ = worldZ - intersection.ChunkMinZ;
                    int y = OverworldGenerator.GetTrueTerrainHeight(worldX, worldZ, out _) - 1;

                    chunk.SetBlockUnsafe(new Vector3i(localX, y, localZ), pathBlock);
                }
            }
        }
    }
}
