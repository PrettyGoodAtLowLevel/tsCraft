using OpenTK.Mathematics;
using OurCraft.TerrainGeneration.Noise;
using OurCraft.TerrainGeneration.StructureInfo;
using OurCraft.Utils;
using OurCraft.World.WorldData;
using OurCraft.World.WorldGeneration.TerrainGen;
using OurCraft.TerrainGeneration.Data;

namespace OurCraft.TerrainGeneration.Structures
{
    //basic dungeon implementation
    public class BasicDungeon : Structure
    {
        //only cannot place dungeon in large caves
        public override bool CanPlaceStructure(Vector3i startPos)
        {
            NoiseRegion center = OverworldGenerator.GetTerrainRegion(startPos.X, startPos.Z);
            return center.caveAmp < 2.5f && center.heightOffset > 110;
        }

        //places random walk dungeon with rooms and hallways
        public override void PlaceStructureInChunk(StructureStart structureStart, Chunk chunk)
        {
            Random rng = new Random(structureStart.Seed << 17);

            string chamber = $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/" + structureStart.Structure.structurePieces[0].fileReference;
            string hallwayZ = $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/" + structureStart.Structure.structurePieces[1].fileReference;
            string hallwayX = $"{FileConstants.WORLD_GEN_DATA_PATH}/Structures/" + structureStart.Structure.structurePieces[2].fileReference;
            int y = Math.Min(30, rng.Next(100));

            const int RoomSpacing = 18;
            const int HallOffset = 10;
            const int MaxRooms = 20;

            Queue<Vector2i> frontier = new();
            HashSet<Vector2i> visited = new();

            Vector2i start = new Vector2i(0, 0);

            frontier.Enqueue(start);
            visited.Add(start);

            while (frontier.Count > 0 && visited.Count < MaxRooms)
            {
                Vector2i current = frontier.Dequeue();
                Vector3i worldPos = structureStart.StartPos + new Vector3i(current.X * RoomSpacing, 0, current.Y * RoomSpacing);

                //place room
                StructurePlacer.PlacePieceInChunk(worldPos, y, chamber, chunk);

                TryExpand(new Vector2i(0, 1), hallwayZ);
                TryExpand(new Vector2i(0, -1), hallwayZ);
                TryExpand(new Vector2i(1, 0), hallwayX);
                TryExpand(new Vector2i(-1, 0), hallwayX);

                void TryExpand(Vector2i dir, string hallwayFile)
                {
                    //60% chance to create a connection
                    if (rng.NextDouble() > 0.6) return;
                    Vector2i next = current + dir;

                    if (visited.Contains(next)) return;

                    visited.Add(next);
                    frontier.Enqueue(next);
                    Vector3i hallPos = worldPos;

                    if (dir.X == 1) hallPos += new Vector3i(HallOffset, 0, 2);
                    else if (dir.X == -1) hallPos += new Vector3i(-8, 0, 2);
                    else if (dir.Y == 1) hallPos += new Vector3i(2, 0, HallOffset);
                    else hallPos += new Vector3i(2, 0, -8);

                    StructurePlacer.PlacePieceInChunk(hallPos, y, hallwayFile, chunk);
                }
            }
        }
    }
}