using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.World.WorldData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.World.WorldUpdates
{
    //helper for processing scheduled block ticks, used for delayed block updates
    public sealed class ScheduledTicker
    {
        private readonly PriorityQueue<ScheduledBlockTick, long> tickQueue = new();
        private readonly Dictionary<ChunkCoord, List<ScheduledBlockTick>> deferredTicks = new();

        //earliest pending execution time for each block position.
        private readonly Dictionary<Vector3i, long> scheduledPositions = new();
        private long currentTick;

        public long CurrentTick => currentTick;
        public int Count => tickQueue.Count;

        //schedule tick
        public void Schedule(Vector3i position, BlockState block, int delay, bool defer = false, ChunkCoord coord = new())
        {
            long executeTick = currentTick + Math.Max(delay, 1);

            //if this block already has a tick scheduled sooner or at the same time, there is nothing else to enqueue
            if (scheduledPositions.TryGetValue(position, out long existingTick) && existingTick <= executeTick) return;
            
            //if replacing an existing later tick with an earlier tick, the old
            //queue entry remains in the priority queue, but its dictionary entry
            //will no longer match and the old entry will be ignored when reached
            scheduledPositions[position] = executeTick;
            ScheduledBlockTick tick = new(position, block, executeTick);

            if (defer) { DeferTick(coord, tick); return; }
            tickQueue.Enqueue(tick, executeTick);
        }

        //process
        public void Process(ChunkManager world)
        {
            while (tickQueue.TryPeek(out ScheduledBlockTick tick, out long executeTick))
            {
                if (executeTick > currentTick) break;
                tickQueue.Dequeue();

                //this is an obsolete queue entry, like a newer tick for the same block replaced it
                if (!scheduledPositions.TryGetValue(tick.Position, out long scheduledTick) || scheduledTick != tick.ExecuteTick) continue;
                
                //the tick is now being consumed
                scheduledPositions.Remove(tick.Position);
                ProcessTick(world, tick);
            }
        }

        //advance tick
        public void AdvanceTick() => currentTick++;
        
        //process one tick
        private void ProcessTick(ChunkManager world, ScheduledBlockTick tick)
        {
            ChunkCoord chunkCoord = ChunkManager.WorldToChunk(tick.Position);
            //chunk isnt loaded
            if (!ChunkDataHelper.ChunkRandomTickable(chunkCoord, world))
            {
                DeferTick(chunkCoord, tick);
                return;
            }

            BlockState state = WorldBlockData.GetBlockState(tick.Position, world);

            //block changed since the tick was scheduled
            if (state != tick.Block) return;
            state.ScheduledTick(tick.Position, world);
        }

        //defer tick update
        private void DeferTick(ChunkCoord chunkCoord, ScheduledBlockTick tick)
        {
            if (!deferredTicks.TryGetValue(chunkCoord, out var ticks))
            {
                ticks = new List<ScheduledBlockTick>();
                deferredTicks.Add(chunkCoord, ticks);
            }
            ticks.Add(tick);
        }

        //chunk loaded
        public void OnChunkLoaded(ChunkManager world, ChunkCoord chunkCoord)
        {
            if (!ChunkDataHelper.ChunkRandomTickable(chunkCoord, world)) return;
            if (!deferredTicks.Remove(chunkCoord, out var ticks)) return;

            foreach (ScheduledBlockTick tick in ticks)
            {
                //the block may have changed while the chunk was unloaded
                BlockState state = WorldBlockData.GetBlockState(tick.Position, world);
                if (state != tick.Block) continue;
                state.ScheduledTick(tick.Position, world);
            }
        }
    }
}