using System.Collections.Concurrent;

namespace OurCraft.World.WorldData.ChunkManaging
{
    //thread safe helper class for managing the queueing of chunks
    public sealed class ChunkWorkQueue
    {
        private readonly ConcurrentQueue<ChunkCoord> queue = new();
        private readonly ConcurrentDictionary<ChunkCoord, byte> queued = new();

        //tries to enqueue a chunk into the queue
        public bool Enqueue(ChunkCoord coord)
        {
            if (!queued.TryAdd(coord, value:0)) return false;

            queue.Enqueue(coord);
            return true;
        }

        //tries to remove a chunk from the queue
        public bool TryDequeue(out ChunkCoord coord)
        {
            if (!queue.TryDequeue(out coord)) return false;
            queued.TryRemove(coord, out _);
            return true;
        }

        public void Delete()
        {
            queue.Clear();
            queued.Clear();
        }

        //checks if a chunk is queued or not
        public bool IsQueued(ChunkCoord coord) => queued.ContainsKey(coord);

        //gets the total amount of queued chunks
        public int Count => queued.Count;
    }
}