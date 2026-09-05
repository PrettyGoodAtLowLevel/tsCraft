using OpenTK.Mathematics;
using OurCraft.Physics.System;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Graphics.ParticleRendering
{
    //manages all particles and simulates them on the cpu side
    public sealed class ParticleManager
    {
        private readonly Particle[] particles;
        public int Count { get; private set; }

        public ParticleManager(int capacity)
        {
            particles = new Particle[capacity];
        }

        //creates a new particle
        public void Spawn(Vector3 position, Vector3 velocity, float lifetime, float size, ushort textureIndex, ParticleFlags flags = ParticleFlags.None)
        {
            if (Count >= particles.Length) return;

            particles[Count++] = new Particle
            {
                Position = position,
                Velocity = velocity,

                Age = 0.0f,
                Lifetime = lifetime,

                Size = size,

                TextureIndex = textureIndex,
                Flags = flags
            };
        }

        //updates all particles
        public void Update(float deltaTime, ChunkManager world)
        {
            for (int i = 0; i < Count; i++)
            {              
                ref Particle particle = ref particles[i];
                particle.Age += deltaTime;
                Vector3d oldPosition = particle.Position;

                if (particle.Age >= particle.Lifetime) { Remove(i); i--; continue; }

                //euler integration and gravity
                if ((particle.Flags & ParticleFlags.Gravity) != 0)
                    particle.Velocity += new Vector3(0.0f, -9.81f, 0.0f) * deltaTime;         
                particle.Position += particle.Velocity * deltaTime;

                //particle collision here
                if ((particle.Flags & ParticleFlags.Collision) != 0) ResolveParticleCollision(world, ref particle, deltaTime);
               
            }
        }

        //removes a particle
        private void Remove(int index)
        {
            Count--;
            particles[index] = particles[Count];
        }

        //resolves particle collision
        private static void ResolveParticleCollision(ChunkManager world, ref Particle particle, float deltaTime)
        {
            Vector3d oldPosition = particle.Position;
            Vector3d newPosition = oldPosition + particle.Velocity * deltaTime;
            Vector3d testPosition = oldPosition;

            //x
            testPosition.X = newPosition.X;
            if (!PhysicsHelpers.PointCollidesWorld(world, testPosition)) particle.Position.X = newPosition.X;           
            else particle.Velocity.X = 0.0f;
            
            //y
            testPosition = particle.Position;
            testPosition.Y = newPosition.Y;
            if (!PhysicsHelpers.PointCollidesWorld(world, testPosition)) particle.Position.Y = newPosition.Y;         
            else particle.Velocity.Y = 0.0f;

            //z
            testPosition = particle.Position;
            testPosition.Z = newPosition.Z;
            if (!PhysicsHelpers.PointCollidesWorld(world, testPosition)) particle.Position.Z = newPosition.Z;       
            else  particle.Velocity.Z = 0.0f;            
        }
    }
}