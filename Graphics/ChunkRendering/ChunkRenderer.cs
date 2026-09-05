using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Graphics.GpuObjects;
using OurCraft.World.WorldData;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.ChunkRendering
{
    //contains all data needed for an indirect global chunk renderer
    public class ChunkRenderer
    {
        //gl objects
        private readonly BlockVAO vao;
        public readonly ChunkMeshBuffer vertices;
        private readonly GlobalQuadEBO indices;
        private readonly BlockIndirectBuffer indirect;

        //creates gl objects and sets up attributes
        public ChunkRenderer(int maxBytes)
        {
            vao = new BlockVAO();
            vao.Create();
            vao.Bind();

            vertices = new ChunkMeshBuffer(maxBytes);
            indices = new GlobalQuadEBO(100000);

            SetupAttributes();
            indirect = new BlockIndirectBuffer();
            vao.Unbind();
        }

        //tells vertex buffer how to process vertex data and binds index data
        public void SetupAttributes()
        {
            vao.Bind();
            vertices.Bind();
            indices.Bind();

            int stride = BlockVertex.GetSize();
            IntPtr xPosOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.x));
            IntPtr yPosOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.y));
            IntPtr zPosOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.z));
            IntPtr uvOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.texUV));
            IntPtr lightingOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.lighting));
            IntPtr aoOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.ao));
            IntPtr flagsOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.flags));
            IntPtr texIDOffset = Marshal.OffsetOf<BlockVertex>(nameof(BlockVertex.texID));

            BlockVAO.LinkAttrib(vertices, 0, 1, VertexAttribPointerType.UnsignedShort, false, stride, xPosOffset);
            BlockVAO.LinkAttrib(vertices, 1, 1, VertexAttribPointerType.UnsignedShort, false, stride, yPosOffset);
            BlockVAO.LinkAttrib(vertices, 2, 1, VertexAttribPointerType.UnsignedShort, false, stride, zPosOffset);
            BlockVAO.LinkAttrib(vertices, 3, 2, VertexAttribPointerType.HalfFloat, false, stride, uvOffset);
            BlockVAO.LinkAttribInt(vertices, 4, 1, VertexAttribIntegerType.UnsignedShort, stride, lightingOffset);
            BlockVAO.LinkAttribInt(vertices, 5, 1, VertexAttribIntegerType.UnsignedByte, stride, aoOffset);
            BlockVAO.LinkAttribInt(vertices, 6, 1, VertexAttribIntegerType.UnsignedByte, stride, flagsOffset);
            BlockVAO.LinkAttribInt(vertices, 7, 1, VertexAttribIntegerType.UnsignedShort, stride, texIDOffset);

            vao.Unbind();
        }

        //adds a new subchunkmesh to the global vertex buffer and global chunk render
        public bool UploadSubChunk(SubChunkMesh sub, out GPUMeshHandle handle)
        {
            sub.UploadMesh();
            return vertices.TryUpload(sub.vertices, out handle);
        }

        //frees the gpu memory of a subchunk mesh
        public void Free(ref GPUMeshHandle handle)
        {
            vertices.Free(ref handle);
        }

        //creates a draw command list and position buffer list for drawing all visible chunks of a certain render type
        public void BuildDrawList(IEnumerable<SubChunk> visible, int count, bool opaque, Vector3d cameraPosition)
        {
            //preallocate size
            DrawElementsIndirectCommand[] cmds = new DrawElementsIndirectCommand[count];
            Vector4[] positions = new Vector4[count];
            uint instance = 0;

            foreach (var sub in visible)
            {
                var gpuMesh = opaque ? sub.SolidHandle : sub.TransparentHandle;
                var cpuMesh = opaque ? sub.SolidGeoGPU : sub.TransparentGeoGPU;

                if (!cpuMesh.HasVertexData()) continue;
                if (!gpuMesh.Valid) continue;

                //calculate relative position while still in double precision
                Vector3d relativePosition = sub.parent.ChunkMin - cameraPosition;
                positions[instance] = (new Vector4((float)relativePosition.X, (float)relativePosition.Y, (float)relativePosition.Z, 1.0f));

                uint quads = (uint)(gpuMesh.VertexCount / 4);
                cmds[instance] = new DrawElementsIndirectCommand(quads * 6, gpuMesh.VertexOffset, instance);
                instance++;
            }

            indirect.Upload(cmds, positions);
        }

        //draws all chunks in one big "multi draw indirect" call
        public void Draw()
        {
            vao.Bind();
            indirect.Bind();
            GL.MultiDrawElementsIndirect(PrimitiveType.Triangles, DrawElementsType.UnsignedInt, IntPtr.Zero, indirect.CommandCount, Marshal.SizeOf<DrawElementsIndirectCommand>());
            vao.Unbind();
        }
    }
}