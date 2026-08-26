using OpenTK.Mathematics;

namespace OurCraft.Graphics.ParticleRendering
{
    public struct Particle
    {
        public Vector3d Position;
        public Vector3 Velocity;

        public float Age;
        public float Lifetime;

        public float Size;

        public ushort TextureIndex;

        public ParticleFlags Flags;
    }

    [Flags]
    public enum ParticleFlags : byte
    {
        None = 0,
        Collision = 1 << 0,
        Gravity = 1 << 1,
        Emissive = 1 << 2,
    }
}
