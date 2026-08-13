using OpenTK.Mathematics;
using OurCraft.Terrain_Generation.Noise;
using OurCraft.Terrain_Generation.Registries;
using OurCraft.Terrain_Generation.StructureInfo;
using OurCraft.Utility;
using OurCraft.World.WorldData;
using OurCraft.Terrain_Generation.Data;

namespace OurCraft.World.WorldGeneration.Terrain_Gen
{
    //contains helpers for placing structures and seeding structures in a chunk
    public static class StructureGenerator
    {
        private const int CHUNK_WIDTH = WorldConstants.CHUNK_WIDTH;

        //finds all structure starts in a chunk and accepts non colliding ones
        public static void StructureStart(Chunk chunk)
        {
            List<Structure> allStructures = new(StructureRegistry.GetAllStructures());
            if (allStructures.Count == 0) return;

            int chunkMinX = chunk.ChunkPos.X * CHUNK_WIDTH;
            int chunkMinZ = chunk.ChunkPos.Z * CHUNK_WIDTH;
            int chunkMaxX = chunkMinX + CHUNK_WIDTH - 1;
            int chunkMaxZ = chunkMinZ + CHUNK_WIDTH - 1;

            foreach (var structure in allStructures) { AddStructureToChunk(structure, chunk, chunkMinX, chunkMinZ, chunkMaxX, chunkMaxZ); }
        }

        //goes through cell coords of a structure that intersect with chunk and tries to add structure start
        private static void AddStructureToChunk(Structure structure, Chunk chunk, int cMinX, int cMinZ, int cMaxX, int cMaxZ)
        {
            int bias = structure.relativeSize;

            //expand by small structure bias to catch structures outside of chunk or cell
            int searchMinX = cMinX - bias;
            int searchMaxX = cMaxX + bias;
            int searchMinZ = cMinZ - bias;
            int searchMaxZ = cMaxZ + bias;

            int minCellX = VoxelMath.FloorDiv(searchMinX, structure.cellSize);
            int maxCellX = VoxelMath.FloorDiv(searchMaxX, structure.cellSize);
            int minCellZ = VoxelMath.FloorDiv(searchMinZ, structure.cellSize);
            int maxCellZ = VoxelMath.FloorDiv(searchMaxZ, structure.cellSize);

            for (int cellX = minCellX; cellX <= maxCellX; cellX++)
            {
                for (int cellZ = minCellZ; cellZ <= maxCellZ; cellZ++)
                {
                    HashStructure(cellX, cellZ, structure, chunk);
                }
            }
        }

        //generates a structure and adds it to a chunk if intersecting and truly exists in cell
        private static void HashStructure(int cellX, int cellZ, Structure structure, Chunk chunk)
        {
            int cellSeed = VoxelMath.HashCellCoords(cellX, cellZ) << structure.name.GetHashCode() * structure.GetHashCode();
            Random rng = new(cellSeed);

            int cellMinX = cellX * structure.cellSize;
            int cellMinZ = cellZ * structure.cellSize;

            //check if cell contains chunk
            if (rng.Next(structure.cellChance - 1) != 0) return;

            //run rng to get world origin of deposit
            int worldX = cellMinX + rng.Next(structure.cellSize);
            int worldZ = cellMinZ + rng.Next(structure.cellSize);

            //skip if doesnt intersect with chunk
            int size = structure.relativeSize;

            int structMinX = worldX - size;
            int structMaxX = worldX + size;

            int structMinZ = worldZ - size;
            int structMaxZ = worldZ + size;

            int chunkMinX = chunk.ChunkPos.X * CHUNK_WIDTH;
            int chunkMinZ = chunk.ChunkPos.Z * CHUNK_WIDTH;
            int chunkMaxX = chunkMinX + CHUNK_WIDTH - 1;
            int chunkMaxZ = chunkMinZ + CHUNK_WIDTH - 1;

            //cull structure if cant be placed or doesnt touch chunk
            bool intersects = structMaxX >= chunkMinX && structMinX <= chunkMaxX &&
            structMaxZ >= chunkMinZ && structMinZ <= chunkMaxZ;
            if (!intersects) return;
            if (!structure.CanPlaceStructure(new Vector3i(worldX, 0, worldZ))) return;

            //add structure to found structure
            int seed = HashInstanceSeed(cellX, cellZ, structure, worldX, 0, worldZ);
            StructureStart instance = new StructureStart(structure, seed, new Vector3i(worldX, 0, worldZ));
            chunk.placedStructures.Add(instance);
        }

        //helper to create random seeds for a structure based on world coords and structure type
        private static int HashInstanceSeed(int cellX, int cellZ, Structure structure, int worldX, int worldY, int worldZ)
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + NoiseRouter.seed % 100000;
                hash = hash * 31 + cellX;
                hash = hash * 31 + cellZ;
                hash = hash * 31 + worldX;
                hash = hash * 31 + worldY;
                hash = hash * 31 + worldZ;
                hash = hash * 31 + structure.cellChance;
                hash = hash * 31 + structure.cellSize;
                hash = hash * 31 + (structure.name.GetHashCode());

                if (structure.structurePieces != null)
                {
                    for (int i = 0; i < structure.structurePieces.Count; i++) hash = hash * 31 + (structure.structurePieces[i].GetHashCode());
                }

                hash ^= (hash << 13);
                hash ^= (hash >> 17);
                hash ^= (hash << 5);

                return hash;
            }
        } 
    }
}