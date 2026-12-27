using OpenTK.Mathematics;
using OurCraft.Entities;
using OurCraft.Gameplay.Mobs.Components;
using OurCraft.Gameplay.Mobs.Components.Animations;
using OurCraft.Gameplay.RenderComponents;
using OurCraft.Physics.PhysicsData;

namespace OurCraft.Gameplay.Mobs
{
    //handles spawning mobs in the world, such as zombies, skeletons, and other hostile or passive creatures
    public static class MobSpawner
    {
        //creates a new mob entity in the world with the given definition, instance ID, and world position
        public static void SpawnMob(string mobName, string instanceID, Vector3d worldPos)
        {
            MobDefinition mobDef = MobRegistry.GetMobDef(mobName);

            Entity mobEntity = EntityManager.AddEntity(instanceID);
            mobEntity.Transform.localPosition = worldPos;

            mobEntity.AddComponent<MobLifeManager>().DespawnDistance = mobDef.DespawnDistance;
            PhysicsObj mobRB = mobEntity.AddComponent<PhysicsObj>();
            EntityRender entityRender = mobEntity.AddComponent<EntityRender>();
            MobPathfindingComponent pathFinding = mobEntity.AddComponent<MobPathfindingComponent>();
            MobMovementComponent mobMovement = mobEntity.AddComponent<MobMovementComponent>();
            ZombieAnimation zombieAnimation = mobEntity.AddComponent<ZombieAnimation>();

            pathFinding.rb = mobRB;
            pathFinding.CurrentDefinition = mobDef;
            pathFinding.playerRB = EntityManager.GetEntity(EntityManager.PlayerEntityName)?.GetComponent<PhysicsObj>();

            mobRB.boundsMin = new Vector3d(-mobDef.Width / 2, 0, -mobDef.Width / 2);
            mobRB.boundsMax = new Vector3d(mobDef.Width / 2, mobDef.Height, mobDef.Width / 2);

            mobMovement.OnStart();
            zombieAnimation.OnStart();
            pathFinding.mobMovement = mobMovement;
            entityRender.LoadModel("cloveModel.json", "skibidiman");
        }
    }
}