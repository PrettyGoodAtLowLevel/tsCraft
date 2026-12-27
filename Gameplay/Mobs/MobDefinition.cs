using OurCraft.Gameplay.Combat;

namespace OurCraft.Gameplay.Mobs
{
    //determines how the mob moves, such as walking, climbing, or flying
    public enum MobPathfindingType
    {
        None, Ground, Climbing, Flying
    }

    //determines how the mob reacts to the player
    public enum MobHostility
    {
        Passive, Neutral, Hostile
    }

    //determines how important the mob is, such as a boss or mini-boss
    public enum MobImportance
    {
        NonBoss, MiniBoss, Boss, EssentialBoss
    }

    //how complex the mob ai is
    public enum MobBrainType
    {
        None, Simple, Complex
    }

    //the type of attack the mob uses, such as melee, ranged, magic, or mixed
    public enum AttackType
    {
        Melee, Ranged, Magic, Mixed
    }

    //base data class for mobs, such as zombies, skeletons, and other hostile or passive creatures
    public class MobDefinition
    {
        //the name of the mob, such as "Zombie" or "Skeleton"
        public string Name { get; set; } = "Unknown Mob";
        public string Description { get; set; } ="No description provided";

        //visual settings
        public string Model { get; set; } = "";
        public string Texture { get; set; } = "";
        public float ModelScale { get; set; } = 1.0f;
        public float EyeHeight { get; set; } = 1.6f;

        //physical settings
        public float Width { get; set; } = 0.6f;
        public float Height { get; set; } = 1.8f;
        public float Mass { get; set; } = 1.0f;
        public float KnockbackResistance { get; set; } = 0.0f;
        public float GravityScale { get; set; } = 1.0f;
        public float JumpHeight { get; set; } = 1.0f;
        public bool Pushable { get; set; } = false;

        //health settings
        public int MaxHealth { get; set; } = 20;
        public float HealthRegen { get; set; } = 0;
        public float HealthRegenDelay { get; set; } = 0;
        public bool Invulnerable { get; set; } = false;

        //spawning settings
        public int DespawnDistance { get; set; } = 128;
        public int MinGroupSize { get; set; } = 1;
        public int MaxGroupSize { get; set; } = 1;
        public bool CanSpawnNaturally { get; set; } = true;

        //attack settings
        public Dictionary<DamageType, float> DamageResistances { get; set; } = new();
        public float AttackDamage { get; set; } = 1.0f;
        public float AttackRange { get; set; } = 1.5f;
        public float AttackCooldown { get; set; } = 1.0f;
        public float ProjectileSpeed { get; set; } = 1.0f;
        public float ProjectileRange { get; set; } = 16.0f;

        //movement settings
        public float MovementSpeed { get; set; } = 1.0f;
        public float AngularSpeed { get; set; } = 1.0f;

        //environmental settings
        public bool CanSwim { get; set; } = false;
        public bool CanFly { get; set; } = false;
        public bool CanWalkOnWater { get; set; } = false;
        public bool CanClimb { get; set; } = false;
        public bool ImmuneToFallDamage { get; set; } = false;
        public bool ImmuneToSuffocation { get; set; } = false;
        public bool CanOpenDoors { get; set; } = false;
        public bool CanBreakBlocks { get; set; } = false;

        //mob brain settings
        public MobPathfindingType PathfindingType { get; set; } = MobPathfindingType.Ground;
        public MobHostility Hostility { get; set; } = MobHostility.Passive;
        public MobImportance Importance { get; set; } = MobImportance.NonBoss;
        public MobBrainType BrainType { get; set; } = MobBrainType.Simple;
        public AttackType AttackType { get; set; } = AttackType.Melee;

