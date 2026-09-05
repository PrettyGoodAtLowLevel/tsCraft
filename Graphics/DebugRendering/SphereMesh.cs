using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Graphics.GpuObjects;
using OurCraft.Physics.PhysicsData;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.DebugRendering
{
    //debug sphere render
    public class SphereMesh
    {
        public EBO ebo = new();
        public DebugVBO vbo = new();
        public DebugVAO vao = new();
        int indexCount = 0;

        //uploads a sphere to openGL
        public void SetUpMesh(Vector3 center, float radius, Vector3 color)
        {
            List<DebugVertex> vertices = SetUpVertices(center, radius, color);
            List<uint> indices = SetupIndices();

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
        public static List<uint> SetupIndices()
        {
            const int longitudeSegments = 12;
            const int latitudeSegments = 6;

            List<uint> indices = new(longitudeSegments * latitudeSegments * 6);

            //there are latitudeSegments + 1 rings,
            //with longitudeSegments vertices per ring
            for (int y = 0; y < latitudeSegments; y++)
            {
                for (int x = 0; x < longitudeSegments; x++)
                {
                    int current = y * longitudeSegments + x;
                    int next = y * longitudeSegments + ((x + 1) % longitudeSegments);
                    int below = (y + 1) * longitudeSegments + x;
                    int belowNext = (y + 1) * longitudeSegments + ((x + 1) % longitudeSegments);

                    //first triangle
                    indices.Add((uint)current);
                    indices.Add((uint)below);
                    indices.Add((uint)next);

                    //second triangle
                    indices.Add((uint)next);
                    indices.Add((uint)below);
                    indices.Add((uint)belowNext);
                }
            }
            return indices;
        }

        //sets up the vertices for the aabb render
        public static List<DebugVertex> SetUpVertices(Vector3 center, float radius, Vector3 color)
        {
            const int longitudeSegments = 12;
            const int latitudeSegments = 6;
            List<DebugVertex> vertices = new((latitudeSegments + 1) * longitudeSegments);

            for (int y = 0; y <= latitudeSegments; y++)
            {
                //0 -> 1
                float v = y / (float)latitudeSegments;
                //-PI/2 -> PI/2
                float latitude = MathF.PI * (v - 0.5f);

                float cosLatitude = MathF.Cos(latitude);
                float sinLatitude = MathF.Sin(latitude);

                for (int x = 0; x < longitudeSegments; x++)
                {
                    float u = x / (float)longitudeSegments;
                    float longitude =  u * MathF.PI * 2.0f;

                    float cosLongitude = MathF.Cos(longitude);
                    float sinLongitude = MathF.Sin(longitude);

                    Vector3 position = new(center.X + radius * cosLatitude * cosLongitude,
                    center.Y + radius * sinLatitude, center.Z + radius * cosLatitude * sinLongitude);
                    vertices.Add(new DebugVertex(position, color));
                }
            }

            return vertices;
        }

        //draw, shader must be active
        public void Draw(Shader shader, Transform transform, Vector3d camPos)
        {
            //create & set uniform model matrix for vshader
            Matrix4 model =
            //skip scaling
            //skip rotation
            Matrix4.CreateTranslation((Vector3)(transform.WorldPosition - camPos)); //move to global space relative to camera

            shader.SetMatrix4("model", ref model);

            vao.Bind();
            GL.DrawElements(PrimitiveType.Triangles, indexCount, DrawElementsType.UnsignedInt, IntPtr.Zero);
            vao.Unbind();
        }
    }
}