using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities;
using OurCraft.Physics.PhysicsData;
using OurCraft.Utils;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Components
{
    public class MobMovementComponent : Component
    {
        //collisions
        public MobDefinition? currentDef;
        public Vector3 headOffset = Vector3.UnitY * RenderingConstants.CAM_HEIGHT_OFFSET;

        //basic controls
        public readonly float jumpForce = 8.0f;
        public readonly double Sensitivity = 0.02f;

        //stepping
        public readonly float stepHeight = 0.6f;        //can step over slabs easily
        public readonly float airStepHeight = 0.03125f; //can run around corners, but not one block gaps

        //gravity
        public readonly float fluidGravity = 0.25f;
        public readonly float regularGravity = 2.25f;

        //speed control
        public readonly float walkAccel = 25.0f;
        public readonly float maxSpeedY = 100.0f;

        public readonly float fluidDragXZ = 2.5f;
        public readonly float regularDragXZ = 1.5f;
        public readonly double fluidPush = 2.5f;

        public readonly float fluidDragY = 1.5f;
        public readonly float regularDragY = 0.1f;

        public readonly float fluidFriction = 0.0f;
        public readonly float regularFriction = 10.0f;

        public float curAccel = 0.0f;
        PhysicsObj? rb;

        //initalize physics properties
        public override void OnStart()
        {
            rb = GameObject.GetComponent<PhysicsObj>();
            if (rb == null) return;

            rb.headOffset = headOffset;
            rb.maxVelY = maxSpeedY;

            rb.airStepHeight = airStepHeight;
            rb.groundStepHeight = stepHeight;
        }

        //manage speed, input, and look direction of player
        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            if (rb == null) return;
            ManageSpeed(rb);
        }

        //update player speed based on in air, grounded, or in fluid
        void ManageSpeed(PhysicsObj rb)
        {
            float airModifier = rb.grounded && !rb.inFluid ? 1f : rb.inFluid ? 0.15f : 0.1f;
            curAccel = airModifier * walkAccel;

            rb.gravityModifer = rb.inFluid ? fluidGravity : regularGravity;

            rb.dragX = rb.inFluid ? fluidDragXZ : regularDragXZ;
            rb.dragZ = rb.inFluid ? fluidDragXZ : regularDragXZ;
            rb.dragY = rb.inFluid ? fluidDragY : regularDragY;
        }
    }
}
