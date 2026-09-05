using OpenTK.Mathematics;
using OurCraft.Physics.PhysicsData;

namespace OurCraft.Physics.System
{
    //resolves entity - entity collisions in a minecraft-like way, pushing them apart.
    public static class EntityPhysicsResolver
    {
        //a 2x2 cell works well for Minecraft-sized entities.
        const double CellSize = 4.0;
        static readonly Dictionary<long, List<int>> cells = [];
        static readonly List<PhysicsObj> bodies = [];

        //makes a broadphase grid of all the physics objects, so we can quickly find potential collisions
        public static void Broadphase(IReadOnlyList<PhysicsObj> components)
        {
            //reuse the dictionary/lists instead of allocating the structure every tick.
            foreach (var pair in cells) pair.Value.Clear();
            bodies.Clear();

            for (int i = 0; i < components.Count; i++)
            {
                PhysicsObj body = components[i];

                if (body.noClip) continue;
                bodies.Add(body);

                Vector3d center = GetCenter(body);

                int cellX = ToCell(center.X);
                int cellZ = ToCell(center.Z);

                long key = PackCell(cellX, cellZ);

                if (!cells.TryGetValue(key, out List<int>? bucket))
                {
                    bucket = new List<int>(4);
                    cells.Add(key, bucket);
                }

                //store index into bodies, not Components.
                bucket.Add(bodies.Count - 1);
            }
        }

        //resolves all the pushes between entities that are overlapping
        public static void ResolvePushes()
        {
            for (int i = 0; i < bodies.Count; i++)
            {
                PhysicsObj a = bodies[i];
                AABB aabb = AABBHelpers.GetAABB(a.position, a.boundsMin, a.boundsMax);

                //expand enough to catch an entity whose CENTER is
                //outside our own AABB but whose body can still overlap us.
                double margin = CellSize;

                int minCellX = ToCell(aabb.min.X - margin);
                int maxCellX = ToCell(aabb.max.X + margin);

                int minCellZ = ToCell(aabb.min.Z - margin);
                int maxCellZ = ToCell(aabb.max.Z + margin);

                for (int cx = minCellX; cx <= maxCellX; cx++)
                {
                    for (int cz = minCellZ; cz <= maxCellZ; cz++)
                    {
                        long key = PackCell(cx, cz);
                        if (!cells.TryGetValue(key, out List<int>? bucket)) continue;

                        foreach (int j in bucket)
                        {
                            //every pair gets processed exactly once.
                            if (j <= i) continue;
                            PhysicsObj b = bodies[j];
                            ResolvePair(a, b);
                        }
                    }
                }
            }
        }

        //resolves collision depending on how much the two bodies overlap, pushing them apart.
        static void ResolvePair(PhysicsObj a, PhysicsObj b)
        {
            AABB aa = AABBHelpers.GetAABB(a.position, a.boundsMin, a.boundsMax);
            AABB bb = AABBHelpers.GetAABB(b.position, b.boundsMin, b.boundsMax);

            //full 3D overlap test.
            if (!Intersects(aa, bb)) return;

            //minecraft-like pushing is primarily horizontal.
            double overlapX = Math.Min(aa.max.X, bb.max.X) -  Math.Max(aa.min.X, bb.min.X);
            double overlapZ = Math.Min(aa.max.Z, bb.max.Z) - Math.Max(aa.min.Z, bb.min.Z);

            if (overlapX <= 0.0 || overlapZ <= 0.0) return;

            //push away from each other's centers.
            Vector3d aCenter = GetCenter(a);
            Vector3d bCenter = GetCenter(b);

            double dx = aCenter.X - bCenter.X;
            double dz = aCenter.Z - bCenter.Z;
            double lengthSq = dx * dx + dz * dz;
            Vector3d direction;

            if (lengthSq > 1e-12)
            {
                double invLength = 1.0 / Math.Sqrt(lengthSq);
                direction = new Vector3d(dx * invLength, 0.0, dz * invLength);
            }
            else
            {
                //deterministic fallback if centers are exactly identical.
                direction = new Vector3d(1.0, 0.0, 0.0);
            }

            //how much the bodies overlap.
            //this makes the push gentle when barely touching
            //and stronger when significantly intersecting.
            double penetration = Math.Min(overlapX, overlapZ);
            const double PushStrength = 300.5;

            //clamp so bad overlaps don't generate absurd acceleration.
            double strength = Math.Min(penetration * PushStrength, 300.0);

            //split the push between the two objects.
            double aMass = Math.Max(a.mass, 0.001);
            double bMass = Math.Max(b.mass, 0.001);

            double totalMass = aMass + bMass;
            double aWeight = bMass / totalMass;
            double bWeight = aMass / totalMass;

            Vector3d push = direction * strength;

            //addForce() in your current PhysicsObj is really
            //"add acceleration", so divide by mass here.
            a.AddForce(push * (aWeight / aMass));
            b.AddForce(-push * (bWeight / bMass));
        }

