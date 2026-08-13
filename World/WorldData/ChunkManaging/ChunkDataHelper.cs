namespace OurCraft.World.WorldData.ChunkManaging
{
    //contains helpers for seeing if we can work with chunks or not
    public static class ChunkDataHelper
    {
        //checks if a chunk is too far away from player and should be unrendered
        public static bool ChunkOutOfRenderDistance(ChunkCoord coord, ChunkManager cm)
        {
            ChunkCoord playerChunk = cm.GetPlayerChunk();
            return Math.Abs(coord.Z - playerChunk.Z) > cm.RenderDistance || Math.Abs(coord.X - playerChunk.X) > cm.RenderDistance;
        }

        //checks if a chunk is too far away from a player and should be deleted
        public static bool ChunkOutOfWorldDistance(ChunkCoord coord, ChunkManager cm)
        {
            ChunkCoord playerChunk = cm.GetPlayerChunk();
            return Math.Abs(coord.Z - playerChunk.Z) > cm.WorldDistance || Math.Abs(coord.X - playerChunk.X) > cm.WorldDistance;
        }

        //checks if a chunk can structure place, light, or mesh
        public static bool ChunkWorkable(ChunkCoord coord, ChunkManager cm)
        {
            Chunk? thisChunk = cm.GetChunk(coord);
            return thisChunk != null && thisChunk.TerrainSet() && !ChunkOutOfRenderDistance(coord, cm);
        }

        //checks if a chunk has neighbors with voxel data around them
        public static bool ChunkHasNeighbors(ChunkCoord coord, ChunkManager cm)
        {
            //get this chunk and adjacent chunks
            Chunk? thisChunk, left, right, back, front;
            thisChunk = cm.GetChunk(coord);
            left = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z));
            right = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z));
            front = cm.GetChunk(new ChunkCoord(coord.X, coord.Z + 1));
            back = cm.GetChunk(new ChunkCoord(coord.X, coord.Z - 1));

            //if chunks dont exist or dont have block data, then back out
            if (thisChunk == null || left == null || right == null || front == null || back == null) return false;
            if (!thisChunk.TerrainSet() || !left.TerrainSet() || !right.TerrainSet() || !front.TerrainSet() || !back.TerrainSet()) return false;

            //get corners as well
            Chunk? backLeft, backRight, frontLeft, frontRight;
            backLeft = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z - 1));
            backRight = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z - 1));
            frontLeft = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z + 1));
            frontRight = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z + 1));

            if (backLeft == null || backRight == null || frontLeft == null || frontRight == null) return false;
            if (!backLeft.TerrainSet() || !backRight.TerrainSet() || !frontLeft.TerrainSet() || !frontRight.TerrainSet()) return false;

            return true;
        }

        //checks if a chunk can be remeshed by the remesh queue, not by the player
        public static bool CanBeRemeshed(ChunkCoord coord, ChunkManager cm)
        {
            Chunk? chunk = cm.GetChunk(coord);
            if (chunk == null || chunk.Deleted()) return false;
            ChunkState state = chunk.GetState();

            if (state != ChunkState.Render_Ready && state != ChunkState.Mesh_Built) return false;
            if (ChunkOutOfRenderDistance(chunk.ChunkPos, cm)) return false;

            Chunk? left, right, back, front;
            left = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z));
            right = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z));
            front = cm.GetChunk(new ChunkCoord(coord.X, coord.Z + 1));
            back = cm.GetChunk(new ChunkCoord(coord.X, coord.Z - 1));

            //if chunks dont exist or dont have block data, then back out
            if (left == null || right == null || front == null || back == null) return false;
            if (!left.IsLit() || !right.IsLit() || !front.IsLit() || !back.IsLit()) return false;

            //get corners as well
            Chunk? backLeft, backRight, frontLeft, frontRight;
            backLeft = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z - 1));
            backRight = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z - 1));
            frontLeft = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z + 1));
            frontRight = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z + 1));

            if (backLeft == null || backRight == null || frontLeft == null || frontRight == null) return false;
            if (!backLeft.IsLit() || !backRight.IsLit() || !frontLeft.IsLit() || !frontRight.IsLit()) return false;

            return true;
        }

        //checks if a chunk has neighbors and is in range of random tick
        public static bool ChunkRandomTickable(ChunkCoord coord, ChunkManager cm)
        {
            //get this chunk and adjacent chunks
            Chunk? thisChunk, left, right, back, front;
            thisChunk = cm.GetChunk(coord);
            left = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z));
            right = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z));
            front = cm.GetChunk(new ChunkCoord(coord.X, coord.Z + 1));
            back = cm.GetChunk(new ChunkCoord(coord.X, coord.Z - 1));

            //if chunks dont exist or dont have block data, then back out
            if (thisChunk == null || left == null || right == null || front == null || back == null) return false;
            if (!thisChunk.Modifiyable() || !left.Modifiyable() ||
            !right.Modifiyable() || !front.Modifiyable() || !back.Modifiyable()) return false;

            //get corners as well
            Chunk? backLeft, backRight, frontLeft, frontRight;
            backLeft = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z - 1));
            backRight = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z - 1));
            frontLeft = cm.GetChunk(new ChunkCoord(coord.X - 1, coord.Z + 1));
            frontRight = cm.GetChunk(new ChunkCoord(coord.X + 1, coord.Z + 1));

            if (backLeft == null || backRight == null || frontLeft == null || frontRight == null) return false;
            if (!backLeft.Modifiyable() || !backRight.Modifiyable()
            || !frontLeft.Modifiyable() || !frontRight.Modifiyable()) return false;

            return true;
        }
    }
}