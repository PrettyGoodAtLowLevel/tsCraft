using OpenTK.Mathematics;

namespace OurCraft.Graphics.ParticleRendering
{
    //represents a single particle spawn, which spawns in particles with the given properties 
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