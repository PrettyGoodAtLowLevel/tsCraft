using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Components
{
    //determines when to unload a mob
    public class MobLifeManager : Component
    {
        public int DespawnDistance { get; set; } = new();
        private double checkTimer;

        //checks if a mob is too far away from the player, unloads if too far away
        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            checkTimer += Time.DeltaTime;
            if (checkTimer < 2.0f) return;

            checkTimer = 0;
            Entity? player = EntityManager.GetEntity(EntityManager.PlayerEntityName);

            Vector3d playerPosition = player != null ? player.Transform.WorldPosition : Vector3d.Zero;
            Vector3d mobPosition = GameObject.Transform.WorldPosition;

            Vector3d playerXZ = new Vector3d(playerPosition.X, 0, playerPosition.Z);
            Vector3d mobXZ = new Vector3d(mobPosition.X, 0, mobPosition.Z);

            double distanceSquared = Vector3d.DistanceSquared(playerXZ, mobXZ);
            if (distanceSquared > DespawnDistance * DespawnDistance)
            {
                EntityManager.RemoveEntity(GameObject.Name);
            }
        }
    }
}