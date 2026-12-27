using System.Text.Json;

namespace OurCraft.Gameplay.Mobs
{
    //json represenation of a mob definitions
    public class MobDefJson
    {
        //the name of the mob, such as "Zombie" or "Skeleton"
        public string Name { get; set; } = "Unknown Mob";
        public string Description { get; set; } = "No description provided";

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
        public Dictionary<string, float> DamageResistances { get; set; } = new();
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
        public string PathfindingType { get; set; } = "Ground";
        public string Hostility { get; set; } = "Passive";
        public string Importance { get; set; } = "NonBoss";
        public string BrainType { get; set; } = "Simple";
        public string AttackType { get; set; } = "Melee";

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

        //loads a new mob definition into json
        public static MobDefJson LoadMobJson(string fileName)
        {
            string json = File.ReadAllText(fileName);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<MobDefJson>(json, options);

            if (result == null)
            {
                Console.WriteLine($"Mob Def '{fileName}' not found!");
                return new();
            }
            return result;
        }
    }
}