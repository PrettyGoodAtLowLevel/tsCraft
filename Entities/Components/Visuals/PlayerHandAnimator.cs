using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities.Components.Rendering;
using OurCraft.Entities.Internal;
using OurCraft.Graphics;
using OurCraft.Graphics.EntityRendering.ModelLoading;
using OurCraft.Graphics.UiRendering;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Entities.Components.Visuals
{
    //handles animating the player hand model based on input
    public class PlayerHandAnimator : Component
    {
        public float swingSpeed = 6.5f;
        public EntityModel? handModel = null;
        private float animationProgress = 1.0f;
        private HandAnimation currentAnimation = HandAnimation.None;

        private enum HandAnimation
        {
            None, Attack, Use
        }

        internal override void Register()
        {
            BaseSystem<PlayerHandAnimator>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<PlayerHandAnimator>.Unregister(this);
        }

        //gets current hand model from the view model entity
        public override void OnStart()
        {
            Entity? viewModelEntity = EntityManager.GetEntity("View Model");
            if (viewModelEntity == null) return;

            handModel = viewModelEntity.GetComponent<EntityRender>()?.model;
        }

        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            if (handModel == null) return;

            //check for new input
            HandleInput(ms);

            //advance current animation
            UpdateAnimation();

            //reset the model to its base pose
            handModel.RestoreDefaultPose();

            //apply the current animation
            ApplyAnimation();
        }

        //checks for buttons that should start an animation
        private void HandleInput(MouseState ms)
        {
            if (ms.IsButtonPressed(MouseButton.Left))
                StartAnimation(HandAnimation.Attack);      
            else if (ms.IsButtonPressed(MouseButton.Right)) 
                StartAnimation(HandAnimation.Use);        
        }

        //starts an animation from the beginning
        private void StartAnimation(HandAnimation animation)
        {
            currentAnimation = animation;
            animationProgress = 0.0f;
        }

        //advances the currently playing animation
        private void UpdateAnimation()
        {
            if (currentAnimation == HandAnimation.None) return;
            animationProgress += (float)Time.DeltaTime * swingSpeed;

            if (animationProgress >= 1.0f)
            {
                animationProgress = 1.0f;
                currentAnimation = HandAnimation.None;
            }
        }

        //applies the currently playing animation to the model
        private void ApplyAnimation()
        {
            if (currentAnimation == HandAnimation.None) return;
            switch (currentAnimation)
            {
                case HandAnimation.Attack:
                    AnimateAttack();
                    break;

                case HandAnimation.Use:
                    AnimateUse();
                    break;
            }
        }

        //applies the attack animation to the model
        private void AnimateAttack()
        {
            ApplyArmRotation(pitch: 35f, yaw: 20f, roll: 15f);
        }

        //applies the use animation to the model
        private void AnimateUse()
        {
            ApplyArmRotation(pitch: 35f, yaw: 15f, roll: 10f);
        }

        //applies a rotation to the right arm relative to its default pose
        private void ApplyArmRotation(float pitch, float yaw, float roll)
        {
            if (handModel == null) return;
            if (!handModel.parts.TryGetValue("Right Arm", out Transform? hand)) return;
            if (!handModel.defaultPose.TryGetValue("Right Arm", out Transform? defaultArm)) return;

            //0 -> 1 -> 0
            float swing = MathF.Sin(animationProgress * MathF.PI);

            //create rotations
            pitch = -swing * MathHelper.DegreesToRadians(pitch);
            yaw = -swing * MathHelper.DegreesToRadians(yaw);
            roll = -swing * MathHelper.DegreesToRadians(roll);

            //apply rotation
            Quaternion animationRotation = Quaternion.FromAxisAngle(Vector3.UnitX, pitch) *
            Quaternion.FromAxisAngle(Vector3.UnitY, yaw) * Quaternion.FromAxisAngle(Vector3.UnitZ, roll);
            hand.localRotation = defaultArm.localRotation * animationRotation;
        }
    }
}