using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities;
using OurCraft.Gameplay.RenderComponents;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Mobs.Components.Animations
{
    //handles animating the zombie model based on movement
    public class ZombieAnimation : Component
    {
        PhysicsObj? rb;
        EntityRender? render;

        public float walkSpeed = 5.0f;
        private float walkTime;
        private float walkAmount = 0f;
        public float blendSpeed = 4f;

        public override void OnStart()
        {
            rb = GameObject.GetComponent<PhysicsObj>();
            render = GameObject.GetComponent<EntityRender>();
        }

        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            if (rb == null || render?.model == null) return;

            bool walking = rb.grounded && (Math.Abs(rb.velocity.X) > 0.1f ||  Math.Abs(rb.velocity.Z) > 0.1f);

            if (walking)
            {
                walkTime += (float)Time.DeltaTime * walkSpeed;

                walkAmount = MathHelper.Lerp(walkAmount, 1f, (float)Time.DeltaTime * blendSpeed);
                AnimateWalk();
            }
            else
            {
                walkAmount = MathHelper.Lerp(walkAmount, 0f, (float)Time.DeltaTime * blendSpeed);
                AnimateWalk();
            }
        }

        private void AnimateWalk()
        {
            float swing = MathF.Sin(walkTime) * walkAmount;

            ApplyRotation("Right Arm", -swing * 40f, 0f, 0f);
            ApplyRotation("Left Arm", swing * 40f, 0f, 0f);

            ApplyRotation("Right Leg", swing * 40f, 0f, 0f);
            ApplyRotation("Left Leg", -swing * 40f, 0f, 0f);
        }

        private void ApplyRotation(string partName, float pitch, float yaw, float roll)
        {
            if (render?.model == null) return;
            if (!render.model.parts.TryGetValue(partName, out Transform? part)) return;
            if (!render.model.defaultPose.TryGetValue(partName, out Transform? defaultPart)) return;

            Quaternion rotation =
                Quaternion.FromAxisAngle(Vector3.UnitX, MathHelper.DegreesToRadians(pitch)) *
                Quaternion.FromAxisAngle(Vector3.UnitY, MathHelper.DegreesToRadians(yaw)) *
                Quaternion.FromAxisAngle(Vector3.UnitZ, MathHelper.DegreesToRadians(roll));

            part.localRotation = defaultPart.localRotation * rotation;
        }
    }
}
