using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OurCraft.Graphics.ChunkRendering;
using OurCraft.Graphics.GLObjects;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.EntityRendering
{
    //handles uploading entity transforms to gpu
    public class EntityIndirectBuffer
    {
        //gl objects
        private readonly int buffer;
        private readonly int transformBuffer;

        //command data
        private DrawElementsIndirectCommand[] commands = [];
        public int CommandCount { get { return commands.Length; } }

        //creates gl data
        public EntityIndirectBuffer()
        {
            buffer = GL.GenBuffer();
            transformBuffer = GL.GenBuffer();
        }

        //uploads draw commands and position data
        public void Upload(DrawElementsIndirectCommand[] cmds, Matrix4[] transforms)
        {
            commands = cmds;
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
            GL.BufferData(BufferTarget.DrawIndirectBuffer, cmds.Length * Marshal.SizeOf<DrawElementsIndirectCommand>(), cmds, BufferUsageHint.DynamicDraw);

            GL.BindBuffer(BufferTarget.ShaderStorageBuffer, transformBuffer);
            GL.BufferData(BufferTarget.ShaderStorageBuffer, transforms.Length * Marshal.SizeOf<Matrix4>(), transforms, BufferUsageHint.StaticDraw);

            //bind to binding point 0
            GL.BindBufferBase(BufferRangeTarget.ShaderStorageBuffer, SSBOData.EntityTransformSSBO, transformBuffer);
            GL.BindBuffer(BufferTarget.ShaderStorageBuffer, 0);
        }

        //sets as the active draw indirect buffer
        public void Bind()
        {
            GL.BindBuffer(BufferTarget.DrawIndirectBuffer, buffer);
        }
    }
}
