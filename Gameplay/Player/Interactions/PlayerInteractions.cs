using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Blocks.BlockData;
using OurCraft.Blocks.BlockInfo;
using OurCraft.Entities;
using OurCraft.Gameplay.Mobs;
using OurCraft.Physics.PhysicsData;
using OurCraft.Physics.System;
using OurCraft.Utils;
using OurCraft.World.WorldData.ChunkManaging;
using System.Security.Cryptography;

namespace OurCraft.Gameplay.Player.Interactions
{
    //allows for player to interact with the world, this will eventually get nuked
    public class PlayerInteractions : Component
    {
        int currentBlockID = 0;
        readonly float reach = 4.0f;
        public Vector3 camOffset = Vector3.UnitY * RenderingConstants.CAM_HEIGHT_OFFSET;
        public Transform? orientation;

        public override void OnCreation()
        {
            currentBlockID = BlockRegistry.GetBlockID("Grass Block");

        }

        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            if (orientation == null) return;

            ScrollBlocks(ms);
            HandleBlockInteractions(world, ms, orientation, kb);
            DebugInteractions(world, kb, orientation);
        }

        void HandleBlockInteractions(ChunkManager world, MouseState ms, Transform orientation, KeyboardState kb)
        {
            bool hitSomething = RaycastSystem.Raycast(world, orientation.WorldPosition, orientation.Forward, reach, out RaycastHit hit, GameObject.GetComponent<PhysicsObj>());

            //gameplay
            if (ms.IsButtonPressed(MouseButton.Left))
            {
                if (hitSomething && hit.type == RaycastHitType.Block)
                {
                    BlockState old = WorldBlockData.GetBlockState(hit.blockPos, world);
                    old.OnRemove(hit.blockPos, world);
                    WorldBlockData.SetBlock(hit.blockPos, Block.AIR, world);

                    UpdateNeighborBlocks(hit.blockPos, Vector3i.Zero, world);
                }
                else if (hitSomething && hit.type == RaycastHitType.Entity)
                {
                    PhysicsObj obj = hit.entity;
                    obj.AddImpulse(orientation.Forward * 20);
                }
            }
            if (ms.IsButtonPressed(MouseButton.Right))
            {
                if (hitSomething && hit.type == RaycastHitType.Block)
                {
                    PhysicsObj? rb = GameObject.GetComponent<PhysicsObj>();
                    if (rb == null) return;

                    CollisionShape predictedShape = BlockRegistry.GetBlock(currentBlockID).GetPredictedCollisionShape(hit.blockPos, hit.faceNormal,
                    WorldBlockData.GetBlockState(hit.blockPos, world), world);
                    Console.WriteLine(BlockRegistry.GetBlock(currentBlockID).physicsSolid);
                    if (!rb.noClip && BlockRegistry.GetBlock(currentBlockID).physicsSolid)
                        foreach(var aabb in predictedShape.aabbs)
                            if (AABBHelpers.IntersectsLocal(aabb, AABBHelpers.GetAABB(rb.position, rb.boundsMin, rb.boundsMax), hit.blockPos + hit.faceNormal, Vector3d.Zero)) return;

                    //try to add block
                    BlockRegistry.GetBlock(currentBlockID).PlaceBlockState(hit.blockPos, hit.faceNormal,
                    WorldBlockData.GetBlockState(hit.blockPos, world), world);
                    WorldBlockData.GetBlockState(hit.blockPos + hit.faceNormal, world).OnPlaced(hit.blockPos + hit.faceNormal, world);

                    UpdateNeighborBlocks(hit.blockPos, hit.faceNormal, world);
                }
            }
            //debug block and light value
            if (ms.IsButtonPressed(MouseButton.Middle))
            {
                if (hitSomething && hit.type == RaycastHitType.Block)
                {
                    Console.Clear();
                    Vector3i hitBlockPos = hit.blockPos + hit.faceNormal;
                    ushort light = WorldBlockData.GetLight(hitBlockPos, world);
                    Vector3i blockLight = VoxelMath.UnpackLight16Block(light);
                    byte skyLight = VoxelMath.UnpackLight16Sky(light);
                    Console.WriteLine("Sampling light at pos: (" + hitBlockPos.X + ", " + hitBlockPos.Y + ", " + hitBlockPos.Z + ")");
                    Console.WriteLine("Light R: " + blockLight.X + " Light G: " + blockLight.Y + " Light B: " + blockLight.Z);
                    Console.WriteLine("SkyLight: " + skyLight);
                    Console.WriteLine("\nDebugging BlockState at: (" + hit.blockPos.X + ", " + hit.blockPos.Y + ", " + hit.blockPos.Z + ")");
                    BlockState state = WorldBlockData.GetBlockState(hit.blockPos, world);
                    Console.WriteLine(state.ToString());
                    state.DebugState();
                }
            }

            //interact with block
            if (kb.IsKeyPressed(Keys.E) && hitSomething && hit.type == RaycastHitType.Block)
            {
                Vector3i pos = hit.blockPos;
                BlockState state = WorldBlockData.GetBlockState(pos, world);
                state.OnInteract(pos, world);
                
                if (state.HasBlockEntity)
                {
                    BlockEntity? ent = WorldBlockData.TryGetBlockEntity(pos, world);
                    ent?.OnInteract(world, state);
                }
            }

            if (kb.IsKeyPressed(Keys.C))
            {
                if (hitSomething && hit.type == RaycastHitType.Block)
                {
                    PlayerStructurePlacer? p = GameObject.GetComponent<PlayerStructurePlacer>();
                    if (p != null) p.structureBoundsMin = hit.blockPos;
                }
            }

            if (kb.IsKeyPressed(Keys.V))
            {
                if (hitSomething && hit.type == RaycastHitType.Block)
                {
                    PlayerStructurePlacer? p = GameObject.GetComponent<PlayerStructurePlacer>();
                    if (p != null) p.structureBoundsMax = hit.blockPos;
                }
            }
        }

