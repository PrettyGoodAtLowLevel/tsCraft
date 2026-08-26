using OpenTK.Mathematics;
using OurCraft.Entities.Internal;
using OurCraft.Physics.PhysicsData;
using OurCraft.Utility;
using OurCraft.World.WorldUpdates;
using System.Collections.Concurrent;

namespace OurCraft.World.WorldData.ChunkManaging
{
    //manages chunk generation, block getting, and block modifiying
    public class ChunkManager
    {
        //all chunks
        public ConcurrentDictionary<ChunkCoord, Chunk> ChunkMap = new();
        public ConcurrentDictionary<RegionCoord, Region> RegionMap = new();

        //internal chunk data
        public readonly ChunkWorkQueue terrainGenerationQueue = new();
        public readonly ChunkWorkQueue structurePlacementQueue = new();
        public readonly ChunkWorkQueue lightPropagationQueue = new();

        //rendering queue
        public readonly ChunkWorkQueue meshGenerationQueue = new();
        public readonly ChunkWorkQueue gpuUploadQueue = new();

        //update queue
        public readonly ScheduledTicker scheduledTickManager = new();
        public readonly ChunkWorkQueue remeshGenerationQueue = new();
        public readonly ChunkWorkQueue modificationQueue = new();

        //world tracking
        public ThreadPoolSystem chunkWorkerThread;
        public ThreadPoolSystem lightingThread;
        public int RenderDistance { get; private set; } = 0;
        public int WorldDistance { get => RenderDistance + 1; }
        public int SimulationDistance { get; private set; } = 0;

        //chunk map data
        public int TotalRegions => RegionMap.Count;
        public int TotalChunks => ChunkMap.Count;
        public int TotalRenderableChunks => (int)Math.Pow((RenderDistance * 2 + 1), 2);
        public int TotalSimChunks => (int)Math.Pow((SimulationDistance * 2 + 1), 2);
        public int TotalBufferChunks => TotalChunks - TotalRenderableChunks;

        //player refrences
        ChunkCoord lastPlayerChunk;
        readonly Transform playerTracking = new();       

        //block updates
        private readonly double BlockUpdateTime = PhysicsConstants.BLOCK_TICK;
        private double chunkRandomTickTimer = 0.0f;
        public double chunkUploadTimer = 0.0f;

        //constructor that needs render dist, sim dist, and threads
        public ChunkManager(int renderDistance, int simDistance, ThreadPoolSystem chunkWorkerThread, ThreadPoolSystem lightingThread)
        { 
            Entity? playerEnt = EntityManager.GetEntity(EntityManager.PlayerEntityName);
            if (playerEnt != null) playerTracking = playerEnt.Transform;
            
            this.chunkWorkerThread = chunkWorkerThread;
            this.lightingThread = lightingThread;
            RenderDistance = renderDistance;
            SimulationDistance = simDistance;
            Generate();
        }

        //debugs information on the stats of chunks
        public void Debug()
        {
            Console.WriteLine("\n---World Debug---");
            Console.WriteLine("total tracked regions: " + TotalRegions);
            Console.WriteLine("total tracked chunks: " + TotalChunks);
            Console.WriteLine("total renderable chunks: " + TotalRenderableChunks);
            Console.WriteLine("total sim chunks: " + TotalSimChunks);
            Console.WriteLine("total buffer chunks: " + TotalBufferChunks);

            Console.WriteLine("\ngen queued chunks: " + terrainGenerationQueue.Count);
            Console.WriteLine("structure queued chunks: " + structurePlacementQueue.Count);
            Console.WriteLine("lighting queued chunks: " + lightPropagationQueue.Count);
            Console.WriteLine("remesh queued chunks: " + remeshGenerationQueue.Count);
            Console.WriteLine("mesh queued chunks: " + meshGenerationQueue.Count);
            Console.WriteLine("upload queued chunks: " + gpuUploadQueue.Count);
        }

        //spiral chunk generation starting from player
        public void Generate()
        {
            ChunkCoord playerChunk = GetPlayerChunk();
            ChunkLifeManager.GenerateChunk(playerChunk, this);

            int x = 0;
            int z = 0;

            int dx = 0;
            int dz = -1;

            int max = WorldDistance * 2 + 1;
            int maxI = max * max;

            for (int i = 0; i < maxI; i++)
            {
                if (Math.Abs(x) <= WorldDistance && Math.Abs(z) <= WorldDistance)
                {
                    ChunkCoord coord = new(playerChunk.X + x, playerChunk.Z + z);
                    ChunkLifeManager.GenerateChunk(coord, this);
                }

                //spiral turning logic
                if (x == z || x < 0 && x == -z || x > 0 && x == 1 - z)
                {
                    (dx, dz) = (-dz, dx);
                }

                x += dx;
                z += dz;
            }
        }

