using OpenTK.Mathematics;
using OurCraft.Terrain_Generation.Registries;
using OurCraft.Terrain_Generation.Structures;
using OurCraft.World.WorldData;
using OurCraft.Terrain_Generation.StructureInfo;

namespace OurCraft.Terrain_Generation.Data
{
    //empty for now since i dont have proper structure save system
    //boilerplate class
    public abstract class Structure
    {
        //max distance between structures = 512 chunks, min = 8 chunks
        public const int MAX_CELL_SIZE = 8192;
        public const int MIN_CELL_SIZE = 128;

        public int relativeSize = 32;
        public int cellSize = MIN_CELL_SIZE;
        public int cellChance = 2; //1/2 chance of spawning per cell

        public string name = "Unknown Structure";
        public StructurePlacementType placementType = StructurePlacementType.OnSurface;
        public List<StructureSchematic> structurePieces = [];

        public Structure() { }

        //loads a structure into the structure registry
        public static void RegisterStructure(string fileName)
        {
            StructureJson json = StructureJson.LoadConfig(fileName);
            Structure structure;

            if (json.Type.Equals("BasicDungeon")) structure = new BasicDungeon();
            else if (json.Type.Equals("BasicVillage")) structure = new BasicVillage();
            else structure = new BasicStructure();

            structure.name = json.Name;
            structure.cellSize = Math.Clamp(json.CellSize, MIN_CELL_SIZE, MAX_CELL_SIZE);
            structure.cellChance = json.CellChance;
            structure.relativeSize = json.RelativeSize;
            structure.placementType = (StructurePlacementType)Enum.Parse(typeof(StructurePlacementType), json.PlacementType);

            foreach(var piece in json.StructureFiles)
            {
                StructureSchematic structurePiece = new StructureSchematic();
                structurePiece.fileReference = piece;
                structure.structurePieces.Add(structurePiece);
            }

            StructureRegistry.AddStructure(structure, structure.name);
        }

        //each structure determines its conditions for being able to be placed
        public virtual bool CanPlaceStructure(Vector3i startPos) { return true; }

        //each structure determines how its placed in the world, default method places first structure randomly
        public virtual void PlaceStructureInChunk(StructureStart structureStart, Chunk chunk) {  }
    }
}