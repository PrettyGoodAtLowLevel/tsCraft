using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Graphics.GpuObjects;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.ChunkRendering
{
    //holds the draw commands and position buffer for a global chunk renderer
    public class BlockIndirectBuffer
    {
        //gl objects
        private readonly int buffer;
        private readonly int positionBuffer;

        //command data
        private DrawElementsIndirectCommand[] commands = [];
        public int CommandCount { get { return commands.Length; } }

        //creates gl data
        public BlockIndirectBuffer()
        {
            buffer = GL.GenBuffer();
            positionBuffer = GL.GenBuffer();
        }

        //uploads draw commands and position data
        public void Upload(DrawElementsIndirectCommand[] cmds, Vector4[] positions)
        {
            commands = cmds;
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
            GL.BufferData(BufferTarget.DrawIndirectBuffer, cmds.Length * Marshal.SizeOf<DrawElementsIndirectCommand>(), cmds, BufferUsageHint.DynamicDraw);

            GL.BindBuffer(BufferTarget.ShaderStorageBuffer, positionBuffer);
            GL.BufferData(BufferTarget.ShaderStorageBuffer, positions.Length * Marshal.SizeOf<Vector4>(), positions, BufferUsageHint.StaticDraw);

            //bind to binding point 0
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, SSBOData.BlockPositionSSBO, positionBuffer);
            GL.BindBuffer(BufferTarget.ShaderStorageBuffer, 0);
        }

        //sets as the active draw indirect buffer
        public void Bind()
        {
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
        }
    }
}