        //more brain settings
        public float TargetRange { get; set; } = 16.0f;
        public float TargetUpdateInterval { get; set; } = 0.25f;
        public bool AvoidWater { get; set; } = false;
        public bool AvoidDanger { get; set; } = true;
        public bool CanRetreat { get; set; } = false;
        public bool CanWander { get; set; } = true;
        public float SightRange { get; set; } = 16.0f;
        public float HearingRange { get; set; } = 16.0f;
        public float FieldOfView { get; set; } = 110.0f;
        public bool CanSeeThroughWalls { get; set; } = false;
        public bool CanHear { get; set; } = true;
        public float TargetMemoryDuration { get; set; } = 5.0f;

        //loot settings
        public int ExperienceReward { get; set; } = 0;
        public string LootTable { get; set; } = "";

        public static void RegisterMobDef(string fileName)
        {
            MobDefJson json = MobDefJson.LoadMobJson(fileName);
            MobDefinition mobDef = new()
            {
                Name = json.Name,
                Description = json.Description,
                
                Model = json.Model,
                Texture = json.Texture,
                ModelScale = json.ModelScale,
                EyeHeight = json.EyeHeight,

                Width = json.Width,
                Height = json.Height,
                KnockbackResistance = json.KnockbackResistance,
                GravityScale = json.GravityScale,
                JumpHeight = json.JumpHeight,
                Pushable = json.Pushable,

                MaxHealth = json.MaxHealth,
                HealthRegen = json.HealthRegen,
                HealthRegenDelay = json.HealthRegenDelay,
                Invulnerable = json.Invulnerable,

                DespawnDistance = json.DespawnDistance,
                MinGroupSize = json.MinGroupSize,
                MaxGroupSize = json.MaxGroupSize,
                CanSpawnNaturally = json.CanSpawnNaturally,

                AttackDamage = json.AttackDamage,
                AttackRange = json.AttackRange,
                AttackCooldown = json.AttackCooldown,
                ProjectileSpeed = json.ProjectileSpeed,
                ProjectileRange = json.ProjectileRange,

                MovementSpeed = json.MovementSpeed,
                AngularSpeed = json.AngularSpeed,

                CanSwim = json.CanSwim,
                CanFly = json.CanFly,
                CanWalkOnWater = json.CanWalkOnWater,
                ImmuneToFallDamage = json.ImmuneToFallDamage,
                ImmuneToSuffocation = json.ImmuneToSuffocation,
                CanOpenDoors = json.CanOpenDoors,
                CanBreakBlocks = json.CanBreakBlocks,

                TargetRange = json.TargetRange,
                TargetUpdateInterval = json.TargetUpdateInterval,
                AvoidWater = json.AvoidWater,
                AvoidDanger = json.AvoidDanger,
                CanRetreat = json.CanRetreat,
                CanWander = json.CanWander,
                SightRange = json.SightRange,
                HearingRange = json.HearingRange,
                FieldOfView = json.FieldOfView,
                CanSeeThroughWalls = json.CanSeeThroughWalls,
                CanHear = json.CanHear,
                TargetMemoryDuration = json.TargetMemoryDuration,

                ExperienceReward = json.ExperienceReward,
                LootTable = json.LootTable,
            };

            foreach (var resistance in json.DamageResistances)
            {
                if (Enum.TryParse<DamageType>(resistance.Key, true, out DamageType damageType))
                {
                    mobDef.DamageResistances[damageType] = resistance.Value;
                }
                else
                {
                    Console.WriteLine($"Warning: Unknown damage type '{resistance.Key}' in mob '{mobDef.Name}'.");
                }
            }

            mobDef.PathfindingType = (MobPathfindingType)Enum.Parse(typeof(MobPathfindingType), json.PathfindingType);
            mobDef.Hostility = (MobHostility)Enum.Parse(typeof(MobHostility), json.Hostility);
            mobDef.Importance = (MobImportance)Enum.Parse(typeof(MobImportance), json.Importance);
            mobDef.BrainType = (MobBrainType)Enum.Parse(typeof(MobBrainType), json.BrainType);
            mobDef.AttackType = (AttackType)Enum.Parse(typeof(AttackType), json.AttackType);
            MobRegistry.AddMobDef(mobDef, mobDef.Name);
        }
    }
}