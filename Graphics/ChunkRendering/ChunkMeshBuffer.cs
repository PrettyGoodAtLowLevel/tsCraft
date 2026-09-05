using OpenTK.Graphics.OpenGL4;
using OurCraft.Graphics.GpuObjects;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.ChunkRendering
{
    //contains a big vbo and allocator for multi draw indirect chunk drawing
    public sealed class ChunkMeshBuffer : IDisposable
    {
        private readonly int vbo;
        private readonly int vertexSize;
        private readonly int capacityVertices;
        private readonly GPUFreeListAllocator allocator;

        public int VBO => vbo;
        public int CapacityVertices => capacityVertices;
        public long CapacityBytes => (long)capacityVertices * vertexSize;
        public long AllocatedBytes => allocator.AllocatedVertices * vertexSize;
        public long AllocatedVertices => allocator.AllocatedVertices;
        public long FreeBytes => allocator.FreeVertices * vertexSize;
        public long FreeVertices => allocator.FreeVertices;
        public int LargestFreeBlock => allocator.GetLargestFreeBlock();

        //creates a new global vertex buffer
        public ChunkMeshBuffer(long maxBytes)
        {
            vertexSize = Marshal.SizeOf<BlockVertex>();

            if (maxBytes <= 0) throw new ArgumentOutOfRangeException(nameof(maxBytes));
            if (maxBytes > 1_900_000_000)
            {
                throw new ArgumentException("Global mesh buffer is intentionally limited " + "to less than 2 GB.");
            }

            capacityVertices = checked((int)(maxBytes / vertexSize));
            if (capacityVertices <= 0) throw new ArgumentException("Maximum buffer is smaller than one vertex.");

            allocator = new GPUFreeListAllocator(capacityVertices);
            vbo = GL.GenBuffer();

            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);
            GL.BufferData(BufferTarget.ArrayBuffer, (nint)capacityVertices * vertexSize, IntPtr.Zero, BufferUsageHint.DynamicDraw);
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        //allocate + upload
        public bool TryUpload(List<BlockVertex> vertices, out GPUMeshHandle handle)
        {
            handle = default;

            if (vertices == null || vertices.Count == 0) return false;

            if (!allocator.TryAllocate(vertices.Count, out handle))
            {
                Console.WriteLine($"GPU FULL? Request={vertices.Count:N0} | " + $"Allocated={allocator.AllocatedVertices:N0} | " + $"Free={allocator.FreeVertices:N0} | " + $"Largest={allocator.GetLargestFreeBlock():N0} | " + $"Blocks={allocator.FreeBlockCount}");
                return false;
            }

            try
            {
                Upload(handle, vertices);
                return true;
            }
            catch
            {
                //if OpenGL upload fails, return the allocation
                allocator.Free(handle);
                handle.Invalidate();
                throw;
            }
        }

        //upload into already allocated region
        public void Upload(GPUMeshHandle handle, List<BlockVertex> vertices)
        {
            if (!handle.Valid) throw new ArgumentException("Invalid GPU handle.");
            if (vertices.Count > handle.VertexCount)
            {
                Console.WriteLine("Vertex count: " + vertices.Count);
                Console.WriteLine("Handle Vertex Count: " + handle.VertexCount);
                throw new ArgumentException("Mesh does not fit inside GPU allocation.");
            }
            if (vertices.Count == 0) return;
            GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

            nint byteOffset = (nint)handle.VertexOffset * vertexSize;
            nint byteSize = (nint)vertices.Count * vertexSize;

            GL.BufferSubData(BufferTarget.ArrayBuffer, byteOffset, byteSize, vertices.ToArray());
            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        //free
        public void Free(ref GPUMeshHandle handle)
        {
            if (!handle.Valid) return;
            allocator.Free(handle);
            handle.Invalidate();
        }

        //replace existing mesh
        public bool TryReplace(ref GPUMeshHandle oldHandle, List<BlockVertex> newVertices)
        {
            if (newVertices == null || newVertices.Count == 0)
            {
                Free(ref oldHandle);
                return false;
            }

            //case 1: new mesh fits into old allocation
            if (oldHandle.Valid && newVertices.Count <= oldHandle.VertexCount)
            {
                GPUMeshHandle newHandle = new GPUMeshHandle(oldHandle.VertexOffset, newVertices.Count);
                Upload(newHandle, newVertices);

                //return the unused tail to the allocator.
                int unused =oldHandle.VertexCount - newVertices.Count;

                if (unused > 0)
                {
                    GPUMeshHandle tail = new GPUMeshHandle(oldHandle.VertexOffset + newVertices.Count, unused);
                    allocator.Free(tail);
                }

                oldHandle = newHandle;
                return true;
            }

            //case 2: need a larger allocation
            //allocate first then free old mesh
            if (!allocator.TryAllocate(newVertices.Count, out GPUMeshHandle replacement))
            {
                return false;
            }

            try
            {
                Upload(replacement, newVertices);
            }
            catch
            {
                allocator.Free(replacement);
                throw;
            }

            //only destroy old allocation AFTER the new one has successfully uploaded
            Free(ref oldHandle);
            oldHandle = replacement;

            return true;
        }

        //returns true if the buffer has enough free space to fit the requested vertex count
        public bool CanFit(int vertexCount) => allocator.CanAllocate(vertexCount);

        //returns the number of allocated vertices in the buffer
        public long GetAllocatedVertices() => allocator.AllocatedVertices;

        //returns the number of free vertices in the buffer
        public long GetFreeVertices() => allocator.FreeVertices;

        //returns the largest free block in vertices
        public int GetFreeBlockCount() => allocator.FreeBlockCount;

        //validates the allocator's internal state
        public void ValidateAllocator() => allocator.Validate();

        //binds the buffer for rendering
        public void Bind() => GL.BindBuffer(BufferTarget.ArrayBuffer, vbo);

        //deletes the gpu buffer
        public void Dispose() {if (vbo != 0) GL.DeleteBuffer(vbo);}     
    }
}