using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities;
using OurCraft.Gameplay.Mobs.Pathfinding;
using OurCraft.Gameplay.RenderComponents;
using OurCraft.Physics.PhysicsData;
using OurCraft.Physics.System;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Components
{
    public class MobPathfindingComponent : Component
    {
        //current path the mob is following
        public MobPath? CurrentPath;
        public MobDefinition? CurrentDefinition;
        public PhysicsObj? rb;
        public PhysicsObj? playerRB;
        public MobMovementComponent? mobMovement;

        //which position in the path we are currently moving toward
        public int CurrentPathIndex = 0;

        //how often we recalculate the path
        public double PathUpdateTimer = 0;
        public float PathUpdateInterval = 1f;

        readonly List<Entity> nodeDebugs = [];

        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            if (CurrentDefinition == null) return;
            if (rb == null) return;
            if (playerRB == null) return;            

            PathUpdateTimer -= Time.DeltaTime;

            if (PathUpdateTimer <= 0)
            {
                PathUpdateTimer = PathUpdateInterval;
                if (rb.grounded) UpdatePath(world, playerRB);
            }

            Vector3d direction = Transform.WorldPosition - playerRB.Transform.WorldPosition;
            direction.Y = 0;

            if (direction.LengthSquared > 0.0001)
            {
                direction = Vector3d.Normalize(direction);
                float yaw = MathF.Atan2((float)direction.X, (float)direction.Z);

                //create Y-axis rotation quaternion
                Transform.localRotation = Quaternion.FromAxisAngle(Vector3.UnitY, yaw);
            }
        }

        public override void OnFixedUpdate(ChunkManager world)
        {
            if (CurrentDefinition == null) return;
            if (rb == null) return;
            if (playerRB == null) return;
            if (mobMovement == null) return;

            FollowPath(rb, CurrentDefinition, mobMovement);
        }

        private void UpdatePath(ChunkManager world, PhysicsObj playerRB)
        {
            if (CurrentDefinition == null) return;
            
            foreach(var debug in nodeDebugs)
            {
                EntityManager.RemoveEntity(debug.Name);
            }
            nodeDebugs.Clear();

            Entity? playerEnt = EntityManager.GetEntity(EntityManager.PlayerEntityName);

            Vector3i mobPosition = PhysicsHelpers.GetSupportBlock(world, Transform.WorldPosition, CurrentDefinition) + Vector3i.UnitY;
            Vector3i playerPosition = playerEnt != null ? PhysicsHelpers.GetSupportBlock(world, playerEnt.Transform.WorldPosition, playerRB) + Vector3i.UnitY : Vector3i.Zero;


            MobPath newPath = AStarPathfinding.FindPath(mobPosition, playerPosition, CurrentDefinition, world, tolerance: 1.5f, useYTolerance: true);
            if (newPath != null)
            {
                CurrentPath = newPath;
                CurrentPathIndex = 1;

                //DebugPathPositions(newPath);
            }
        }

        //debugs path positions
        private void DebugPathPositions(MobPath path)
        {
            if (CurrentDefinition == null) return;

            //debug positions
            foreach (var point in path.Positions)
            {
                Entity ent = EntityManager.AddEntity("d" + point.GetHashCode());
                ent.Transform.localPosition = point.position;
                DebugWireBox box = ent.AddComponent<DebugWireBox>();

                box.min = new Vector3(-CurrentDefinition.Width / 2, 0, -CurrentDefinition.Width / 2) + new Vector3(0.5f, 0, 0.5f);
                box.max = new Vector3(CurrentDefinition.Width / 2, CurrentDefinition.Height, CurrentDefinition.Width / 2) + new Vector3(0.5f, 0, 0.5f);

                if (point.type == PathNodeType.Jump)
                {
                    box.SetUpRenderBox(new Vector3i(1, 0, 1));
                }
                else if (point.type == PathNodeType.Drop)
                {
                    box.SetUpRenderBox(new Vector3i(0, 1, 1));
                }
                else
                {
                    box.SetUpRenderBox(Vector3i.UnitX);
                }
                nodeDebugs.Add(ent);
            }
        }

        private void FollowPath(PhysicsObj rb, MobDefinition mobDef, MobMovementComponent mobMovement)
        {
            if (CurrentPath == null) return;
            if (CurrentPathIndex >= CurrentPath.Positions.Count) return;

            CompletedPathNode pathNode = CurrentPath.Positions[CurrentPathIndex];

            Vector3i node = pathNode.position;
            Vector3d target = new Vector3d(node.X + 0.5, 0, node.Z + 0.5);
            Vector3d mobPosition = new Vector3d(Transform.WorldPosition.X, 0, Transform.WorldPosition.Z);

            Vector3d direction = target - mobPosition;
            double distanceSquared = direction.LengthSquared;

            //reached this node
            if (distanceSquared < 0.1f)
            {
                CurrentPathIndex++;
                return;
            }

            direction = Vector3d.Normalize(direction);

            //jump when approaching a jump node
            if (pathNode.type == PathNodeType.Jump && rb.grounded && distanceSquared < 0.75f)
            {
                rb.AddImpulse(Vector3d.UnitY * 8);
            }

            rb.AddForce(direction * mobMovement.curAccel);
        }
    }
}