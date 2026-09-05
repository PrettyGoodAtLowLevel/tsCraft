using OpenTK.Mathematics;
using System.Collections.Concurrent;

namespace OurCraft.World.WorldData
{
    //represents an 8x8 area of chunks in a world
    public class Region
    {
        public const int REGION_SIZE_IN_CHUNKS = 8;
        public const int REGION_SIZE_IN_BLOCKS = REGION_SIZE_IN_CHUNKS * Chunk.CHUNK_WIDTH;

        public ConcurrentDictionary<ChunkCoord, Chunk> regionChunks = [];
        public RegionCoord RegionPosition;
        public Vector3i WorldPosition
        { get => new Vector3i(RegionPosition.X * REGION_SIZE_IN_BLOCKS, 0, RegionPosition.Z * REGION_SIZE_IN_BLOCKS); }
        public Vector3i RegionMin { get => WorldPosition; }
        public Vector3i RegionMax
        { get => WorldPosition + new Vector3i(REGION_SIZE_IN_BLOCKS, Chunk.CHUNK_HEIGHT, REGION_SIZE_IN_BLOCKS); }
        public int ChunkCount => regionChunks.Count;

        //default constructor for a region, sets the region position
        public Region(RegionCoord coord)
        {
            RegionPosition = coord;
        }

        //adds a chunk to this region if it isn't already present
        public bool TryAddChunk(Chunk chunk)
        { 
            ChunkCoord coord = chunk.ChunkPos; 
            //fast O(1) duplicate check + insertion.
            return regionChunks.TryAdd(coord, chunk); 
        } 

        //checks whether this region already contains a chunk
        public bool ContainsChunk(ChunkCoord coord)
        { 
            return regionChunks.ContainsKey(coord);
        } 
        
        //gets a chunk from this region
        public Chunk? GetChunk(ChunkCoord coord)
        { 
            regionChunks.TryGetValue(coord, out Chunk? chunk);
            return chunk;
        }
    }
}