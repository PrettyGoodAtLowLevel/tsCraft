using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Utils;
using OurCraft.World.WorldGeneration;

namespace OurCraft.World.WorldData.ChunkManaging
{
    //contains helpers for getting blocks, light values, and block entities
    public static class WorldBlockData
    {
        //gets block state from global position, invalid positions are treated as air
        public static BlockState GetBlockState(Vector3d pos, ChunkManager world)
        {
            //world to chunk coord
            int chunkX = (int)Math.Floor(pos.X / WorldConstants.CHUNK_WIDTH);
            int chunkZ = (int)Math.Floor(pos.Z / WorldConstants.CHUNK_WIDTH);
            Chunk? chunk = world.GetChunk(new ChunkCoord(chunkX, chunkZ));

            if (chunk == null || !chunk.TerrainSet()) return Block.AIR;

            //get local coords
            int lx = ModPow2((int)Math.Floor(pos.X), WorldConstants.CHUNK_WIDTH);
            int ly = (int)Math.Floor(pos.Y);
            int lz = ModPow2((int)Math.Floor(pos.Z), WorldConstants.CHUNK_WIDTH);

            return chunk.GetBlockStateSafe(lx, ly, lz);
        }

        //helper to try to fetch block entities in a chunk
        public static BlockEntity? TryGetBlockEntity(Vector3d pos, ChunkManager world)
        {
            int chunkX = (int)Math.Floor(pos.X / WorldConstants.CHUNK_WIDTH);
            int chunkZ = (int)Math.Floor(pos.Z / WorldConstants.CHUNK_WIDTH);
            Chunk? chunk = world.GetChunk(new ChunkCoord(chunkX, chunkZ));
            if (chunk == null || chunk.GetState() != ChunkState.Render_Ready) return null;

            //get local coords
            int lx = ModPow2((int)Math.Floor(pos.X), WorldConstants.CHUNK_WIDTH);
            int ly = (int)Math.Floor(pos.Y);
            int lz = ModPow2((int)Math.Floor(pos.Z), WorldConstants.CHUNK_WIDTH);

            int localIndex = VoxelMath.ToBlockEntityIndex(lx, ly, lz);
            chunk.TryGetBlockEntity(localIndex, out BlockEntity? entity);
            return entity;
        }

        //get the light in a chunk
        public static ushort GetLight(Vector3d pos, ChunkManager world)
        {
            //world to chunk coord
            int chunkX = (int)Math.Floor(pos.X / WorldConstants.CHUNK_WIDTH);
            int chunkZ = (int)Math.Floor(pos.Z / WorldConstants.CHUNK_WIDTH);
            Chunk? chunk = world.GetChunk(new ChunkCoord(chunkX, chunkZ));

            if (chunk == null || chunk.GetState() != ChunkState.Render_Ready) return 0;

            //get local coords
            int lx = ModPow2((int)Math.Floor(pos.X), WorldConstants.CHUNK_WIDTH);
            int ly = (int)Math.Floor(pos.Y);
            int lz = ModPow2((int)Math.Floor(pos.Z), WorldConstants.CHUNK_WIDTH);

            return chunk.GetLight(lx, ly, lz);
        }

        //get skylight from global pos
        public static byte GetSkyLight(Vector3d globalPos, ChunkManager world)
        {
            //world to chunk coord
            int chunkX = (int)Math.Floor(globalPos.X / WorldConstants.CHUNK_WIDTH);
            int chunkZ = (int)Math.Floor(globalPos.Z / WorldConstants.CHUNK_WIDTH);
            Chunk? chunk = world.GetChunk(new ChunkCoord(chunkX, chunkZ));

            if (chunk == null || chunk.GetState() != ChunkState.Render_Ready || chunk.Deleted() || !chunk.HasAllBlocks()) return 15;

            //get local coords
            int lx = ModPow2((int)Math.Floor(globalPos.X), WorldConstants.CHUNK_WIDTH);
            int ly = (int)Math.Floor(globalPos.Y);
            int lz = ModPow2((int)Math.Floor(globalPos.Z), WorldConstants.CHUNK_WIDTH);
            if (ly > WorldConstants.CHUNK_HEIGHT) return 15;

            return VoxelMath.UnpackLight16Sky(chunk.GetLight(lx, ly, lz));
        }

