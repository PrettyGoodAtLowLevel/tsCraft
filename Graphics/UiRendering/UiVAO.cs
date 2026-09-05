using OpenTK.Graphics.OpenGL4;

namespace OurCraft.Graphics.UiRendering
{
    //ui vertex array object
    public class UiVAO
    {
        private int ID = 0;
        public UiVAO() { ID = 0; }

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

        //links a float attribute, float, vec2, vec3, vec4
        public static void LinkAttrib(UiMeshBuffer vbo, int layout, int numComponents, VertexAttribPointerType type, bool normalize, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribPointer(layout, numComponents, type, normalize, stride, offset);
            GL.EnableVertexAttribArray(layout);
        }

        //integer attribute, int, byte, short
        public static void LinkAttribInt(UiMeshBuffer vbo, int layout, int numComponents, VertexAttribIntegerType type, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribIPointer(layout, numComponents, type, stride, offset);
            GL.EnableVertexAttribArray(layout);
        }

        //binds current vao
        public void Bind() => GL.BindVertexArray(ID);

        //unbinds current vao
        public static void Unbind() => GL.BindVertexArray(0);
    }
}