using OurCraft.Utils;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace OurCraft.Graphics.EntityRendering.ModelLoading
{
    //root of all blockbench json files, contains geometry array
    public class GeoRoot
    {
        private static readonly string geoFilePath = FileConstants.ASSETS_PATH + "EntityModels/";

        [JsonPropertyName("minecraft:geometry")]
        public GeoGeometry[]? MinecraftGeometry { get; set; }

        //loads a blockbench json file and returns the root object
        public static GeoRoot? LoadGeo(string fileName)
        {
            string json = File.ReadAllText(geoFilePath + fileName);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            GeoRoot? root = JsonSerializer.Deserialize<GeoRoot>(json, options);

            return root;
        }
    }

    //contains description and bones array, which contains cubes
    public class GeoGeometry
    {
        public GeoDescription? description { get; set; }
        public GeoBone[]? bones { get; set; }
    }

    //contains texture width and height
    public class GeoDescription
    {
        public int texture_width { get; set; } = 0;
        public int texture_height { get; set; } = 0;
    }

    //bone pivot -> contains name, parent, pivot, rotation, and cubes array
    public class GeoBone
    {
        public string name { get; set; } = "";
        public string parent { get; set; } = "";
        public float[]? pivot { get; set; }
        public float[]? rotation { get; set; }
        public GeoCube[]? cubes { get; set; }
    }

    //renderable cube -> contains origin, size, uv, pivot, rotation, and inflate
    public class GeoCube
    {
        public float[]? origin { get; set; }
        public float[]? size { get; set; }
        public object? uv { get; set; }
        public float[]? pivot { get; set; }
        public float[]? rotation { get; set; }
        public float inflate { get; set; }
    }
}