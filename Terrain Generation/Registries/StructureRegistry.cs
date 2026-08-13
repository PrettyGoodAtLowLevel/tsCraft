using OurCraft.Terrain_Generation.Data;
using OurCraft.Terrain_Generation.Structures;

namespace OurCraft.Terrain_Generation.Registries
{
    //contains all structures loaded in the game
    public static class StructureRegistry
    {
        static readonly Dictionary<string, Structure> structureMap = [];

        //loads all structures
        public static void InitStructures(string rootFolder)
        {
            string[] files = Directory.GetFiles(rootFolder, "*.json", SearchOption.AllDirectories);
            foreach (string file in files)
            {
                Structure.RegisterStructure(file);
            }
        }

        //attempts to get a structure
        public static Structure GetStructure(string name)
        {
            if (structureMap.TryGetValue(name, out var structure)) return structure;

            Console.WriteLine($"[StructureRegistry] Warning: Structure '{name}' not found!");
            return new BasicStructure(); //empty structure
        }

        public static void AddStructure(Structure structure, string name)
        {
            structureMap.TryAdd(name, structure);
        }

        //gets all structures for world gen
        public static IEnumerable<Structure> GetAllStructures()
        {
            return structureMap.Values;
        }
    }
}