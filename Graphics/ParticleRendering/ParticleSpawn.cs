using OpenTK.Mathematics;

namespace OurCraft.Graphics.ParticleRendering
{
    public struct ParticleSpawn
    {
        public Vector3 Position;

        public Vector3 Direction;
        public float Spread;

        public float MinSpeed;
        public float MaxSpeed;

        public float MinLifetime;
        public float MaxLifetime;

        public float MinSize;
        public float MaxSize;

        public ushort TextureIndex;

        public ParticleFlags Flags;
    }
}
