using OpenTK.Graphics.OpenGL4;

namespace OurCraft.Graphics.ChunkRendering
{
    //refrences vertex data and memory layout of vertex data
    public class BlockVAO
    {
        private int ID = 0;
        public BlockVAO() { ID = 0; }

        //creates a new vao and stores its id
        public void Create() => ID = GL.GenVertexArray();

        //deletes the vao from gpu memory
        public void Delete()
        {
            if (ID != 0)
            {
                GL.DeleteVertexArray(ID);
                ID = 0;
            }
        }

        //links a float attribute to the vao
        public static void LinkAttrib(ChunkMeshBuffer vbo, int layout, int numComponents, VertexAttribPointerType type, bool normalize, int stride, nint offset)
        {
            vbo.Bind();           
            GL.VertexAttribPointer(layout, numComponents, type, normalize, stride, offset);
            GL.EnableVertexAttribArray(layout);
        }

        //links an integer attribute to the vao
        public static void LinkAttribInt(ChunkMeshBuffer vbo, int layout, int numComponents, VertexAttribIntegerType type, int stride, nint offset)
        {
            vbo.Bind();
            GL.VertexAttribIPointer(layout, numComponents, type, stride, offset);
            GL.EnableVertexAttribArray(layout);
        }

        //binds the vao to the current context
        public void Bind() => GL.BindVertexArray(ID);

        //unbinds the currently linked vao
        public void Unbind() => GL.BindVertexArray(0);
    }
}