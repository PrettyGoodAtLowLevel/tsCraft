using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Runtime.InteropServices;
using OurCraft.Graphics.GpuObjects;
using OurCraft.Physics.PhysicsData;

namespace OurCraft.Graphics.DebugRendering
{
    //represents a line mesh, used for debugging things like raycasts
    public class LineMesh
    {
        public EBO ebo = new();
        public DebugVBO vbo = new();
        public DebugVAO vao = new();
        int indexCount = 0;

        //uploads an aabb to openGL
        public void SetUpMesh(Vector3 to, Vector3 from, Vector3 color)
        {
            List<DebugVertex> vertices = SetUpVertices(to, from, color);
            List<uint> indices = SetupIndices(vertices.Count);

            vao.Delete();
            vbo.Delete();
            ebo.Delete();

            vao.Create();
            vao.Bind();

            vbo.Create();
            vbo.BufferData(vertices.ToArray());
            ebo.Create();
            ebo.BufferData(indices.ToArray());

            int stride = DebugVertex.GetSize();
            IntPtr posOffset = Marshal.OffsetOf<DebugVertex>(nameof(DebugVertex.position));
            IntPtr colOffset = Marshal.OffsetOf<DebugVertex>(nameof(DebugVertex.color));

            vao.LinkAttrib(vbo, 0, 3, VertexAttribPointerType.Float, false, stride, posOffset);
            vao.LinkAttrib(vbo, 1, 3, VertexAttribPointerType.Float, false, stride, colOffset);

            vao.Unbind();
            vbo.Unbind();
            ebo.Unbind();

            indexCount = indices.Count;
        }

        //build the indices for the aabb render
        public static List<uint> SetupIndices(int vertexCount)
        {
            int lineCount = vertexCount / 2;
            List<uint> indices = new(lineCount * 2);

            for (int i = 0; i < lineCount; i++)
            {
                int vi = i * 2;

                indices.Add((uint)vi);
                indices.Add((uint)(vi + 1));
            }
            return indices;
        }

        //sets up the vertices for the aabb render
        public static List<DebugVertex> SetUpVertices(Vector3 to, Vector3 from, Vector3 color)
        {
            return [new DebugVertex(from, color), new DebugVertex(to, color)];
        }

        //draw, shader must be active
        public void Draw(Shader shader, Transform transform, Vector3d camPos)
        {
            //create & set uniform model matrix for vshader
            Matrix4 model =
            Matrix4.CreateScale(transform.WorldScale) *
            Matrix4.CreateFromQuaternion(transform.WorldRotation) *
            Matrix4.CreateTranslation((Vector3)(transform.WorldPosition - camPos));
            shader.SetMatrix4("model", ref model);

            vao.Bind();
            GL.DrawElements(PrimitiveType.Lines, indexCount, DrawElementsType.UnsignedInt, IntPtr.Zero);
            vao.Unbind();
        }
    }
}