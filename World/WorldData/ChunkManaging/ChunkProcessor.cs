using OurCraft.Utils;
using OurCraft.World.WorldGeneration;
using OurCraft.World.WorldUpdates;

namespace OurCraft.World.WorldData.ChunkManaging
{
    //contains helpers for starting new stages of chunk generation cycle
    public static class ChunkProcessor
    {
        //build voxel data for chunks on seperate threads
        public static void ProcessTerrainGenQueue(ChunkManager world)
        {
            if (!world.terrainGenerationQueue.TryDequeue(out ChunkCoord coord)) return;
            Chunk? chunk = world.GetChunk(coord);

            if (chunk == null || chunk.Deleted()) return;            
            if (chunk.Working()) return;
            chunk.terrainGenerating = true;
            world.AddChunkToRegion(chunk);

            world.chunkWorkerThread.Submit(() =>
            {
                using (Profiler.Scope("Terrain Gen")) ChunkGenerator.CreateTerrain(chunk);
                chunk.terrainGenerating = false;
                chunk.SetState(ChunkState.Terrain_Set);

                if (!ChunkDataHelper.ChunkOutOfRenderDistance(coord, world))
                    world.structurePlacementQueue.Enqueue(chunk.ChunkPos);
            });
        }

        //places the blocks of structure starts in a chunk
        public static void ProcessStructureQueue(ChunkManager world)
        {
            if (!world.structurePlacementQueue.TryDequeue(out ChunkCoord coord)) return;

            Chunk? chunk = world.GetChunk(coord);
            if (chunk == null || chunk.Deleted()) return;

            if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) return;
            if (!ChunkDataHelper.ChunkHasNeighbors(coord, world))
            {
                if (!ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world))
                    world.structurePlacementQueue.Enqueue(coord);
                return;
            }   
            
            if (chunk.Working()) return;            
            chunk.placingStructures = true;

