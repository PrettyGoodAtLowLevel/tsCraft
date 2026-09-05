using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Entities.Components.Rendering;
using OurCraft.Graphics.GpuObjects;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.EntityRendering
{
    //global entity mesh renderer
    public class EntityRenderer
    {
        //gl objects
        private readonly EntityVAO vao;
        public readonly EntityMeshBuffer vertices;
        private readonly GlobalQuadEBO indices;
        private readonly EntityIndirectBuffer indirect;

        //creates gl objects and sets up attributes
        public EntityRenderer(int maxBytes)
        {
            vao = new EntityVAO();
            vao.Create();
            vao.Bind();

            vertices = new EntityMeshBuffer(maxBytes);
            indices = new GlobalQuadEBO(1000);

            SetupAttributes();
            indirect = new EntityIndirectBuffer();
            EntityVAO.Unbind();
        }

        //tells vertex buffer how to process vertex data and binds index data
        public void SetupAttributes()
        {
            vao.Bind();
            vertices.Bind();
            indices.Bind();

            int stride = Marshal.SizeOf<EntityVertex>();
            IntPtr posOffset = Marshal.OffsetOf<EntityVertex>(nameof(EntityVertex.position));
            IntPtr texCoordOffset = Marshal.OffsetOf<EntityVertex>(nameof(EntityVertex.uv));
            IntPtr texIDOffset = Marshal.OffsetOf<EntityVertex>(nameof(EntityVertex.textureID));

            EntityVAO.LinkAttrib(vertices, 0, 3, VertexAttribPointerType.Float, false, stride, posOffset);
            EntityVAO.LinkAttrib(vertices, 1, 2, VertexAttribPointerType.Float, false, stride, texCoordOffset);
            EntityVAO.LinkAttribInt(vertices, 2, 1, VertexAttribIntegerType.Int, stride, texIDOffset);

            EntityVAO.Unbind();
        }

        //adds a new subchunkmesh to the global vertex buffer and global chunk render
        public bool UploadEntityMesh(EntityMesh part, out GPUMeshHandle handle)
        {
            return vertices.TryUpload(part.vertices, out handle);
        }

        //frees the gpu memory of a subchunk mesh
        public void Free(ref GPUMeshHandle handle)
        {
            vertices.Free(ref handle);
        }

        //creates a draw command list and position buffer list for drawing all visible chunks of a certain render type
        //needs slight rework
        public void BuildDrawList(IEnumerable<EntityRender> visible, int partCount, Vector3d cameraPosition)
        {
            DrawElementsIndirectCommand[] cmds = new DrawElementsIndirectCommand[partCount];
            Matrix4[] positions = new Matrix4[partCount];
            uint instance = 0;

            foreach (var ent in visible)
            {
                foreach(var part in ent.model.meshes)
                {
                    var gpuMesh = part.handle;
                    if (!part.mesh.HasVertexData()) continue;

                    //calculate relative position while still in double precision
                    //create & set uniform model matrix for vshader
                    Matrix4 scale = Matrix4.CreateScale(part.transform.WorldScale);
                    Matrix4 rotation = Matrix4.CreateFromQuaternion(part.transform.WorldRotation);
                    Matrix4 position = Matrix4.CreateTranslation((Vector3)(part.transform.WorldPosition - cameraPosition));
                    Matrix4 model = scale * rotation * position;
                    positions[instance] = model;

                    uint quads = (uint)(gpuMesh.VertexCount / 4);
                    cmds[instance] = new DrawElementsIndirectCommand(quads * 6, gpuMesh.VertexOffset, instance);
                    instance++;

                }
                
            }
            indirect.Upload(cmds, positions);
        }

        //draws all chunks in one big "multi draw indirect" call
        public void Draw()
        {
            vao.Bind();
            indirect.Bind();
            GL.MultiDrawElementsIndirect(PrimitiveType.Triangles, DrawElementsType.UnsignedInt, IntPtr.Zero, indirect.CommandCount, Marshal.SizeOf<DrawElementsIndirectCommand>());
            EntityVAO.Unbind();
        }
    }
}