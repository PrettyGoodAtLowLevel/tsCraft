using OpenTK.Graphics.OpenGL4;

namespace OurCraft.Graphics.DebugRendering
{
    //works as a wrapper for openGL vaos for debug vertices
    //see regular vao class for explanation
    public class DebugVAO
    {
        private int ID = 0;
        public DebugVAO() { ID = 0; }

        //creates the vao in openGL context and gpu memory
        public void Create() => ID = GL.GenVertexArray();

        //deletes the vao from openGL context and gpu memory
        public void Delete()
        {
            if (ID != 0)
            {
                GL.DeleteVertexArray(ID);
                ID = 0;
            }
        }

        //float attribute vec2, vec3
        public void LinkAttrib(DebugVBO vbo, int layout, int numComponents, VertexAttribPointerType type, bool normalize, int stride, IntPtr offset)
        {
            vbo.Bind();
            GL.VertexAttribPointer(layout, numComponents, type, normalize, stride, offset);
            GL.EnableVertexAttribArray(layout);
            vbo.Unbind();
        }

        //binds the vao to current openGL context
        public void Bind() => GL.BindVertexArray(ID);

        //unbinds the vao
        public void Unbind() => GL.BindVertexArray(0);
    }
}