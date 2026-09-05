using OpenTK.Mathematics;
using System.Runtime.InteropServices;

namespace OurCraft.Graphics.EntityRendering
{
    //standard vertex for 3d entities in voxel game
    public struct EntityVertex
    {
        public Vector3 position = Vector3.Zero;
        public Vector2 uv = Vector2.Zero;
        public int textureID = 0;

        public EntityVertex(Vector3 position, Vector2 uv, int textureID = 0)
        {
            this.position = position;
            this.uv = uv;
            this.textureID = textureID;
        }

        //gets the size of the struct in bytes, useful for buffer allocation
        public static int GetSize()
        {
            return Marshal.SizeOf<EntityVertex>();
        }
    }
}