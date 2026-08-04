using OurCraft.Utility;
using System.Text.Json;

namespace OurCraft.Terrain_Generation.StructureInfo
{
    //represents a complex structure in json
    public class StructureJson
    {
        public string Type { get; set; } = "Structure";
        public string PlacementType { get; set; } = "Surface";
        public string Name { get; set; } = "";
        public int CellSize { get; set; } = 128;
        public int CellChance { get; set; } = 2;
        public int RelativeSize { get; set; } = 32;
        public string[] StructureFiles { get; set; } = [];

        //loads json config into c# object
        public static StructureJson LoadConfig(string fileName)
        {
            string filePath = FileConstants.WORLD_GEN_DATA_PATH + "StructureJsons/";
            string path = filePath + fileName;
            string json = File.ReadAllText(path);

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = JsonSerializer.Deserialize<StructureJson>(json, options);

            if (result == null)
            {
                Console.WriteLine($"Structure '{fileName}' not found!");
                return new();
            }

            return result;
        }
    }
}
