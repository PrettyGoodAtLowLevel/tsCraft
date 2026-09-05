using OpenTK.Graphics.OpenGL4;
using OurCraft.Graphics.GpuObjects;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.UiRendering
{
    //does all the ui rendering and uploading ui meshes to gpu
    public class UiRenderer
    {
        //gl objects
        private readonly UiVAO vao;
        public readonly UiMeshBuffer vertices;
        private readonly GlobalQuadEBO indices;
        private readonly UiIndirectBuffer indirect;

        //creates gl objects and sets up attributes
        public UiRenderer(int maxBytes)
        {
            vao = new UiVAO();
            vao.Create();
            vao.Bind();

            vertices = new UiMeshBuffer(maxBytes);
            indices = new GlobalQuadEBO(10);

            SetupAttributes();
            indirect = new UiIndirectBuffer();
            UiVAO.Unbind();
        }

        //tells vertex buffer how to process vertex data and binds index data
        public void SetupAttributes()
        {
            vao.Bind();
            vertices.Bind();
            indices.Bind();

            int stride = Marshal.SizeOf<UiVertex>();
            IntPtr posOffset = Marshal.OffsetOf<UiVertex>(nameof(UiVertex.screenPosition));
            IntPtr texCoordOffset = Marshal.OffsetOf<UiVertex>(nameof(UiVertex.texCoords));
            IntPtr texIDOffset = Marshal.OffsetOf<UiVertex>(nameof(UiVertex.texID));

            UiVAO.LinkAttrib(vertices, 0, 3, VertexAttribPointerType.Float, false, stride, posOffset);
            UiVAO.LinkAttrib(vertices, 1, 2, VertexAttribPointerType.Float, false, stride, texCoordOffset);
            UiVAO.LinkAttribInt(vertices, 2, 1, VertexAttribIntegerType.Int, stride, texIDOffset);

            UiVAO.Unbind();
        }

        //adds a new subchunkmesh to the global vertex buffer and global chunk render
        public bool UploadUiQuad(UiMesh quad, out GPUMeshHandle handle)
        {
            return vertices.TryUpload(quad.vertices, out handle);
        }

        //frees the gpu memory of a subchunk mesh
        public void Free(ref GPUMeshHandle handle)
        {
            vertices.Free(ref handle);
        }

        //creates a draw command list and position buffer list for drawing all visible chunks of a certain render type
        //needs slight rework
        public void BuildDrawList(IEnumerable<UiMesh> uiQuads, int uiQuadCount)
        {
            DrawElementsIndirectCommand[] cmds = new DrawElementsIndirectCommand[uiQuadCount];
            uint instance = 0;

            foreach (var quad in uiQuads)
            {
                var gpuMesh = quad.handle;
                if (!quad.HasVertexData()) continue;

                uint quads = (uint)(gpuMesh.VertexCount / 4);
                cmds[instance] = new DrawElementsIndirectCommand(quads * 6, gpuMesh.VertexOffset, instance);
                instance++;
            }
            indirect.Upload(cmds);
        }

        //draws all chunks in one big "multi draw indirect" call
        public void Draw()
        {
            vao.Bind();
            indirect.Bind();
            GL.MultiDrawElementsIndirect(PrimitiveType.Triangles, DrawElementsType.UnsignedInt, IntPtr.Zero, indirect.CommandCount, Marshal.SizeOf<DrawElementsIndirectCommand>());
            UiVAO.Unbind();
        }
    }
}