        static void UpdateNeighborBlocks(Vector3i blockPos, Vector3i faceNormal, ChunkManager world)
        {
            BlockState bottom, top,  front, back, left, right;

            bottom = WorldBlockData.GetBlockState(blockPos + faceNormal - Vector3i.UnitY, world);
            top = WorldBlockData.GetBlockState(blockPos + faceNormal + Vector3i.UnitY, world);
            front = WorldBlockData.GetBlockState(blockPos + faceNormal + Vector3i.UnitZ, world);
            back = WorldBlockData.GetBlockState(blockPos + faceNormal - Vector3i.UnitZ, world);
            left = WorldBlockData.GetBlockState(blockPos + faceNormal - Vector3i.UnitX, world);
            right = WorldBlockData.GetBlockState(blockPos + faceNormal + Vector3i.UnitX, world);

            bottom.OnNeighborChanged(blockPos + faceNormal - Vector3i.UnitY, world);
            top.OnNeighborChanged(blockPos + faceNormal + Vector3i.UnitY, world);
            front.OnNeighborChanged(blockPos + faceNormal + Vector3i.UnitZ, world);
            back.OnNeighborChanged(blockPos + faceNormal - Vector3i.UnitZ, world);
            left.OnNeighborChanged(blockPos + faceNormal - Vector3i.UnitX, world);
            right.OnNeighborChanged(blockPos + faceNormal + Vector3i.UnitX, world);
        }

        void ScrollBlocks(MouseState ms)
        {            
            if (ms.ScrollDelta.Y < 0) TryCurrentBlockDecrease();
            if (ms.ScrollDelta.Y > 0) TryCurrentBlockIncrease();
        }

        void TryCurrentBlockIncrease()
        {
            if (currentBlockID < BlockRegistry.MaxBlockID) currentBlockID++;
            Console.Clear();
            Console.WriteLine("currentBlock: " + BlockRegistry.GetBlock(currentBlockID).GetBlockName());
        }

        void TryCurrentBlockDecrease()
        {
            if (currentBlockID > 1) currentBlockID--;
            Console.Clear();
            Console.WriteLine("currentBlock: " + BlockRegistry.GetBlock(currentBlockID).GetBlockName());
        }

        //debug, will remove this later
        void DebugInteractions(ChunkManager world, KeyboardState ks, Transform orientation)
        {
            if (ks.IsKeyPressed(Keys.F3)) DebugProfiling();

            //debug, will remove this later
            SpawnTestEntity(ks, orientation);
        }

        static void SpawnTestEntity(KeyboardState ks, Transform orientation)
        {
            if (ks.IsKeyPressed(Keys.Y))
            {
                int rand = RandomNumberGenerator.GetInt32(1000);
                MobSpawner.SpawnMob("Test Zombie", "hi" + rand, orientation.WorldPosition);
            }
        }

        //log a message on how much on average each "expensive" task takes
        static void DebugProfiling()
        {
            Game.Debug = !Game.Debug;
        }
    }
}