        //setblock that doesnt handle block entities, use carefully
        public static void SetBlockState(Vector3d pos, BlockState state, ChunkManager world)
        {
            if (pos.Y < 0 || pos.Y >= WorldConstants.CHUNK_HEIGHT) return;
            //world to chunk coord
            int chunkX = (int)Math.Floor(pos.X / WorldConstants.CHUNK_WIDTH);
            int chunkZ = (int)Math.Floor(pos.Z / WorldConstants.CHUNK_WIDTH);
            Chunk? chunk = world.GetChunk(new ChunkCoord(chunkX, chunkZ));

            //get local chunk positions
            int lx = ModPow2((int)Math.Floor(pos.X), WorldConstants.CHUNK_WIDTH);
            int ly = (int)Math.Floor(pos.Y);
            int lz = ModPow2((int)Math.Floor(pos.Z), WorldConstants.CHUNK_WIDTH);
            if (chunk == null || chunk.GetState() != ChunkState.Render_Ready) return;

            //update light
            BlockState prev = chunk.GetBlockStateSafe(lx, ly, lz);
            chunk.SetBlockState(lx, ly, lz, state);

            if (prev.IsLightSource) VoxelLightingEngine.RemoveBlockLight(world, chunk, (Vector3i)pos);
            if (!state.LightPassable) VoxelLightingEngine.RemoveBlockLight(world, chunk, (Vector3i)pos);
            if (state.SkyLightAttenuation != VoxelLightingEngine.MIN_LIGHT) VoxelLightingEngine.RemoveSkyLight(world, chunk, (Vector3i)pos);
            else if (!prev.LightPassable || prev.SkyLightAttenuation != VoxelLightingEngine.MAX_LIGHT) VoxelLightingEngine.RemoveLightBlocker(world, (Vector3i)pos);

            if (state.IsLightSource) VoxelLightingEngine.AddBlockLight(world, chunk, state, (Vector3i)pos);

            //chunks need to be updated
            ChunkLifeManager.MarkPosDirty((Vector3i)pos, chunk, world);
            world.modificationQueue.Enqueue(chunk.ChunkPos);
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX + 1, chunkZ));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX - 1, chunkZ));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX, chunkZ + 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX, chunkZ - 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX + 1, chunkZ + 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX - 1, chunkZ - 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX - 1, chunkZ + 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX + 1, chunkZ - 1));
        }

        //setblock with handling block entities
        public static void SetBlock(Vector3d pos, BlockState state, ChunkManager world, BlockUpdateFlags updateFlags = BlockUpdateFlags.FULL_REBUILD)
        {
            if (pos.Y < 0 || pos.Y >= WorldConstants.CHUNK_HEIGHT) return;
            //world to chunk coord
            int chunkX = (int)Math.Floor(pos.X / WorldConstants.CHUNK_WIDTH);
            int chunkZ = (int)Math.Floor(pos.Z / WorldConstants.CHUNK_WIDTH);
            Chunk? chunk = world.GetChunk(new ChunkCoord(chunkX, chunkZ));

            //get local chunk positions
            int lx = ModPow2((int)Math.Floor(pos.X), WorldConstants.CHUNK_WIDTH);
            int ly = (int)Math.Floor(pos.Y);
            int lz = ModPow2((int)Math.Floor(pos.Z), WorldConstants.CHUNK_WIDTH);
            if (chunk == null || chunk.GetState() != ChunkState.Render_Ready) return;

            BlockState prev = chunk.GetBlockStateSafe(lx, ly, lz);
            chunk.SetBlock(new Vector3i(lx, ly, lz), state);
            if (updateFlags == BlockUpdateFlags.INTERNAL) return; //opt out if only internal state change, no model/shape change

            //update light if full rebuild
            if (updateFlags == BlockUpdateFlags.FULL_REBUILD)
            {
                if (prev.IsLightSource) VoxelLightingEngine.RemoveBlockLight(world, chunk, (Vector3i)pos);
                if (!state.LightPassable) VoxelLightingEngine.RemoveBlockLight(world, chunk, (Vector3i)pos);
                if (state.SkyLightAttenuation != VoxelLightingEngine.MIN_LIGHT) VoxelLightingEngine.RemoveSkyLight(world, chunk, (Vector3i)pos);
                else if (!prev.LightPassable || prev.SkyLightAttenuation != VoxelLightingEngine.MAX_LIGHT) VoxelLightingEngine.RemoveLightBlocker(world, (Vector3i)pos);
                if (state.IsLightSource) VoxelLightingEngine.AddBlockLight(world, chunk, state, (Vector3i)pos);
            }

            //if mesh only rebuild or full rebuild update mesh
            ChunkLifeManager.MarkPosDirty((Vector3i)pos, chunk, world);

            world.modificationQueue.Enqueue(chunk.ChunkPos);
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX + 1, chunkZ));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX - 1, chunkZ));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX, chunkZ + 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX, chunkZ - 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX + 1, chunkZ + 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX - 1, chunkZ - 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX - 1, chunkZ + 1));
            world.modificationQueue.Enqueue(new ChunkCoord(chunkX + 1, chunkZ - 1));
        }

        //allows to enqueue scheduled ticks
        public static void ScheduleBlockTick(Vector3i position, int delay, ChunkManager world, bool defer = false, ChunkCoord coord = new())
        {
            BlockState state = GetBlockState(position, world);
            world.scheduledTickManager.Schedule(position, state, delay, defer, coord);
        }

        //quick mod function only with powers of 2
        public static int ModPow2(int a, int b) { return (a & b - 1) + b & b - 1; }
    }
}