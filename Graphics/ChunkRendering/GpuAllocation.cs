namespace OurCraft.Graphics.ChunkRendering
{
    //serves as a simple free block gpu memory allocator for a global vertex buffer
    public sealed class GPUFreeListAllocator
    {
        private readonly List<GPUFreeBlock> freeBlocks = new();
        private readonly int capacityVertices;

        //number of vertices currently allocated.
        private long allocatedVertices;

        //highest vertex ever handed out at the end of the buffer.
        private int highWaterMark;

        public int CapacityVertices => capacityVertices;
        public long AllocatedVertices => allocatedVertices;
        public int HighWaterMark => highWaterMark;
        public long FreeVertices => (long)capacityVertices - allocatedVertices;
        public int FreeBlockCount => freeBlocks.Count;

        //creates a free block as big as capacity for all vertex memory
        public GPUFreeListAllocator(int capacityVertices)
        {
            if (capacityVertices <= 0) throw new ArgumentOutOfRangeException(nameof(capacityVertices));
            this.capacityVertices = capacityVertices;

            //initially the entire VBO is one free block.
            freeBlocks.Add(new GPUFreeBlock(0, capacityVertices));
        }

        //allocation
        public bool TryAllocate(int vertexCount, out GPUMeshHandle handle)
        {
            handle = default;
            if (vertexCount <= 0) return false;

            //first try to reuse a hole.
            for (int i = 0; i < freeBlocks.Count; i++)
            {
                GPUFreeBlock block = freeBlocks[i];
                if (block.VertexCount < vertexCount) continue;

                int offset = block.VertexOffset;

                if (block.VertexCount == vertexCount)
                {
                    //perfect fit.
                    freeBlocks.RemoveAt(i);
                }
                else
                {
                    //consume the beginning of the block.
                    freeBlocks[i] = new GPUFreeBlock(block.VertexOffset + vertexCount, block.VertexCount - vertexCount);
                }

                allocatedVertices += vertexCount;
                handle = new GPUMeshHandle(offset, vertexCount);
                return true;
            }

            return false;
        }

        //allocation with preferred location
        public bool TryAllocateAt(int preferredOffset, int vertexCount, out GPUMeshHandle handle)
        {
            handle = default;
            if (vertexCount <= 0) return false;

            if (preferredOffset < 0 || preferredOffset + vertexCount > capacityVertices)
            {
                return false;
            }

            for (int i = 0; i < freeBlocks.Count; i++)
            {
                GPUFreeBlock block = freeBlocks[i];
                int requestedEnd = preferredOffset + vertexCount;

                if (preferredOffset < block.VertexOffset) continue;
                if (requestedEnd > block.End) continue;

                //requested range is inside this free block.

                int beforeCount = preferredOffset - block.VertexOffset;

                int afterCount = block.End - requestedEnd;

                if (beforeCount > 0 && afterCount > 0)
                {
                    //split into two blocks.
                    freeBlocks[i] = new GPUFreeBlock(block.VertexOffset, beforeCount);

                    freeBlocks.Insert(i + 1, new GPUFreeBlock(requestedEnd, afterCount));
                }
                else if (beforeCount > 0)
                {
                    freeBlocks[i] = new GPUFreeBlock(block.VertexOffset, beforeCount);
                }
                else if (afterCount > 0)
                {
                    freeBlocks[i] = new GPUFreeBlock(requestedEnd, afterCount);
                }
                else
                {
                    freeBlocks.RemoveAt(i);
                }

                allocatedVertices += vertexCount;
                handle = new GPUMeshHandle(preferredOffset, vertexCount);

                return true;
            }

            return false;
        }

        //free memory
        public void Free(GPUMeshHandle handle)
        {
            if (!handle.Valid) return;
            if (handle.VertexCount <= 0) return;
            if (handle.VertexOffset < 0 || handle.VertexOffset + handle.VertexCount > capacityVertices)
            {
                throw new ArgumentException("Attempted to free an invalid GPU mesh handle.");
            }

            GPUFreeBlock block = new GPUFreeBlock(handle.VertexOffset, handle.VertexCount);
            InsertAndMerge(block);

            allocatedVertices -= handle.VertexCount;
            if (allocatedVertices < 0) throw new InvalidOperationException("GPU allocator accounting became negative.");
        }

        //insert free block
        private void InsertAndMerge(GPUFreeBlock newBlock)
        {
            int index = FindInsertionIndex(newBlock.VertexOffset);

            freeBlocks.Insert(index, newBlock);

            //merge with previous block.
            if (index > 0)
            {
                GPUFreeBlock previous = freeBlocks[index - 1];
                GPUFreeBlock current = freeBlocks[index];

                if (previous.End == current.VertexOffset)
                {
                    newBlock = new GPUFreeBlock(previous.VertexOffset, previous.VertexCount + current.VertexCount);
                    freeBlocks[index - 1] = newBlock;
                    freeBlocks.RemoveAt(index);

                    index--;
                }
            }

            //merge with next block.
            if (index < freeBlocks.Count - 1)
            {
                GPUFreeBlock current = freeBlocks[index];
                GPUFreeBlock next = freeBlocks[index + 1];

                if (current.End == next.VertexOffset)
                {
                    newBlock = new GPUFreeBlock(current.VertexOffset, current.VertexCount + next.VertexCount);
                    freeBlocks[index] = newBlock;
                    freeBlocks.RemoveAt(index + 1);
                }
            }
        }

        //finds the correct location to insert memory into
        private int FindInsertionIndex(int offset)
        {
            int low = 0;
            int high = freeBlocks.Count;

            while (low < high)
            {
                int mid = low + ((high - low) / 2);
                if (freeBlocks[mid].VertexOffset < offset) low = mid + 1;
                else high = mid;
            }

            return low;
        }

        //finding/filling holes
        public bool CanAllocate(int vertexCount)
        {
            if (vertexCount <= 0) return false;
            foreach (GPUFreeBlock block in freeBlocks)
            {
                if (block.VertexCount >= vertexCount) return true;
            }

            return false;
        }

        //gets the largest block of memory that can be used for vertex data
        public int GetLargestFreeBlock()
        {
            int largest = 0;

            foreach (GPUFreeBlock block in freeBlocks)
            {
                if (block.VertexCount > largest) largest = block.VertexCount;
            }

            return largest;
        }

        //tries to fill and empty block of memory
        public bool TryFillHole(int vertexCount, out GPUMeshHandle handle)
        {
            return TryAllocate(vertexCount, out handle);
        }

        //useful for diagnostics.
        public IReadOnlyList<GPUFreeBlock> GetFreeBlocks()
        {
            return freeBlocks;
        }

        //clears all data
        public void Clear()
        {
            freeBlocks.Clear();
            freeBlocks.Add(new GPUFreeBlock(0, capacityVertices));

            allocatedVertices = 0;
            highWaterMark = 0;
        }

        //ensures there is no vram memory leak, or goes above certain threshold
        public void Validate()
        {
            long free = 0;
            int previousEnd = 0;

            foreach (GPUFreeBlock block in freeBlocks)
            {
                if (block.VertexCount <= 0) throw new InvalidOperationException("Allocator contains an empty block.");
                if (block.VertexOffset < previousEnd) throw new InvalidOperationException("Allocator free blocks overlap.");

                free += block.VertexCount;
                previousEnd = block.End;
            }

            long expected = (long)capacityVertices - allocatedVertices;
            if (free != expected)
            {
                throw new InvalidOperationException($"Allocator corruption. " + $"Free={free}, expected={expected}");
            }
        }
    }
}
