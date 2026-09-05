using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.DebugRendering
{
    //tightly packed vertex that only holds position and color data for debug rendering
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct DebugVertex
    {
        public DebugVertex(Vector3 position, Vector3 color)
        {
            this.position = position; 
            this.color = color;
        }

        public Vector3 position;
        public Vector3 color;

        //returns the size of the struct in bytes, used for vbo buffer data
        public static int GetSize()
        {
            return Marshal.SizeOf<DebugVertex>();
        }
    }

    //allows for a vbo to be used with debug vertices, see default vbo for documentation
    public class DebugVBO
    {
        public int ID { get; private set; }

        public DebugVBO() { ID = 0; }

        //creates a new vbo, binds it to the array buffer target, and sets the ID
        public void Create()
        {
            ID = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
        }

        //deletes the vbo if it exists, and sets the ID to 0
        public void Delete()
        {
            if (ID == 0) return;
            GL.DeleteBuffer(ID);
            ID = 0;
        }

        //uploads the given debug vertex data to gpu memory
        public void BufferData(DebugVertex[] data)
        {
            int sizeInBytes = Marshal.SizeOf<DebugVertex>() * data.Length;

            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
            GL.BufferData(BufferTarget.ArrayBuffer, sizeInBytes, data, BufferUsageHint.StaticDraw);
        }

        //binds the vbo to the openGL context
        public void Bind() => GL.BindBuffer(BufferTarget.ArrayBuffer, ID);

        //unbinds the currently bound vbo from openGL context
        public void Unbind() => GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }
}