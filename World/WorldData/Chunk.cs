using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Graphics;
using OurCraft.TerrainGeneration.Data;
using OurCraft.TerrainGeneration.StructureInfo;
using OurCraft.Utils;

namespace OurCraft.World.WorldData
{
    //a Chunk is just a part of the world
    //chunks contain a lightmap, placed structures, block entities, list of subchunks (which hold block & mesh data), and a batched openGL mesh
    //the batched mesh allows for low draw calls and split subchunks allow for smaller remesh jobs & block storage
    public class Chunk
    {
        public const int HEIGHT_IN_SUBCHUNKS = WorldConstants.CHUNK_HEIGHT_IN_SUBCHUNKS;
        public const int WIDTH_IN_SUBCHUNKS = WorldConstants.CHUNK_WIDTH_IN_SUBCHUNKS;
        public const int CHUNK_HEIGHT = WorldConstants.CHUNK_HEIGHT;
        public const int CHUNK_WIDTH = WorldConstants.CHUNK_WIDTH;

        //positioning
        public ChunkCoord ChunkPos { get; private set; }
        public Vector3d ChunkMin { get; private set; }
        public Vector3d ChunkMax { get; private set; }
        public Vector3d RenderWorldPos { get; private set; }

        //block and generation data
        public SubChunk[] SubChunks { get; set; } = [];
        public readonly Dictionary<int, BlockEntity> BlockEntities = [];
        public ushort[,,] lightMap = new ushort[0, 0, 0];       
        public List<PlacedFeature> placedFeatures = [];
        public List<StructureStart> placedStructures = [];
        public int MaxSolidY { get; set; } = CHUNK_HEIGHT - 1;
        public int buildCount = 0;
        public bool hasBeenSentToRemesh = false;
        public bool builtWithAllNeighbors = false;
        public bool initalizedLightMap = false;
        public bool ranLighting = false;

        //state data
        volatile ChunkState state;
        public volatile bool terrainGenerating = false;
        public volatile bool placingStructures = false;
        public volatile bool lighting = false;
        public volatile bool meshing = false;
        public volatile bool needsRemesh = false;
        public List<int> changes = [];
        public bool[] DirtySubChunks { get; set; } = [];

        //creates a new chunk at the given coordinates, initializing its state and position
        public Chunk(ChunkCoord coord)
        {
            ChunkPos = coord;
            state = ChunkState.Initialized;

            RenderWorldPos = new Vector3d(ChunkPos.X * CHUNK_WIDTH, 0, ChunkPos.Z * CHUNK_WIDTH);
            ChunkMin = new Vector3d(ChunkPos.X * CHUNK_WIDTH, 0, ChunkPos.Z * CHUNK_WIDTH);
            ChunkMax = ChunkMin + new Vector3d(CHUNK_WIDTH, CHUNK_HEIGHT, CHUNK_WIDTH);
        }

        //deletes the gpu mesh for all subchunks, freeing up memory
        public void DeleteGpuMesh()
        {
            foreach (SubChunk? sub in SubChunks)
            {
                if (sub != null) Renderer.FreeSubChunk(sub);
            }
        }

        public void MarkForDeletion() => state = ChunkState.Deleted;
        public ChunkState GetState() => state;
        public void SetState(ChunkState state) => this.state = state;
        public bool TerrainSet() => state != ChunkState.Deleted && state != ChunkState.Initialized; //terrain is built
        public bool HasAllBlocks() => state != ChunkState.Deleted && state != ChunkState.Initialized && state != ChunkState.Terrain_Set; //structures are placed
        public bool IsMeshing() => terrainGenerating;
        public bool IsLit() => state == ChunkState.Lit || state == ChunkState.Mesh_Built  || state == ChunkState.Render_Ready;
        public bool Modifiyable() => state == ChunkState.Render_Ready;
        public bool Working() => terrainGenerating || placingStructures || lighting || meshing;
        public bool Deleted() => state == ChunkState.Deleted;

        //sets a block and entity, really slow, avoid in hot paths
        public void SetBlock(Vector3i localPos, BlockState newState) 
        {
            BlockState oldState = GetBlockStateSafe(localPos.X, localPos.Y, localPos.Z);
            int localBlockEntIndex = VoxelMath.ToBlockEntityIndex(localPos.X, localPos.Y, localPos.Z);

            //remove old entity if needed
            if (oldState.HasBlockEntity) RemoveBlockEntity(localBlockEntIndex);

            //set the actual voxel
            SetBlockState(localPos.X, localPos.Y, localPos.Z, newState);

            //create new entity if needed
            if (newState.HasBlockEntity)
            {
                BlockEntity entity = newState.GetBlock.CreateBlockEntity(newState,
                new Vector3i(localPos.X + ChunkPos.X * CHUNK_WIDTH, localPos.Y, localPos.Z + ChunkPos.Z * CHUNK_WIDTH));
                AddBlockEntity(localBlockEntIndex, entity);
            }
        }

