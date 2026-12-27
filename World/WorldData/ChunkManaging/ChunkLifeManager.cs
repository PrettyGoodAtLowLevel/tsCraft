using OpenTK.Mathematics;
using OurCraft.Utils;
using OurCraft.World.WorldGeneration;

namespace OurCraft.World.WorldData.ChunkManaging
{
    //manages deleting, creating, remeshing, and marking chunks dirty
    public static class ChunkLifeManager
    {
        //queues a chunk for the next stage chunk generation
        public static void GenerateChunk(ChunkCoord coord, ChunkManager world)
        {
            if (!world.ChunkMap.ContainsKey(coord))
            {
                world.ChunkMap.TryAdd(coord, new Chunk(coord));
                world.terrainGenerationQueue.Enqueue(coord);
            }
            else
            {
                Chunk? chunk = world.GetChunk(coord);
                if (chunk == null || chunk.Deleted() || ChunkDataHelper.ChunkOutOfWorldDistance(coord, world)) return;

                if (chunk.GetState() == ChunkState.Initialized)
                {
                    world.terrainGenerationQueue.Enqueue(coord);
                    return;
                }
                if (chunk.GetState() == ChunkState.Terrain_Set && !ChunkDataHelper.ChunkOutOfRenderDistance(coord, world))
                {
                    world.structurePlacementQueue.Enqueue(coord);
                    return;
                }
                if (chunk.GetState() == ChunkState.Structures_Placed && !ChunkDataHelper.ChunkOutOfRenderDistance(coord, world))
                {
                    world.lightPropagationQueue.Enqueue(coord);
                    return;
                }
                if (chunk.GetState() == ChunkState.Lit && !ChunkDataHelper.ChunkOutOfRenderDistance(coord, world))
                {
                    world.meshGenerationQueue.Enqueue(coord);
                    return;
                }
            }
        }

        //fully deletes a chunk
        public static void DeleteChunk(ChunkCoord coord, ChunkManager world, bool ignoreDistCheck = false, bool removeFromChunkMap = true)
        {
            Chunk? chunk = world.GetChunk(coord);
            if (chunk == null) return;

            ChunkState oldState = chunk.GetState();           
            if (ignoreDistCheck || ChunkDataHelper.ChunkOutOfWorldDistance(coord, world))
            {               
                chunk.MarkForDeletion();
                if (oldState == ChunkState.Render_Ready) chunk.DeleteGpuMesh();               
                world.RemoveChunkFromRegion(chunk);
                if (removeFromChunkMap) world.ChunkMap.Remove(coord, out _);             
            }
        }

        //only deletes the mesh of a chunk
        public static void DeleteChunkMesh(ChunkCoord coord, ChunkManager world)
        {
            Chunk? chunk = world.GetChunk(coord);
            if (chunk == null || chunk.Deleted()) return;

            if (ChunkDataHelper.ChunkOutOfRenderDistance(coord, world))
            {
                if (chunk.GetState() == ChunkState.Render_Ready) chunk.DeleteGpuMesh();
                if (chunk.IsLit()) chunk.SetState(ChunkState.Lit);
            }
        }

