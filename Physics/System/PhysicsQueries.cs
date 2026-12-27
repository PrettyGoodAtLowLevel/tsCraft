using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Physics.System
{
    //contains methods for querying physics data, like raycasting, overlap sphere, etc
    public static class PhysicsQueries
    {
        public static double BroadphaseCellSize = 4.0f;
        private static readonly List<PhysicsObj> overlapResults = [];

        //checks for all physics objects that overlap a box, returns a list of them
        public static List<PhysicsObj> OverlapBox(Vector3d center, Vector3d halfExtents)
        {
            overlapResults.Clear();
            AABB query = new AABB(center - halfExtents, center + halfExtents);

            int minCellX = ToCell(query.min.X);
            int maxCellX = ToCell(query.max.X);

            int minCellZ = ToCell(query.min.Z);
            int maxCellZ = ToCell(query.max.Z);
            HashSet<PhysicsObj> localSeen = new();

            for (int x = minCellX; x <= maxCellX; x++)
            {
                for (int z = minCellZ; z <= maxCellZ; z++)
                {
                    if (!EntityPhysicsResolver.TryGetCell(x, z, out var bucket)) continue;

                    foreach (PhysicsObj body in bucket)
                    {
                        if (!localSeen.Add(body)) continue;
                        if (body.noClip) continue;

                        AABB bodyBox = AABBHelpers.GetAABB(body.position, body.boundsMin, body.boundsMax);
                        if (Intersects(query, bodyBox)) overlapResults.Add(body);
                    }
                }
            }

            return overlapResults;
        }

        //checks for all physics objects that overlap a sphere, returns a list of them
        public static List<PhysicsObj> OverlapSphere(Vector3d center, double radius)
        {
            overlapResults.Clear();
            AABB query = new AABB(center - new Vector3d(radius), center + new Vector3d(radius));

            int minCellX = ToCell(query.min.X);
            int maxCellX = ToCell(query.max.X);

            int minCellZ = ToCell(query.min.Z);
            int maxCellZ = ToCell(query.max.Z);

            HashSet<PhysicsObj> localSeen = new();
            double radiusSq = radius * radius;

            for (int x = minCellX; x <= maxCellX; x++)
            {
                for (int z = minCellZ; z <= maxCellZ; z++)
                {
                    if (!EntityPhysicsResolver.TryGetCell(x, z, out var bucket)) continue;

                    foreach (PhysicsObj body in bucket)
                    {
                        if (!localSeen.Add(body)) continue;
                        if (body.noClip) continue;

                        AABB bodyBox = AABBHelpers.GetAABB(body.position, body.boundsMin, body.boundsMax);
                        if (!SphereIntersectsAABB(center, radiusSq, bodyBox)) continue;
                        overlapResults.Add(body);
                    }
                }
            }

            return overlapResults;
        }

        //checks if an AABB intersects any solid blocks in the world, returns true if it does
        public static bool CheckBoxBlocks(ChunkManager world, Vector3d center, Vector3d halfExtents)
        {
            AABB query = new AABB(center - halfExtents, center + halfExtents);

            int minX = (int)Math.Floor(query.min.X);
            int maxX = (int)Math.Floor(query.max.X);

            int minY = (int)Math.Floor(query.min.Y);
            int maxY = (int)Math.Floor(query.max.Y);

            int minZ = (int)Math.Floor(query.min.Z);
            int maxZ = (int)Math.Floor(query.max.Z);

            for (int x = minX; x <= maxX; x++)
                for (int y = minY; y <= maxY; y++)
                    for (int z = minZ; z <= maxZ; z++)
                    {
                        BlockState block = WorldBlockData.GetBlockState(new Vector3d(x, y, z), world);

                        if (!block.DetectsCollision || !block.IsPhysicsSolid) continue;
                        foreach (var shape in block.GetCollisionShape().aabbs)
                        {
                            AABB blockBox = new AABB(shape.min + new Vector3d(x, y, z), shape.max + new Vector3d(x, y, z));
                            if (Intersects(query, blockBox)) return true;
                        }
                    }

            return false;
        }

        //checks if a sphere intersects any solid blocks in the world, returns true if it does
        public static bool CheckSphereBlocks(ChunkManager world, Vector3d center, double radius)
        {
            AABB bounds = new AABB(center - new Vector3d(radius), center + new Vector3d(radius));

            int minX = (int)Math.Floor(bounds.min.X);
            int maxX = (int)Math.Floor(bounds.max.X);

            int minY = (int)Math.Floor(bounds.min.Y);
            int maxY = (int)Math.Floor(bounds.max.Y);

            int minZ = (int)Math.Floor(bounds.min.Z);
            int maxZ = (int)Math.Floor(bounds.max.Z);

            double radiusSq = radius * radius;

            for (int x = minX; x <= maxX; x++)
                for (int y = minY; y <= maxY; y++)
                    for (int z = minZ; z <= maxZ; z++)
                    {
                        BlockState block = WorldBlockData.GetBlockState(new Vector3d(x, y, z), world);

                        if (!block.DetectsCollision || !block.IsPhysicsSolid) continue;
                        foreach (var shape in block.GetCollisionShape().aabbs)
                        {
                            AABB blockBox = new AABB(shape.min + new Vector3d(x, y, z), shape.max + new Vector3d(x, y, z));
                            if (SphereIntersectsAABB(center, radiusSq, blockBox)) return true;
                        }
                    }

            return false;
        }

        //checks if aabb a and aabb b intersect, returns true if they do
        private static bool Intersects(AABB a, AABB b)
        {
            return a.min.X < b.max.X && a.max.X > b.min.X &&
            a.min.Y < b.max.Y && a.max.Y > b.min.Y &&
            a.min.Z < b.max.Z && a.max.Z > b.min.Z;
        }

        //checks a sphere against an AABB, returns true if they intersect
        private static bool SphereIntersectsAABB(Vector3d center, double radiusSq, AABB box)
        {
            double x = Math.Clamp(center.X, box.min.X, box.max.X);
            double y = Math.Clamp(center.Y, box.min.Y, box.max.Y);
            double z = Math.Clamp(center.Z, box.min.Z, box.max.Z);

            double dx = center.X - x;
            double dy = center.Y - y;
            double dz = center.Z - z;

            return dx * dx + dy * dy + dz * dz <= radiusSq;
        }

        //math helper to get cell coordinates from position
        private static int ToCell(double position)
        {
            return (int)Math.Floor(position / BroadphaseCellSize);
        }
    }
}