        //deletes all chunks out of world distance and unrenders all chunks out of view distance
        private void UnloadFarChunks()
        {
            foreach (var pair in ChunkMap)
            {
                //full deletion
                if (ChunkDataHelper.ChunkOutOfWorldDistance(pair.Key, this))
                {
                    if (pair.Value.Deleted()) continue;
                    ChunkLifeManager.DeleteChunk(pair.Key, this);
                }
                //mesh deletion
                else if (ChunkDataHelper.ChunkOutOfRenderDistance(pair.Key, this))
                {
                    if (pair.Value.Deleted()) continue;
                    ChunkLifeManager.DeleteChunkMesh(pair.Key, this);
                }
            }
        }

        //tries to get a new region
        public Region GetOrCreateRegion(RegionCoord coord)
        {
            return RegionMap.GetOrAdd(coord, static c => new Region(c));
        }

        //adds a chunk to a region
        public void AddChunkToRegion(Chunk chunk)
        {
            RegionCoord regionCoord = GetRegionCoord(chunk.ChunkPos);
            Region region = GetOrCreateRegion(regionCoord);
            region.TryAddChunk(chunk);
        }

        //tries to remove a chunk from a region
        public bool RemoveChunkFromRegion(Chunk chunk)
        {
            RegionCoord regionCoord = GetRegionCoord(chunk.ChunkPos);
            if (!RegionMap.TryGetValue(regionCoord, out Region? region)) return false;

            bool removed = region.regionChunks.TryRemove(chunk.ChunkPos, out _);
            if (removed && region.ChunkCount == 0) RegionMap.TryRemove(regionCoord, out _);
            
            return removed;
        }

        //load and unload chunks, and do multithreading stuff
        public void Update()
        {        
            ChunkCoord currentPlayerChunk = GetPlayerChunk();
            //moved between chunks
            if (currentPlayerChunk.X != lastPlayerChunk.X || currentPlayerChunk.Z != lastPlayerChunk.Z)
            {
                using (Profiler.Scope("World Update"))
                {
                    UnloadFarChunks();
                    Generate();
                }              
                lastPlayerChunk = currentPlayerChunk;               
            }

            //manage chunks
            ChunkProcessor.ProcessTerrainGenQueue(this);
            ChunkProcessor.ProcessStructureQueue(this);
            ChunkProcessor.ProcessLightQueue(this);

            ChunkProcessor.ProcessMeshQueue(this);
            ChunkProcessor.ProcessRemeshQueue(this);

            ChunkProcessor.ProcessChunkUploadQueue(this);
            ChunkProcessor.ProcessModifiedChunks(this);

            chunkRandomTickTimer += Time.DeltaTime;
            while(chunkRandomTickTimer >= BlockUpdateTime)
            {
                scheduledTickManager.AdvanceTick();

                ChunkProcessor.ProcessScheduledTicks(this);
                ChunkProcessor.ProcessRandomTick(this);

                chunkRandomTickTimer -= BlockUpdateTime;
            }
        }

        //safely fetch a chunk from chunk coordinates
        public Chunk? GetChunk(ChunkCoord coord)
        {
            if (ChunkMap.TryGetValue(coord, out Chunk? value)) return value;            
            return null;
        }

        //gets the chunk the player is in
        public ChunkCoord GetPlayerChunk()
        {
            int pX = (int)Math.Floor(playerTracking.WorldPosition.X);
            int pZ = (int)Math.Floor(playerTracking.WorldPosition.Z);

            //get chunk position from world position
            int chunkX = pX / WorldConstants.CHUNK_WIDTH;
            int chunkZ = pZ / WorldConstants.CHUNK_WIDTH;

            //handle negatives properly
            if (pX < 0) chunkX -= 1;
            if (pZ < 0) chunkZ -= 1;

            return new ChunkCoord(chunkX, chunkZ);
        }

        //gets the chunk from xz
        public static ChunkCoord WorldToChunk(Vector3i worldCoord)
        {
            int wX = worldCoord.X;
            int wZ = worldCoord.Z;

            //get chunk position from world position
            int chunkX = wX / WorldConstants.CHUNK_WIDTH;
            int chunkZ = wZ / WorldConstants.CHUNK_WIDTH;

            //handle negatives properly
            if (wX < 0) chunkX -= 1;
            if (wZ < 0) chunkZ -= 1;

            return new ChunkCoord(chunkX, chunkZ);
        }

        //converts chunk coord to region coord
        public static RegionCoord GetRegionCoord(ChunkCoord chunkCoord)
        {
            return new RegionCoord(FloorDiv(chunkCoord.X, Region.REGION_SIZE_IN_CHUNKS),
            FloorDiv(chunkCoord.Z, Region.REGION_SIZE_IN_CHUNKS));
        }

        //does c# floor division
        private static int FloorDiv(int value, int divisor)
        {
            int result = value / divisor;
            if (value < 0 && value % divisor != 0) result--;
            return result;
        }
    }
}  