        //marks a block position as dirty and marks all chunks touching that block position as dirty
        public static void MarkPosDirty(Vector3i pos, Chunk chunk, ChunkManager world)
        {
            const int c = WorldConstants.CHUNK_WIDTH - 1;

            int gx = pos.X;
            int gy = pos.Y;
            int gz = pos.Z;

            int lx = gx & c;
            int lz = gz & c;
            int ly = gy; //y is already chunk-local
            chunk.changes.Add(ly);
            ChunkCoord cc = chunk.ChunkPos;

            Chunk? right = world.GetChunk(new ChunkCoord(cc.X + 1, cc.Z));
            Chunk? left = world.GetChunk(new ChunkCoord(cc.X - 1, cc.Z));
            Chunk? front = world.GetChunk(new ChunkCoord(cc.X, cc.Z + 1));
            Chunk? back = world.GetChunk(new ChunkCoord(cc.X, cc.Z - 1));

            Chunk? rightFront = world.GetChunk(new ChunkCoord(cc.X + 1, cc.Z + 1));
            Chunk? rightBack = world.GetChunk(new ChunkCoord(cc.X + 1, cc.Z - 1));
            Chunk? leftFront = world.GetChunk(new ChunkCoord(cc.X - 1, cc.Z + 1));
            Chunk? leftBack = world.GetChunk(new ChunkCoord(cc.X - 1, cc.Z - 1));

            //x neighbors
            if (lx == 0 && left != null) left.changes.Add(ly);
            if (lx == c && right != null) right.changes.Add(ly);

            //z neighbors
            if (lz == 0 && back != null) back.changes.Add(ly);
            if (lz == c && front != null) front.changes.Add(ly);

            //corners
            if (lx == 0 && lz == 0 && leftBack != null) leftBack.changes.Add(ly);
            if (lx == 0 && lz == c && leftFront != null) leftFront.changes.Add(ly);
            if (lx == c && lz == 0 && rightBack != null) rightBack.changes.Add(ly);
            if (lx == c && lz == c && rightFront != null) rightFront.changes.Add(ly);
        }

        //tries to update neighbor chunks when a chunk finishes lighting
        public static void UpdateNeighborChunks(ChunkCoord coord, ChunkManager world)
        {
            //get chunks and update them if already built
            ChunkCoord left, right, front, back, c1, c2, c3, c4;
            left = new ChunkCoord(coord.X - 1, coord.Z);
            right = new ChunkCoord(coord.X + 1, coord.Z);
            front = new ChunkCoord(coord.X, coord.Z + 1);
            back = new ChunkCoord(coord.X, coord.Z - 1);
            c1 = new ChunkCoord(coord.X - 1, coord.Z - 1);
            c2 = new ChunkCoord(coord.X + 1, coord.Z - 1);
            c3 = new ChunkCoord(coord.X - 1, coord.Z + 1);
            c4 = new ChunkCoord(coord.X + 1, coord.Z + 1);
            ChunkCoord[] chunks = [left, right, front, back, c1, c2, c3, c4];

            //get all neighbors and try to remesh them if they are valid and can be remeshed
            foreach (var chunkNeighbor in chunks)
                if (ChunkDataHelper.CanBeRemeshed(chunkNeighbor, world))
                {
                    Chunk? chunk = world.GetChunk(chunkNeighbor);
                    if (chunk == null || chunk.Deleted()) continue;

                    chunk.needsRemesh = true;
                    if (!world.meshGenerationQueue.Enqueue(chunkNeighbor))
                        world.remeshGenerationQueue.Enqueue(chunkNeighbor);
                }               
        }

        //tries to remesh a chunk
        public static void RemeshChunk(Chunk? chunk, ChunkManager world)
        {
            Chunk? left, right, back, front, c1, c2, c3, c4;
            ChunkCoord coord;

            if (chunk != null) coord = chunk.ChunkPos;
            else return;
            if (!chunk.Modifiyable()) return;
            if (chunk.changes.Count == 0) return;

            int chunkX = coord.X;
            int chunkZ = coord.Z;

            left = world.GetChunk(new ChunkCoord(chunkX - 1, chunkZ));
            right = world.GetChunk(new ChunkCoord(chunkX + 1, chunkZ));
            front = world.GetChunk(new ChunkCoord(chunkX, chunkZ + 1));
            back = world.GetChunk(new ChunkCoord(chunkX, chunkZ - 1));

            c1 = world.GetChunk(new ChunkCoord(coord.X - 1, coord.Z - 1));
            c2 = world.GetChunk(new ChunkCoord(coord.X + 1, coord.Z - 1));
            c3 = world.GetChunk(new ChunkCoord(coord.X - 1, coord.Z + 1));
            c4 = world.GetChunk(new ChunkCoord(coord.X + 1, coord.Z + 1));

            ChunkBuilder.RemeshChunk(chunk, left, right, front, back, c1, c2, c3, c4);
        }
    }
}