            world.chunkWorkerThread.Submit(() =>
            {
                using (Profiler.Scope("Structure Gen")) ChunkGenerator.PlaceFeatures(chunk, world);
                chunk.initalizedLightMap = true;               

                chunk.placingStructures = false;
                chunk.SetState(ChunkState.Structures_Placed);
                world.lightPropagationQueue.Enqueue(chunk.ChunkPos);
            });
        }

        //lights chunks on a seperate thread
        public static void ProcessLightQueue(ChunkManager world)
        {
            if (!world.lightPropagationQueue.TryDequeue(out ChunkCoord coord)) return;

            Chunk? chunk = world.GetChunk(coord);
            if (chunk == null || chunk.Deleted()) return;
            if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) return;

            if (chunk.Working() || !chunk.HasAllBlocks() || !chunk.initalizedLightMap)
            {
                world.lightPropagationQueue.Enqueue(chunk.ChunkPos);
                return;
            }
            chunk.lighting = true;

            //light chunk, enqueue current for meshing, update neighbors
            world.lightingThread.Submit(() =>
            {
                using (Profiler.Scope("Lighting")) VoxelLightingEngine.LightChunk(chunk, world);
                chunk.ranLighting = true;
                
                chunk.lighting = false;
                chunk.SetState(ChunkState.Lit);

                ChunkLifeManager.UpdateNeighborChunks(coord, world);             
                world.meshGenerationQueue.Enqueue(chunk.ChunkPos);
            });
        }

        //generates mesh for chunks on seperate threads
        public static void ProcessMeshQueue(ChunkManager world)
        {
            if (!world.meshGenerationQueue.TryDequeue(out ChunkCoord coord)) return;

            Chunk? chunk = world.GetChunk(coord);
            if (chunk == null || chunk.Deleted()) return;
            if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) return;

            //check if chunk ready, then generate mesh data on seperate thread
            if (!chunk.IsLit()) return;    
            if (chunk.Working() || !ChunkDataHelper.ChunkHasNeighbors(coord, world))
            {
                world.meshGenerationQueue.Enqueue(chunk.ChunkPos);
                return;
            }
            chunk.meshing = true;

            Chunk? left, right, front, back, c1, c2, c3, c4;
            left = world.GetChunk(new ChunkCoord(coord.X - 1, coord.Z));
            right = world.GetChunk(new ChunkCoord(coord.X + 1, coord.Z));
            front = world.GetChunk(new ChunkCoord(coord.X, coord.Z + 1));
            back = world.GetChunk(new ChunkCoord(coord.X, coord.Z - 1));
            c1 = world.GetChunk(new ChunkCoord(coord.X - 1, coord.Z - 1));
            c2 = world.GetChunk(new ChunkCoord(coord.X + 1, coord.Z - 1));
            c3 = world.GetChunk(new ChunkCoord(coord.X - 1, coord.Z + 1));
            c4 = world.GetChunk(new ChunkCoord(coord.X + 1, coord.Z + 1));

            world.chunkWorkerThread.Submit(() =>
            {                
                using (Profiler.Scope("Mesh Gen")) ChunkBuilder.CreateChunkMesh(chunk, left, right, front, back, c1, c2, c3, c4);
                chunk.meshing = false;

                if (chunk.needsRemesh && !ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world) && !chunk.Deleted())
                {
                    chunk.needsRemesh = false;
                    world.meshGenerationQueue.Enqueue(chunk.ChunkPos);
                    return;
                }
                if (chunk.GetState() == ChunkState.Lit) chunk.SetState(ChunkState.Mesh_Built);
                world.gpuUploadQueue.Enqueue(chunk.ChunkPos);
            });
        }

        //tries to add dirty chunks back to the mesh queue
        public static void ProcessRemeshQueue(ChunkManager world)
        {
            if (!world.remeshGenerationQueue.TryDequeue(out ChunkCoord coord)) return;
            Chunk? chunk = world.GetChunk(coord);

            if (chunk == null || chunk.Deleted()) return;
            if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) return;

            if (world.meshGenerationQueue.Enqueue(coord)) chunk.hasBeenSentToRemesh = true;           
            else world.remeshGenerationQueue.Enqueue(chunk.ChunkPos);
        }

        //send mesh data to gpu on main thread
        public static void ProcessChunkUploadQueue(ChunkManager world)
        {
            if (!world.gpuUploadQueue.TryDequeue(out ChunkCoord coord)) return;
            Chunk? chunk = world.GetChunk(coord);

            if (chunk == null || chunk.Deleted()) return;
            if (ChunkDataHelper.ChunkOutOfRenderDistance(chunk.ChunkPos, world)) return;

            if (chunk.Working())
            {
                world.gpuUploadQueue.Enqueue(chunk.ChunkPos);
                return;
            }
            using (Profiler.Scope("GL Upload")) ChunkUploader.GLUploadChunk(chunk);
            chunk.SetState(ChunkState.Render_Ready);
            world.scheduledTickManager.OnChunkLoaded(world, coord);
        }

        //remeshes all dirty chunks on the next frame
        public static void ProcessModifiedChunks(ChunkManager world)
        {
            while (world.modificationQueue.Count > 0)
            {
                if (world.modificationQueue.TryDequeue(out ChunkCoord coord))
                {
                    Chunk? chunk = world.GetChunk(coord);
                    if (chunk != null)
                    {
                        ChunkLifeManager.RemeshChunk(chunk, world);
                    }
                }
            }
        }

        //random ticks all chunks close to player
        public static void ProcessRandomTick(ChunkManager world)
        {
            ChunkCoord playerChunk = world.GetPlayerChunk();

            for (int x = playerChunk.X - world.SimulationDistance; x <= playerChunk.X + world.SimulationDistance; x++)
            {
                for (int z = playerChunk.Z - world.SimulationDistance; z <= playerChunk.Z + world.SimulationDistance; z++)
                {
                    ChunkCoord coord = new(x, z);
                    Chunk? chunk = world.GetChunk(coord);

                    if (chunk == null || !ChunkDataHelper.ChunkRandomTickable(coord, world)) continue;
                    RandomBlockTick.TickChunk(world, chunk);
                }
            }
        }

        //very basic method to process scheduled ticks, can be improved later with a better system
        public static void ProcessScheduledTicks(ChunkManager world)
        {
            world.scheduledTickManager.Process(world);
        }
    }
}