        //sets blocks and entity without checking for validity, really slow, avoid in hot paths
        public void SetBlockUnsafe(Vector3i localPos, BlockState newState) 
        {
            BlockState oldState = GetBlockStateSafe(localPos.X, localPos.Y, localPos.Z);
            int localBlockEntIndex = VoxelMath.ToBlockEntityIndex(localPos.X, localPos.Y, localPos.Z);

            //remove old entity if needed
            if (oldState.HasBlockEntity) RemoveBlockEntity(localBlockEntIndex);

            //set the actual voxel
            SetBlockStateUnsafe(localPos.X, localPos.Y, localPos.Z, newState);

            //create new entity if needed.
            if (newState.HasBlockEntity)
            {
                BlockEntity entity = newState.GetBlock.CreateBlockEntity(newState,
                new Vector3i(localPos.X + ChunkPos.X * CHUNK_WIDTH, localPos.Y, localPos.Z + ChunkPos.Z * CHUNK_WIDTH));
                AddBlockEntity(localBlockEntIndex, entity);
            }
        }

        //getse a block from coordinates, not slow, but not fastest, avoid in really fast paths
        public BlockState GetBlockStateSafe(int x, int globalY, int z) 
        {
            //fast modulus math
            const int sb = SubChunk.SUBCHUNK_SIZE - 1;
            if (TerrainSet() == false || globalY < 0 || globalY >= CHUNK_HEIGHT) return Block.AIR;           

            //get subchunk position
            int subChunkY = globalY / SubChunk.SUBCHUNK_SIZE;
            int localY = globalY & sb;

            return SubChunks[subChunkY].GetBlockState(x, localY, z);
        }

        //gets a block from coordinates, fastest, but not safe, be careful when using
        public BlockState GetBlockStateUnsafe(int x, int globalY, int z) 
        {
            //fast modulus math
            const int sb = SubChunk.SUBCHUNK_SIZE - 1;
            if (globalY < 0 || globalY >= CHUNK_HEIGHT) return Block.AIR;           

            //get subchunk position
            int subChunkY = globalY / SubChunk.SUBCHUNK_SIZE;
            int localY = globalY & sb;

            SubChunk sub = SubChunks[subChunkY];
            return sub.GetBlockState(x, localY, z);            
        }

        //sets a block state, marking the chunk as dirty and adding the y position to the changes list
        public void SetBlockState(int x, int globalY, int z, BlockState state)
        {
            //fast modulus math
            const int sb = SubChunk.SUBCHUNK_SIZE - 1;
            if (HasAllBlocks() == false || globalY < 0 || globalY > CHUNK_HEIGHT - 1) return;
            changes.Add(globalY);

            //get subchunk position
            int subChunkY = globalY / SubChunk.SUBCHUNK_SIZE;
            int localY = globalY & sb;

            SubChunks[subChunkY].SetBlock(x, localY, z, state);
        }

        //sets a block state without checking if the chunk has all blocks, this is faster but unsafe
        public void SetBlockStateUnsafe(int x, int globalY, int z, BlockState state)
        {
            //fast modulus math
            const int sb = SubChunk.SUBCHUNK_SIZE - 1;
            if (globalY < 0 || globalY > CHUNK_HEIGHT - 1) return;

            //get subchunk position
            int subChunkY = globalY / SubChunk.SUBCHUNK_SIZE;
            int localY = globalY & sb;

            SubChunks[subChunkY].SetBlock(x, localY, z, state);
        }

        //tries to get a block entity from the chunk, returns false if not found
        public bool TryGetBlockEntity(int localIndex, out BlockEntity? entity)
        {
            return BlockEntities.TryGetValue(localIndex, out entity);
        }

        //adds a block entity to the chunk
        public void AddBlockEntity(int localIndex, BlockEntity entity)
        {        
            BlockEntities.TryAdd(localIndex, entity);
        }

        //removes a block entity from the chunk
        public void RemoveBlockEntity(int localIndex)
        {
            BlockEntities.Remove(localIndex);
        }

        //gets the light value for a block, returns 0 if chunk is not fully generated or position is invalid
        public ushort GetLight(int x, int y, int z)
        {            
            if (HasAllBlocks() == false || !PosValid(x, y, z)) return 0;       
            return lightMap[x, y, z];
        }

        //sets the block light value for a block, preserving the skylight values
        public void SetBlockLight(int x, int y, int z, Vector3i value)
        {
            if (HasAllBlocks() == false || !PosValid(x, y, z)) return;

            //preserve the upper 4 bits for skylight
            ushort current = lightMap[x, y, z];    
            ushort preserved = (ushort)(current & 0xF000);

            //pack blocklight into the lower 12 bits
            ushort packed = (ushort)(value.X & 0xF |
            (value.Y & 0xF) << 4 | (value.Z & 0xF) << 8);
            lightMap[x, y, z] = (ushort)(preserved | packed);
        }

        //sets the skylight value for a block, preserving the block light values
        public void SetSkyLight(int x, int y, int z, int value)
        {
            if (HasAllBlocks() == false || !PosValid(x, y, z)) return;

            //read the current light value
            ushort current = lightMap[x, y, z];

            //rreserve the lower 12 bits of block lights
            ushort preservedBlockLight = (ushort)(current & 0x0FFF);
            ushort newSkyLight = (ushort)((value & 0xF) << 12);

            //combine preserved block light with new sky light
            lightMap[x, y, z] = (ushort)(preservedBlockLight | newSkyLight);
        }

        //helpers
        public static bool PosValid(int x, int y, int z)
        {
            return x >= 0 && x < CHUNK_WIDTH
            && z >= 0 && z < CHUNK_WIDTH
            && y >= 0 && y < CHUNK_HEIGHT;
        }
    }
}