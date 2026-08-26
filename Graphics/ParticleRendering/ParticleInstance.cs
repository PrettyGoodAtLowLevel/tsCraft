using OpenTK.Mathematics;

namespace OurCraft.Graphics.ParticleRendering
{
    public struct ParticleInstance
    {
        public Vector3 Position;
        public float Size;

        public uint Color;
        public ushort TextureIndex;
    }
}
