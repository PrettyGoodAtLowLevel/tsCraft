namespace OurCraft.Gameplay.Combat
{
    //all different types of damage that can be dealt to mobs
    public enum DamageType
    {
        Physical, Environment, Explosive,
        Melee, Ranged, Magic,
        Fire, Ice, Lightning, 
        Poison, Arcane, Holy,
    }

    //contains health and damage related information for entities
    public class Health
    {
        public float MaxHealth { get; private set; }
        public float CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;

        //damage imunity
        public float physicalImmunity = 0f;
        public float environmentalImmunity = 0f;
        public float explosiveImmunity = 0f;

        public float meleeImmunity = 0f;
        public float rangedImmunity = 0f;
        public float magicImmunity = 0f;

        public float fireImmunity = 0f;
        public float iceImmunity = 0f;
        public float lightningImmunity = 0f;

        public float poisonImmunity = 0f;
        public float arcaneImmunity = 0f;
        public float holyImmunity = 0f;

        //constructor, sets max health and current health to max
        public Health(float maxHealth)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }

        //applies damage to the entity, returns true if entity is dead
        public bool ApplyDamage(float amount, DamageType type)
        {
            CurrentHealth -= CalculateEffectiveDamage(amount, type);
            if (CurrentHealth < 0) CurrentHealth = 0;
            return IsDead;
        }

        //heals the entity, cannot exceed max health
        public void Heal(float amount)
        {
            CurrentHealth += amount;
            if (CurrentHealth > MaxHealth) CurrentHealth = MaxHealth;
        }

        //calculates the effective damage after applying immunities based on damage type
        public float CalculateEffectiveDamage(float amount, DamageType type)
        {
            float dmg = amount;
            switch (type)
            {
                case DamageType.Physical: dmg *= (1 - physicalImmunity); break;
                case DamageType.Environment: dmg *= (1 - environmentalImmunity); break;
                case DamageType.Explosive: dmg *= (1 - explosiveImmunity); break;
                case DamageType.Melee: dmg *= (1 - meleeImmunity); break;
                case DamageType.Ranged: dmg *= (1 - rangedImmunity); break;
                case DamageType.Magic:dmg *= (1 - magicImmunity); break;
                case DamageType.Fire: dmg *= (1 - fireImmunity); break;
                case DamageType.Ice: dmg *= (1 - iceImmunity); break;
                case DamageType.Lightning: dmg *= (1 - lightningImmunity); break;
                case DamageType.Poison: dmg *= (1 - poisonImmunity); break;
                case DamageType.Arcane: dmg *= (1 - arcaneImmunity); break;
                case DamageType.Holy: dmg *= (1 - holyImmunity); break;
            }
            return dmg;
        }
    }
}