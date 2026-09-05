using OpenTK.Mathematics;

namespace OurCraft.Graphics.ParticleRendering
{
    //represents a single particle instance with its properties => position, size, color, and texture index
    public struct ParticleInstance
    {
        public Vector3 Position;
        public float Size;

        public uint Color;
        public ushort TextureIndex;
    }
}