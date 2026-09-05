namespace OurCraft.TerrainGeneration
{
    //terrain type settings
    public enum TerrainType
    {
        Default,            //normal terrain type
        Amplified,          //tall mountains + craziness
        Continental,        //island like terrain + large oceans
        Flat,               //superflat world
        Custom              //loads custom config
    }

    //biome preset settings
    public enum BiomePreset
    {
        Default,            //normal biome type
        WinterWonderland,   //only snow biomes
        LushLavishland,     //only forest biomes
        Tropical,           //only hot biomes
        Hell,               //only "lava" biomes
        Custom,             //loads custom config
    }

    //contains global settings for world generation
    //change these before world generation starts, do not change when a world is currently being played
    public static class WorldGenSettings
    {
        static bool generateStructures = true;
        static bool generateOres = true;
        static bool generateFeatures = true;

        static TerrainType terrainType = TerrainType.Default;
        static BiomePreset biomePreset = BiomePreset.Default;

        //getters for generation features
        public static bool GenerateStructures() { return generateStructures; }
        public static bool GenerateOres() { return generateOres; }
        public static bool GenerateFeatures() { return generateFeatures; }

        //getters for terrain type settings
        public static TerrainType GetTerrainType() { return terrainType; }
        public static BiomePreset GetBiomePresest() { return biomePreset; }

        //setters for generation features
        public static void SetGenerateStructures(bool val) { generateStructures = val; }
        public static void SetGenerateOres(bool val) { generateOres = val; }
        public static void SetGenerateFeatures(bool val) { generateFeatures = val; }

        //setters for terrain type settings
        public static void SetTerrainType(TerrainType val) { terrainType = val; }
        public static void SetBiomePreset(BiomePreset val) { biomePreset = val; }

    }
}