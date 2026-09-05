using OurCraft.Blocks.BlockData;
using OurCraft.TerrainGeneration.Data;
using OurCraft.TerrainGeneration.SurfaceFeatures;

namespace OurCraft.TerrainGeneration.Registries
{
    //contains all surface features in a feature map
    public static class SurfaceFeatureRegistry
    {
        static readonly Dictionary<string, SurfaceFeature> featureMap = [];      
        public static int Count => featureMap.Count;

        //loads all surface features, put surface features you want in game here
        public static void InitSurfaceFeatures(string rootFolder)
        {
            string[] files = Directory.GetFiles(rootFolder, "*.json", SearchOption.AllDirectories);

            foreach (string file in files) RegisterFeature(file);         
        }

        //finds correct surface feature and then registers it to surface feature registry
        public static void RegisterFeature(string fileName)
        {
            if (fileName.Contains("OakTree"))        { OakTreeJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("MegaSpruceTree")) { MegaSpruceTreeJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("SpruceTree"))     { SpruceTreeJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("Log"))            { FallenLogJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("Bush"))           { BushJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("Boulder"))        { BoulderJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("Cactus"))         { CactusJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("Plant"))          { PlantJson.LoadJsonConfig(fileName); return; }
            if (fileName.Contains("JungleTree"))     { JungleTreeJson.LoadJsonConfig(fileName); return; }
        }

        //tries to get a feature, if not found returns empty feature
        public static SurfaceFeature GetFeature(string name)
        {
            if (featureMap.TryGetValue(name, out var feature)) return feature;

            Console.WriteLine($"[SurfaceFeatureRegistry] Warning: Feature '{name}' not found!");
            return new Plant(Block.AIR, Block.AIR, Block.AIR); //empty surface feature
        }

        //adds a new feature to the feature map
        public static void AddFeature(SurfaceFeature feature, string name)
        {
            featureMap.TryAdd(name, feature);
        }
    }
}