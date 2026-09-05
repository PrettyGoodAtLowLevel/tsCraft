using OpenTK.Mathematics;
using OurCraft.Blocks.BlockStates;
using OurCraft.Blocks.BlockData;
using OurCraft.Graphics.ChunkRendering;
using OurCraft.TerrainGeneration;
using OurCraft.Utils;
using OurCraft.Graphics.GpuObjects;

namespace OurCraft.World.WorldData
{
    //SubChunks are small parts of chunks that contain block and mesh data
    //subchunks are utilized to split up meshing jobs and compress block state data
    public class SubChunk
    {
        public const int SUBCHUNK_SIZE = WorldConstants.SUBCHUNK_SIZE_IN_BLOCKS;
        public const int CHUNK_WIDTH = WorldConstants.CHUNK_WIDTH;

        public bool isAllAir = true;
        public bool hasRandomTick = false;

        //world data
        public int ChunkYPos { get; private set; } = 0;
        public readonly Chunk parent;

        //block storage
        private IBlockIndexStorage blockIndices;
        public BlockPalette palette;
        public List<ushort> lightSources = [];

        //mesh data
        public SubChunkMesh SolidGeoGPU { get; private set; }
        public SubChunkMesh TransparentGeoGPU { get; set; }
        public GPUMeshHandle SolidHandle;
        public GPUMeshHandle TransparentHandle;
        public Vector3d ChunkMin { get; private set; }
        public Vector3d ChunkMax { get; private set; }
        public SubChunkVisibilityMask occlusionMask;
        public int OcclusionFrame = 0;

        //default constructor, creates a new subchunk with empty block data and no mesh
        public SubChunk(Chunk parent, int yPos)
        {
            this.parent = parent;
            ChunkYPos = yPos;

            palette = new BlockPalette();
            blockIndices = new ByteBlockStorage(SUBCHUNK_SIZE * SUBCHUNK_SIZE * SUBCHUNK_SIZE);

            SolidGeoGPU = new();
            TransparentGeoGPU = new();

            ChunkMin = new Vector3d(parent.ChunkPos.X * CHUNK_WIDTH, ChunkYPos * SUBCHUNK_SIZE, parent.ChunkPos.Z * CHUNK_WIDTH);
            ChunkMax = ChunkMin + new Vector3d(CHUNK_WIDTH, SUBCHUNK_SIZE, CHUNK_WIDTH);
        }

        //clears the CPU mesh data, freeing up memory
        public void ClearCpuMesh()
        {
            SolidGeoGPU.ClearCpuData();
            TransparentGeoGPU.ClearCpuData();
        }

        //returns true if the subchunk has any mesh data, false otherwise
        public bool HasMesh()
        { 
            return SolidGeoGPU.HasVertexData() || TransparentGeoGPU.HasVertexData();
        }

        //returns the block state at the given coordinates
        public BlockState GetBlockState(int x, int y, int z)
        {
            int index = Flatten(x, y, z);
            int paletteIndex = blockIndices.Get(index);
            return palette.GetState(paletteIndex);
        }

        //sets a block state at the given coordinates, updating light sources and storage as needed
        public void SetBlock(int x, int y, int z, BlockState state)
        {
            int index = Flatten(x, y, z);
            int paletteIndex = palette.GetOrAddIndex(state);

            //update light sources if light block is reset
            BlockState oldState = GetBlockState(x, y, z);
            if (oldState.GetBlock.IsLightSource(oldState)) lightSources.Remove(VoxelMath.PackPos32(x, y, z));

            //if block we are adding is light source, then add to light sources
            if (state.GetBlock.IsLightSource(state)) lightSources.Add(VoxelMath.PackPos32(x, y, z));

            //auto-upgrade to ushort
            if (paletteIndex > byte.MaxValue && blockIndices is ByteBlockStorage) UpgradeStorage();

            if (state != OverworldGenerator.EmptyBlock) isAllAir = false;
            if (state.GetBlock.RequiresRandomTicks) hasRandomTick = true;

            blockIndices.Set(index, paletteIndex);
        }

        //really quick setblock, (like during density generation)
        public void SetBlockFast(int x, int y, int z, int paletteIndex)
        {
            int index = VoxelMath.SubChunkFlatten(x, y, z);        
            blockIndices.Set(index, paletteIndex);
        }

        //check if subchunk is all air, used for optimizations
        public bool IsAllAir()
        {
            return isAllAir;
        }

        //flattens 3d coordinates to 1d index
        private static int Flatten(int x, int y, int z)
        {
            return x + SUBCHUNK_SIZE * (y + SUBCHUNK_SIZE * z);
        }

        //change index data to support more block states
        private void UpgradeStorage()
        {
            var oldStorage = (ByteBlockStorage)blockIndices;
            var newStorage = new UShortBlockStorage(oldStorage.Length);

            for (int i = 0; i < oldStorage.Length; i++) newStorage.Set(i, oldStorage.Get(i));            
            blockIndices = newStorage;
        }
    }
}