using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.ChunkRendering
{
    //holds the draw commands and position buffer for a global chunk renderer
    public class IndirectBuffer
    {
        //gl objects
        private readonly int buffer;
        private readonly int positionBuffer;

        //command data
        private List<DrawElementsIndirectCommand> commands = new();
        public int CommandCount { get { return commands.Count; } }

        //creates gl data
        public IndirectBuffer()
        {
            buffer = GL.GenBuffer();
            positionBuffer = GL.GenBuffer();
        }

        //uploads draw commands and position data
        public void Upload(List<DrawElementsIndirectCommand> cmds, List<Vector4> positions)
        {
            commands = cmds;
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
            GL.BufferData(BufferTarget.DrawIndirectBuffer, cmds.Count * Marshal.SizeOf<DrawElementsIndirectCommand>(), cmds.ToArray(), BufferUsageHint.DynamicDraw);

            GL.BindBuffer(BufferTarget.ShaderStorageBuffer, positionBuffer);
            GL.BufferData(BufferTarget.ShaderStorageBuffer, positions.Count * Marshal.SizeOf<Vector4>(), positions.ToArray(), BufferUsageHint.StaticDraw);

            //bind to binding point 0
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, 1, positionBuffer);
            GL.BindBuffer(BufferTarget.ShaderStorageBuffer, 0);
        }

        //sets as the active draw indirect buffer
        public void Bind()
        {
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
        }
    }
}
