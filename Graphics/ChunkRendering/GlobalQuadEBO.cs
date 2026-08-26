using OpenTK.Graphics.OpenGL4;

namespace OurCraft.Graphics.ChunkRendering
{
    //helper for storing shared block indices since all blocks use same index format
    //also can be used for entities since entities are made of quads and use the same index format as blocks
    public class GlobalQuadEBO
    {
        public int EBO { get; private set; }

        //creates all indices
        public GlobalQuadEBO(int maxQuads)
        {
            List<uint> indices = new(maxQuads * 6);

            for (uint quad = 0; quad < maxQuads; quad++)
            {
                uint v = quad * 4;

                indices.Add(v + 0);
                indices.Add(v + 1);
                indices.Add(v + 2);

                indices.Add(v + 2);
                indices.Add(v + 3);
                indices.Add(v + 0);
            }


            EBO = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, EBO);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Count * sizeof(uint), indices.ToArray(), BufferUsageHint.StaticDraw);
        }

        //sets current active ebo to this one
        public void Bind()
        {
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, EBO);
        }

        public void Unbind()
        {
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
        }
    }
}
