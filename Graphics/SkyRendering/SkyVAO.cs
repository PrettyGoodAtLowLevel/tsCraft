using OpenTK.Graphics.OpenGL4;

namespace OurCraft.Graphics.SkyRendering
{
    //vertex array object class, used to store vertex buffer objects and their attributes
    public class SkyVAO
    {
        private int ID = 0;
        public SkyVAO() { ID = 0; }

        //creates a new vertex array object on the gpu and stores the id in the vao class
        public void Create() => ID = GL.GenVertexArray();

        //deletes the vao from openGL context
        public void Delete()
        {
            if (ID != 0)
            {
                GL.DeleteVertexArray(ID);
                ID = 0;
            }
        }

        //float attribute vec2, vec3
        public void LinkAttrib(SkyVBO vbo, int layout, int numComponents, VertexAttribPointerType type, bool normalize, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribPointer(layout, numComponents, type, normalize, stride, offset);
            GL.EnableVertexAttribArray(layout);
            vbo.Unbind();
        }

        //integer attribute, int, byte, short
        public void LinkAttribInt(SkyVBO vbo, int layout, int numComponents, VertexAttribIntegerType type, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribIPointer(layout, numComponents, type, stride, offset);
            GL.EnableVertexAttribArray(layout);
            vbo.Unbind();
        }

        //binds the vao to current openGL context
        public void Bind() => GL.BindVertexArray(ID);

        //unbinds the vao from current openGL context
        public void Unbind() => GL.BindVertexArray(0);
    }
}