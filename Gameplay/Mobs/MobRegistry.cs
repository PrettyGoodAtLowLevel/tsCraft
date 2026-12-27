namespace OurCraft.Gameplay.Mobs
{
    //handles loading in all mobs
    public static class MobRegistry
    {
        //all mob definitions
        static readonly Dictionary<string, MobDefinition> mobRegistry = [];

        //loads all mob definitions
        public static void InitMobDefs(string rootFolder)
        {
            string[] files = Directory.GetFiles(rootFolder, "*.json", SearchOption.AllDirectories);
            foreach (string file in files)
            {
                MobDefinition.RegisterMobDef(file);
            }
        }

        //attempts to get a mob definition
        public static MobDefinition GetMobDef(string name)
        {
            if (mobRegistry.TryGetValue(name, out var mobDef)) return mobDef;

            Console.WriteLine($"[MobRegistry] Warning: Mob Definition '{name}' not found!");
            return new MobDefinition(); //empty structure
        }

        //adds a structure to the registry
        public static void AddMobDef(MobDefinition mobDef, string name)
        {
            mobRegistry.TryAdd(name, mobDef);
        }

        //gets all structures for world gen
        public static IEnumerable<MobDefinition> GetAllMobDefs()
        {
            return mobRegistry.Values;
        }
    }
}