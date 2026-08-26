using OurCraft.Blocks.BlockData;
using OurCraft.Utility;
using OurCraft.World.WorldData;

namespace OurCraft.World.WorldGeneration.MeshBuilding
{
    //helper to track subchunk sides
    public enum SubchunkSideOcclusion
    { 
        PosX, PosY, PosZ,
        NegX, NegY, NegZ,
    }

    //contains helpers for checking if the side of subchunks are occluded or not
    public static class SubChunkOccluder
    {
        //chunk constants
        public const int CHUNK_WIDTH = WorldConstants.CHUNK_WIDTH;
        public const int SUBCHUNK_SIZE = WorldConstants.SUBCHUNK_SIZE_IN_BLOCKS;

        //assigns each direction of subchunk side visibility
        public static void GetSubChunkOcclusion(SubChunk sub, ChunkSectionNeighbors nc)
        {
            sub.occlusionMask.posX = GetSubChunkSideOcclusion(SubchunkSideOcclusion.PosX, sub, nc);
            sub.occlusionMask.negX = GetSubChunkSideOcclusion(SubchunkSideOcclusion.NegX, sub, nc);

            sub.occlusionMask.posY = GetSubChunkSideOcclusion(SubchunkSideOcclusion.PosY, sub, nc);
            sub.occlusionMask.negY = GetSubChunkSideOcclusion(SubchunkSideOcclusion.NegY, sub, nc);

            sub.occlusionMask.posZ = GetSubChunkSideOcclusion(SubchunkSideOcclusion.PosZ, sub, nc);
            sub.occlusionMask.negZ = GetSubChunkSideOcclusion(SubchunkSideOcclusion.NegZ, sub, nc);
        }

        //gets a specific side of subchunk occlusion
        public static bool GetSubChunkSideOcclusion(SubchunkSideOcclusion side, SubChunk sub, ChunkSectionNeighbors nc)
        {
            int startX = 0;
            int startY = sub.ChunkYPos * SUBCHUNK_SIZE;
            int startZ = 0;

            //the two axes that make up the face.
            return side switch
            {
                SubchunkSideOcclusion.PosX => SubPosXBlocked(nc, startX, startY, startZ),
                SubchunkSideOcclusion.NegX => SubNegXBlocked(nc, startX, startY, startZ),
                SubchunkSideOcclusion.PosY => SubPosYBlocked(nc, startX, startY, startZ),
                SubchunkSideOcclusion.NegY => SubNegYBlocked(nc, startX, startY, startZ),
                SubchunkSideOcclusion.PosZ => SubPosZBlocked(nc, startX, startY, startZ),
                SubchunkSideOcclusion.NegZ => SubNegZBlocked(nc, startX, startY, startZ),
                _ => false,
            };
        }

        //checks if the positive x direction of a subchunk is fully blocked
        public static bool SubPosXBlocked(ChunkSectionNeighbors nc, int startX, int startY, int startZ)
        {
            int offsetX = 1;
            for (int y = 0; y < SUBCHUNK_SIZE; y++)
            {
                for (int z = 0; z < SUBCHUNK_SIZE; z++)
                {
                    int x = startX + SUBCHUNK_SIZE - 1;
                    BlockState neighbor = ChunkNeighborHelpers.GetNeighborBlock(x, startY + y, startZ + z, offsetX, 0, 0, nc);
                    if (!neighbor.BlockShape.IsFullOpaqueBlock) return false;
                }
            }
            return true;
        }

        //checks if the negative x direction of a subchunk is fully blocked
        public static bool SubNegXBlocked(ChunkSectionNeighbors nc, int startX, int startY, int startZ)
        {
            int offsetX = -1;
            for (int y = 0; y < SUBCHUNK_SIZE; y++)
            {
                for (int z = 0; z < SUBCHUNK_SIZE; z++)
                {
                    int x = startX;
                    BlockState neighbor = ChunkNeighborHelpers.GetNeighborBlock(x, startY + y, startZ + z, offsetX, 0, 0, nc);
                    if (!neighbor.BlockShape.IsFullOpaqueBlock) return false;
                }
            }
            return true;
        }

        //checks if the positive y direction of a subchunk is fully blocked
        public static bool SubPosYBlocked(ChunkSectionNeighbors nc, int startX, int startY, int startZ)
        {
            int offsetY = 1;
            for (int x = 0; x < SUBCHUNK_SIZE; x++)
            {
                for (int z = 0; z < SUBCHUNK_SIZE; z++)
                {
                    int y = startY + SUBCHUNK_SIZE - 1;
                    BlockState neighbor = ChunkNeighborHelpers.GetNeighborBlock(startX + x, y, startZ + z, 0, offsetY, 0, nc);
                    if (!neighbor.BlockShape.IsFullOpaqueBlock) return false;
                }
            }
            return true;
        }

        //checks if the negative y direction of a subchunk is fully blocked
        public static bool SubNegYBlocked(ChunkSectionNeighbors nc, int startX, int startY, int startZ)
        {
            int offsetY = -1;
            for (int x = 0; x < SUBCHUNK_SIZE; x++)
            {
                for (int z = 0; z < SUBCHUNK_SIZE; z++)
                {
                    int y = startY;
                    BlockState neighbor = ChunkNeighborHelpers.GetNeighborBlock(startX + x, y, startZ + z, 0, offsetY, 0, nc);
                    if (!neighbor.BlockShape.IsFullOpaqueBlock) return false;
                }
            }
            return true;
        }

        //checks if the positive z direction of a subchunk is fully blocked
        public static bool SubPosZBlocked(ChunkSectionNeighbors nc, int startX, int startY, int startZ)
        {
            int offsetZ = 1;
            for (int x = 0; x < SUBCHUNK_SIZE; x++)
            {
                for (int y = 0; y < SUBCHUNK_SIZE; y++)
                {
                    int z = startZ + SUBCHUNK_SIZE - 1;
                    BlockState neighbor = ChunkNeighborHelpers.GetNeighborBlock(startX + x, startY + y, z, 0, 0, offsetZ, nc);
                    if (!neighbor.BlockShape.IsFullOpaqueBlock) return false;
                }
            }
            return true;
        }

        //checks if the negative z direction of a subchunk is fully blocked
        public static bool SubNegZBlocked(ChunkSectionNeighbors nc, int startX, int startY, int startZ)
        {
            int offsetZ = -1;
            for (int x = 0; x < SUBCHUNK_SIZE; x++)
            {
                for (int y = 0; y < SUBCHUNK_SIZE; y++)
                {
                    int z = startZ;
                    BlockState neighbor = ChunkNeighborHelpers.GetNeighborBlock(startX + x, startY + y, z, 0, 0, offsetZ, nc);
                    if (!neighbor.BlockShape.IsFullOpaqueBlock) return false;
                }
            }
            return true;
        }
    }
}