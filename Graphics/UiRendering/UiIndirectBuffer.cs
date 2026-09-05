using OpenTK.Graphics.OpenGL4;
using OurCraft.Graphics.GpuObjects;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.UiRendering
{
    //holds the draw commands and position buffer for the global ui renderer
    public class UiIndirectBuffer
    {
        private readonly int buffer;

        //command data
        private DrawElementsIndirectCommand[] commands = [];
        public int CommandCount { get { return commands.Length; } }

        //creates gl data
        public UiIndirectBuffer()
        {
            buffer = GL.GenBuffer();
        }

        //uploads draw commands and position data
        public void Upload(DrawElementsIndirectCommand[] cmds)
        {
            commands = cmds;
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
            GL.BufferData(BufferTarget.DrawIndirectBuffer, cmds.Length * Marshal.SizeOf<DrawElementsIndirectCommand>(), cmds, BufferUsageHint.DynamicDraw);
        }

        //sets as the active draw indirect buffer
        public void Bind()
        {
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
        }
    }
}