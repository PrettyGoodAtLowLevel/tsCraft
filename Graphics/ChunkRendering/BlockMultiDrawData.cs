using System.Runtime.InteropServices;

//contains data for helping draw chunks with one draw command
namespace OurCraft.Graphics.ChunkRendering
{
    //holds data regarding a gpu mesh
    public struct GPUMeshHandle
    {
        public int VertexOffset;
        public int VertexCount;
        public bool Valid; 
        public readonly int End => VertexOffset + VertexCount;

        //mesh able to be drawn by global vertex buffer
        public GPUMeshHandle(int offset, int count)
        {
            VertexOffset = offset;
            VertexCount = count;
            Valid = true;
        }      

        //mesh is no longer able to be drawn
        public void Invalidate()
        {
            VertexOffset = 0;
            VertexCount = 0;
            Valid = false;
        }

        public override readonly string ToString()
        {
            return Valid ? $"GPU[{VertexOffset}, {VertexCount}]" : "GPU[Invalid]";
        }
    }

    //represents a block of memory in a global vertex buffer
    public readonly struct GPUFreeBlock
    {
        public readonly int VertexOffset;
        public readonly int VertexCount; 
        public int End => VertexOffset + VertexCount;

        //creates new block of memory
        public GPUFreeBlock(int vertexOffset, int vertexCount)
        {
            VertexOffset = vertexOffset;
            VertexCount = vertexCount;
        }

        public override string ToString()
        {
            return $"[{VertexOffset} -> {End}) ({VertexCount} vertices)";
        }
    }

    //contains data for indirect chunk render command
    [StructLayout(LayoutKind.Sequential)]
    public struct DrawElementsIndirectCommand
    {
        public uint Count;
        public uint InstanceCount;
        public uint FirstIndex;
        public int BaseVertex;
        public uint BaseInstance;

        //creates new draw indirect object
        public DrawElementsIndirectCommand(uint count,  int baseVertex, uint baseInstance)
        {
            Count = count;
            InstanceCount = 1;

            //we start at the beginning of the EBO
            FirstIndex = 0;
            BaseVertex = baseVertex;
            BaseInstance = baseInstance;
        }
    }
}
