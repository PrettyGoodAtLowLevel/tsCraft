using OpenTK.Mathematics;
using OurCraft.TerrainGeneration.StructureInfo;
using OurCraft.Utility;
using OurCraft.World.WorldData;
using OurCraft.World.WorldGeneration.TerrainGen;
using OurCraft.TerrainGeneration.Data;
using OurCraft.Blocks.BlockInfo;

namespace OurCraft.TerrainGeneration.Structures
{
    //very basic village implementation
    public class BasicVillage : Structure
    {
        public int maxSlope = 20;
        public int minY = 128;
        public int maxHouseSlope = 2;

        public int houseSize = 9;
        public int farmSize = 9;

        //decently strict placement rules
        public override bool CanPlaceStructure(Vector3i startPos)
        {
            int centerHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X, startPos.Z, out _);
            int cornerHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X + relativeSize / 2, startPos.Z + relativeSize / 2, out _);
            int endCornerHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X - relativeSize / 2, startPos.Z - relativeSize / 2, out _);

            int posXHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X + relativeSize / 2, startPos.Z, out _);
            int negXHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X - relativeSize / 2, startPos.Z, out _);
            int posZHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X, startPos.Z + relativeSize / 2, out _);
            int negZHeight = OverworldGenerator.GetTrueTerrainHeight(startPos.X, startPos.Z - relativeSize / 2, out _);

            if (Math.Abs(centerHeight - cornerHeight) > maxSlope) return false;
            if (Math.Abs(endCornerHeight - centerHeight) > maxSlope) return false;
            if (Math.Abs(posXHeight - negXHeight) > maxSlope) return false;
            if (Math.Abs(posZHeight - negZHeight) > maxSlope) return false;

            if (cornerHeight < minY || centerHeight < minY || endCornerHeight < minY ||
            posXHeight < minY || posZHeight < minY || negZHeight < minY || negXHeight < minY) return false;

            return true;
        }

        //creates all houses and prepares terrain
        public override void PlaceStructureInChunk(StructureStart structureStart, Chunk chunk)
        {
            Random rng = new Random(structureStart.Seed << 22);

            TerrainPreparer.BuildSmoothRoad(chunk, structureStart.StartPos, 4, 60, StructureRotationType.NORTH, BlockRegistry.GetDefaultBlockState("Gravel Block"));
            TerrainPreparer.BuildSmoothRoad(chunk, structureStart.StartPos + new Vector3i(-28, 0, 28), 4, 60, StructureRotationType.EAST, BlockRegistry.GetDefaultBlockState("Gravel Block"));

            PlaceBuildings(structureStart, chunk, rng);
        }

        //places random houses and farms
        public void PlaceBuildings(StructureStart structureStart, Chunk chunk, Random rng)
        {
            PlacePiece(structureStart.StartPos + new Vector3i(5, 0, 0), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.EAST);
            PlacePiece(structureStart.StartPos + new Vector3i(-9, 0, 0), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.WEST);

            PlacePiece(structureStart.StartPos + new Vector3i(5, 0, 15), farmSize, farmSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.EAST);
            PlacePiece(structureStart.StartPos + new Vector3i(-9, 0, 15), farmSize, farmSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.WEST);

            PlacePiece(structureStart.StartPos + new Vector3i(5, 0, 35), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.EAST);
            PlacePiece(structureStart.StartPos + new Vector3i(-9, 0, 35), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.WEST);

            PlacePiece(structureStart.StartPos + new Vector3i(5, 0, 50), farmSize, farmSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.EAST);
            PlacePiece(structureStart.StartPos + new Vector3i(-9, 0, 50), farmSize, farmSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.WEST);

            PlacePiece(structureStart.StartPos + new Vector3i(25, 0, 19), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.NORTH);
            PlacePiece(structureStart.StartPos + new Vector3i(-25, 0, 33), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.SOUTH);

            PlacePiece(structureStart.StartPos + new Vector3i(-25, 0, 19), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.NORTH);
            PlacePiece(structureStart.StartPos + new Vector3i(25, 0, 33), houseSize, houseSize, chunk, GetRandomPiece(structureStart, rng), StructureRotationType.SOUTH);
        }

        //tries to place a piece in the terrain for the village
        public void PlacePiece(Vector3i position, int width, int depth, Chunk chunk, string piece, StructureRotationType rot)
        {
            int yPos = OverworldGenerator.GetTrueTerrainHeight(position.X, position.Z, out _);
            int yPos2 = OverworldGenerator.GetTrueTerrainHeight(position.X + width, position.Z + depth, out _);
            int finalY = Math.Max(yPos, yPos2);

            if (Math.Abs(yPos - yPos2) > maxHouseSlope) return;
            if (finalY < minY) return;

            TerrainPreparer.BuildNaturalSupport(chunk, position, finalY, width, depth, rot);
            StructurePlacer.PlacePieceInChunk(position, finalY, piece, chunk, rot);
        }

        //gets random structure piece file in a determinstic way
        public string GetRandomPiece(StructureStart structureStart, Random rng)
        {
            int randomNumber = rng.Next(structurePieces.Count);
            return $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/" + structureStart.Structure.structurePieces[randomNumber].fileReference;
        }
    }
}
