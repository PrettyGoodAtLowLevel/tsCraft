using OpenTK.Mathematics;
using OurCraft.Blocks.BlockData;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Physics.System
{
    //contains helpers for raycasting and detecting intersections with AABBs
    public static class RaycastSystem
    {
        //casts a ray into the world and returns the closest hit, either a block or an entity
        public static bool Raycast(ChunkManager world, Vector3d origin, Vector3 direction, double maxDistance, out RaycastHit hit, PhysicsObj? ignoreEntity = null)
        {
            hit = default;
            if (direction.LengthSquared < 1e-12) return false;
            direction = Vector3.Normalize(direction);

            double closestDistance = maxDistance;
            bool foundHit = false;

            //block raycast
            int x = (int)Math.Floor(origin.X);
            int y = (int)Math.Floor(origin.Y);
            int z = (int)Math.Floor(origin.Z);

            int stepX = Math.Sign(direction.X);
            int stepY = Math.Sign(direction.Y);
            int stepZ = Math.Sign(direction.Z);

            double deltaX = direction.X == 0 ? double.MaxValue : Math.Abs(1.0 / direction.X);
            double deltaY = direction.Y == 0 ? double.MaxValue : Math.Abs(1.0 / direction.Y);
            double deltaZ = direction.Z == 0 ? double.MaxValue : Math.Abs(1.0 / direction.Z);

            double nextX = stepX > 0 ? Math.Floor(origin.X) + 1.0 : Math.Floor(origin.X);
            double nextY = stepY > 0 ? Math.Floor(origin.Y) + 1.0 : Math.Floor(origin.Y);
            double nextZ = stepZ > 0 ? Math.Floor(origin.Z) + 1.0 : Math.Floor(origin.Z);

            double tMaxX = direction.X == 0 ? double.MaxValue : (nextX - origin.X) / direction.X;
            double tMaxY = direction.Y == 0 ? double.MaxValue : (nextY - origin.Y) / direction.Y;
            double tMaxZ = direction.Z == 0 ? double.MaxValue: (nextZ - origin.Z) / direction.Z;

            double distance = 0.0;
            while (distance <= closestDistance && distance <= maxDistance)
            {
                BlockState block = WorldBlockData.GetBlockState(new Vector3(x, y, z),world);

                if (!block.Replaceable)
                {
                    CollisionShape shape = block.GetCollisionShape();
                    foreach (var box in shape.aabbs)
                    {
                        Vector3d blockPos = new Vector3d(x, y, z);
                        if (!RayAABB(origin, direction, box.min + blockPos, box.max + blockPos, out double hitDistance, out Vector3i faceNormal)) continue;               
                        if (hitDistance < 0.0 || hitDistance > closestDistance || hitDistance > maxDistance) continue;
                        
                        foundHit = true;
                        closestDistance = hitDistance;

                        hit.type = RaycastHitType.Block;
                        hit.blockPos = new Vector3i(x, y, z);
                        hit.faceNormal = faceNormal;
                        hit.distance = hitDistance;
                        hit.entity = null!;
                    }
                }

                //move to the next voxel.
                double nextDistance = Math.Min(tMaxX, Math.Min(tMaxY, tMaxZ));
                if (nextDistance > maxDistance || nextDistance > closestDistance) break;            

                distance = nextDistance;
                const double epsilon = 1e-10;

                if (Math.Abs(tMaxX - nextDistance) < epsilon)
                { x += stepX; tMaxX += deltaX; }

                if (Math.Abs(tMaxY - nextDistance) < epsilon)
                { y += stepY; tMaxY += deltaY; }

                if (Math.Abs(tMaxZ - nextDistance) < epsilon)
                { z += stepZ; tMaxZ += deltaZ;  }
            }

            //uses EntityPhysicsResolver's existing broadphase.
            if (EntityPhysicsResolver.Raycast(origin, direction, closestDistance, ignoreEntity, out PhysicsObj entity, out double entityDistance))
            {
                foundHit = true;

                hit.type = RaycastHitType.Entity;
                hit.entity = entity;
                hit.distance = entityDistance;

                hit.blockPos = default;
                hit.faceNormal = default;
            }

            return foundHit;
        }

        //checks if a ray intersects with an AABB, and returns the distance to the intersection and the face normal of the hit face
        public static bool RayAABB(Vector3d origin, Vector3 direction, Vector3d min, Vector3d max,
        out double distance, out Vector3i faceNormal)
        {
            double tMin = 0.0;
            double tMax = double.MaxValue;
            faceNormal = default;
            
            //x
            if (!RayAxis(origin.X, direction.X, min.X, max.X, new Vector3i(-1, 0, 0), new Vector3i(1, 0, 0), ref tMin, ref tMax, ref faceNormal))
            {
                distance = 0.0;
                return false;
            }

            //y
            if (!RayAxis(origin.Y, direction.Y, min.Y, max.Y, new Vector3i(0, -1, 0), new Vector3i(0, 1, 0), ref tMin, ref tMax, ref faceNormal))
            {
                distance = 0.0;
                return false;
            }

            //z
            if (!RayAxis(origin.Z, direction.Z, min.Z, max.Z, new Vector3i(0, 0, -1), new Vector3i(0, 0, 1), ref tMin, ref tMax, ref faceNormal))
            {
                distance = 0.0;
                return false;
            }

            if (tMax < 0.0)
            {
                distance = 0.0;
                return false;
            }

            distance = Math.Max(tMin, 0.0);
            return true;
        }

        //checks if a ray intersects with a box on one axis
        static bool RayAxis(double origin, double direction, double min, double max,
        Vector3i minNormal, Vector3i maxNormal, ref double tMin, ref double tMax, ref Vector3i faceNormal)
        {
            if (Math.Abs(direction) < 1e-12) return origin >= min && origin <= max;           
            double invDirection = 1.0 / direction;

            double t1 = (min - origin) * invDirection;
            double t2 = (max - origin) * invDirection;

            Vector3i nearNormal;

            if (t1 < t2) nearNormal = minNormal;        
            else
            {
                (t1, t2) = (t2, t1);
                nearNormal = maxNormal;
            }
            if (t1 > tMin)
            {
                tMin = t1;
                faceNormal = nearNormal;
            }

            tMax = Math.Min(tMax, t2);
            return tMin <= tMax;
        }
    }
}