        //tries to get a cell of bodies, returns false if the cell is empty
        public static bool TryGetCell(int cellX, int cellZ, out List<PhysicsObj> result)
        {
            long key = PackCell(cellX, cellZ);

            if (!cells.TryGetValue(key, out List<int>? bucket))
            {
                result = null!;
                return false;
            }

            //convert the stored body indices to bodies.
            //better long-term: store PhysicsObj directly in the bucket.
            result = new List<PhysicsObj>(bucket.Count);

            foreach (int index in bucket) result.Add(bodies[index]);
            return true;
        }

        //raycast entities, respects broadphase grid, ignores noClip entities, and ignores a specific entity if provided
        public static bool Raycast(Vector3d origin, Vector3 direction, double maxDistance, PhysicsObj? ignore, out PhysicsObj hitBody, out double hitDistance)
        {
            hitBody = null!;
            hitDistance = maxDistance;

            //find every broadphase cell that the ray passes through, and check for collisions with any bodies in those cells
            int cellX = ToCell(origin.X);
            int cellZ = ToCell(origin.Z);

            int stepX = Math.Sign(direction.X);
            int stepZ = Math.Sign(direction.Z);

            double deltaX = direction.X == 0 ? double.MaxValue : Math.Abs(CellSize / direction.X);
            double deltaZ = direction.Z == 0 ? double.MaxValue : Math.Abs(CellSize / direction.Z);

            double nextBoundaryX = stepX > 0 ? (cellX + 1) * CellSize : cellX * CellSize;
            double nextBoundaryZ = stepZ > 0 ? (cellZ + 1) * CellSize : cellZ * CellSize;

            double tMaxX = direction.X == 0 ? double.MaxValue : (nextBoundaryX - origin.X) / direction.X;
            double tMaxZ = direction.Z == 0 ? double.MaxValue : (nextBoundaryZ - origin.Z) / direction.Z;

            double distance = 0.0;
            while (distance <= hitDistance && distance <= maxDistance)
            {
                long key = PackCell(cellX, cellZ);

                if (cells.TryGetValue(key, out List<int>? bucket))
                {
                    foreach (int index in bucket)
                    {
                        PhysicsObj body = bodies[index];
                        if (body == ignore || body.noClip) continue;
                        AABB aabb = AABBHelpers.GetAABB(body.position, body.boundsMin, body.boundsMax);

                        if (!RaycastSystem.RayAABB(origin, direction, aabb.min, aabb.max, out double entityDistance, out _)) continue;                       
                        if (entityDistance < 0.0 || entityDistance > maxDistance || entityDistance >= hitDistance) continue;
                        
                        hitBody = body;
                        hitDistance = entityDistance;
                    }
                }

                //move to next broadphase cell along the ray
                double nextDistance = Math.Min(tMaxX, tMaxZ);
                if (nextDistance > maxDistance || nextDistance > hitDistance) break;          

                distance = nextDistance;
                const double epsilon = 1e-10;

                if (Math.Abs(tMaxX - nextDistance) < epsilon)
                { cellX += stepX; tMaxX += deltaX; }

                if (Math.Abs(tMaxZ - nextDistance) < epsilon)
                { cellZ += stepZ; tMaxZ += deltaZ; }
            }

            return hitBody != null;
        }

        //checks if two AABBs intersect
        static bool Intersects(AABB a, AABB b)
        {
            return a.min.X < b.max.X && a.max.X > b.min.X &&
            a.min.Y < b.max.Y &&  a.max.Y > b.min.Y &&
            a.min.Z < b.max.Z && a.max.Z > b.min.Z;
        }

        //gets the center of a physics object
        static Vector3d GetCenter(PhysicsObj body)
        {
            return body.position + (body.boundsMin + body.boundsMax) * 0.5;
        }

        //converts a world position to a broadphase cell coordinate
        static int ToCell(double position)
        {
            return (int)Math.Floor(position / CellSize);
        }

        //packs two cell coordinates into a single long key for the broadphase grid
        static long PackCell(int x, int z)
        {
            return ((long)x << 32) | (uint)z;
        }
    }
}