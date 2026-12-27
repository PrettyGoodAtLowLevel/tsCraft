using OurCraft.Entities;
using OurCraft.Gameplay.Combat;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Gameplay.Player.Movement
{
    //component that handles fall damage for the player, checks if the player has fallen from a height and applies damage accordingly
    public class PlayerFallDamage : Component
    {
        //settings
        public bool EnableFallDamage = true;
        public float FallDamageTheshold = 10f;
        public float FallDamageMultiplier = 1f;

        //internal data
        public PhysicsObj? rb;
        private double previousYVelocity = 0f;

        //tries to apply fall damage if the player has fallen from a height and is grounded, based on the difference in Y velocity
        public override void OnFixedUpdate(ChunkManager world)
        {
            if (rb == null || !EnableFallDamage) return;

            double currentYVelocity = rb.velocity.Y;

            if (Math.Abs(currentYVelocity - previousYVelocity) > FallDamageTheshold
            && rb.grounded && !rb.inFluid
            && previousYVelocity < 0 && currentYVelocity <= 0)
            {
                HealthComponent? health = GameObject.GetComponent<HealthComponent>();
                if (health != null)
                {
                    float damageAmount = (float)(Math.Abs(currentYVelocity - previousYVelocity) - FallDamageTheshold) * FallDamageMultiplier;
                    health.ApplyDamage(damageAmount, DamageType.Physical);
                }
            }

            previousYVelocity = currentYVelocity;
        }
    }
}