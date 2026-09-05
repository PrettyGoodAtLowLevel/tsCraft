using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.SkyRendering
{
    //holds vertex data for the skybox, and uploads it to the gpu
    public class SkyVBO
    {
        public int ID { get; private set; }

        public SkyVBO() { ID = 0; }

        //uploads vertex data
        public void Create()
        {
            ID = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
        }

        //deletes the vbo from the gpu
        public void Delete()
        {
            if (ID != 0)
            {
                GL.DeleteBuffer(ID);
                ID = 0;
            }
        }

        //uploads vertex data to the gpu
        public void BufferData(Vector3[] data)
        {
            int sizeInBytes = Marshal.SizeOf<Vector3>() * data.Length;

            GL.BindBuffer(BufferTarget.ArrayBuffer, ID);
            GL.BufferData(BufferTarget.ArrayBuffer, sizeInBytes, data, BufferUsageHint.StaticDraw);
        }

        //binds the vbo for buffering data
        public void Bind() => GL.BindBuffer(BufferTarget.ArrayBuffer, ID);

        //unbinds the vbo from global openGL state
        public void Unbind() => GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
    }
}