using OurCraft.Entities;

namespace OurCraft.Gameplay.Combat
{
    //component wrapper around the health class, allows for easy management of health and damage
    public class HealthComponent : Component
    {
        public Health HealthObj { get; set; } = new(0);

        //resets the health component to a new health instance with the given max health
        public void Initialize(float maxHealth)
        {
            HealthObj = new Health(maxHealth);
        }

        //tries to apply damage to the entity
        public void ApplyDamage(float amount, DamageType type)
        {
            HealthObj.ApplyDamage(amount, type);
        }
    }
}