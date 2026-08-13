using OpenTK.Mathematics;
using OurCraft.Terrain_Generation.StructureInfo;
using OurCraft.Utility;
using OurCraft.World.WorldData;
using OurCraft.World.WorldGeneration.Terrain_Gen;
using OurCraft.Terrain_Generation.Data;

namespace OurCraft.Terrain_Generation.Structures
{
    //basic one structure piece structure
    public class BasicStructure : Structure
    {
        //each structure determines its conditions for being able to be placed
        public override bool CanPlaceStructure(Vector3i startPos)
        {
            int centerHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X, startPos.Z, out _);
            int cornerHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X + relativeSize, startPos.Z + relativeSize, out _);

            if (Math.Abs(centerHeight - cornerHeight) > 4) return false;
            if (cornerHeight < 130 || centerHeight < 130) return false;

            return true;
        }

        //each structure determines how its placed in the world, default method places first structure randomly
        public override void PlaceStructureInChunk(StructureStart structureStart, Chunk chunk)
        {
            int seed = structureStart.Seed;
            Random rng = new Random(seed << 31);

            string filePath = structureStart.Structure.structurePieces[0] != null ? structureStart.Structure.structurePieces[0].fileReference : "";
            if (filePath == string.Empty) return;
            filePath = $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/" + filePath;

            StructureRotationType rot = (StructureRotationType)rng.Next(4);
            int yPosition = (int)OverworldGenerator.GetTrueTerrainHeight(structureStart.StartPos.X, structureStart.StartPos.Z, out _);
            TerrainPreparer.BuildNaturalSupport(chunk, structureStart.StartPos, yPosition, 10, 10, rot);
            StructurePlacer.PlacePieceInChunk(structureStart.StartPos, yPosition, filePath, chunk, rot);
        }
    }
}
