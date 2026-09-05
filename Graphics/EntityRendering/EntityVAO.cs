using OpenTK.Graphics.OpenGL4;

namespace OurCraft.Graphics.EntityRendering
{
    //see block vao for documentation, this is the same thing but for entities
    public class EntityVAO
    {
        private int ID = 0;
        public EntityVAO() { ID = 0; }

        //creates vao on gpu memory
        public void Create() => ID = GL.GenVertexArray();

        //deletes vao from gpu memory
        public void Delete()
        {
            if (ID != 0)
            {
                GL.DeleteVertexArray(ID);
                ID = 0;
            }
        }

        //link float attribute to vao
        public static void LinkAttrib(EntityMeshBuffer vbo, int layout, int numComponents, VertexAttribPointerType type, bool normalize, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribPointer(layout, numComponents, type, normalize, stride, offset);
            GL.EnableVertexAttribArray(layout);
        }

        //link int/short/byte/uint/(etc) attribute to vao
        public static void LinkAttribInt(EntityMeshBuffer vbo, int layout, int numComponents, VertexAttribIntegerType type, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribIPointer(layout, numComponents, type, stride, offset);
            GL.EnableVertexAttribArray(layout);
        }

        //sets as active vao in openGL context
        public void Bind() => GL.BindVertexArray(ID);

        //unbinds vao from openGL context
        public static void Unbind() => GL.BindVertexArray(0);
    }
}