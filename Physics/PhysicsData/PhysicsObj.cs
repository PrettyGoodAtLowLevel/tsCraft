using OpenTK.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OurCraft.Entities;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Physics.PhysicsData
{
    //represents a physics object in our world
    public class PhysicsObj : Component
    {
        //force data
        public Vector3d previousPosition;
        public Vector3d position;
        public Vector3d previousVelocity;
        public Vector3d velocity;
        public Vector3d simAcceleration;

        //local collision shape
        public Vector3d headOffset;
        public Vector3d boundsMin;
        public Vector3d boundsMax;      

        //step settings
        public double groundStepHeight = 0.5625; //step over slabs
        public double airStepHeight = 0.03125; //1/32th of a block

        //physics settings
        public PhysicsMaterial physicsMaterial;
        public float gravityModifer = 2.25f;
        public float mass = 1.0f; //setting this to zero would be a bad idea, so we clamp it to 0.01 in calculations

        //custom drag coefficients on each axis
        public double dragX = 1.5;
        public double dragZ = 1.5;
        public double dragY = 0.1;

        //clamp vel to not go out of hand
        public float maxVelXZ = 100.0f;
        public float maxVelY = 100.0f;

        //debug
        public bool noClip = false;
        public bool grounded = false;
        public bool sneaking = false;
        public bool inFluid = false;
        public bool underWater = false;
        public bool touchingClimbable = false;
        public Vector3d HeadPosition { get => position + headOffset; }
        public Vector3d DerivedVelocity { get => (position - previousPosition) / Time.FixedDeltaTime; }
        public Vector3d DerivedAcceleration { get => (velocity - previousVelocity) / Time.FixedDeltaTime; }

        //initialize all physical properties
        public override void OnCreation()
        {
            previousPosition = Transform.WorldPosition;
            position = Transform.WorldPosition;

            previousVelocity = Vector3d.Zero;
            velocity = Vector3d.Zero;          
            simAcceleration = Vector3d.Zero;
            
            boundsMin = Vector3d.Zero;
            boundsMax = Vector3d.One;
            headOffset = Vector3d.Zero;

            physicsMaterial = new()
            {
                bounceCombine = 1.0f,
                useBounce = true,

                frictionCombine = 1.0f,
                useFriction = true,

                wallFrictionCombine = 1.0f,
                useWallFriction = true
            };
        }

        //reset all forces
        public override void OnDestroy()
        {
            velocity = Vector3d.Zero;
            simAcceleration = Vector3d.Zero;
        }

        //set transform position to interpolated position
        public override void OnUpdate(ChunkManager world, KeyboardState kb, MouseState ms)
        {
            Transform.localPosition = GetRenderPos();
        }

        //instantly changes the velocity to a rigid body, respects mass
        public void AddImpulse(Vector3d force)
        {
            velocity += force / Math.Max(mass, 0.01);
        }

        //adds a force over time to a rigid body, respects mass
        public void AddForce(Vector3d force)
        {
            simAcceleration += force / Math.Max(mass, 0.01);
        }

        //instantly changes the velocity to a rigid body, disregards mass
        public void AddVelocityChange(Vector3d force)
        {
            velocity += force;
        }

        //adds a force over time to a rigid body, disregards mass
        public void AddAcceleration(Vector3d force)
        {
            simAcceleration += force;
        }

        //adds an explosion force to the rigidbody, strongest at the center, zero at the edge
        public void AddExplosionForce(Vector3d explosionPosition, double force, double radius, bool respectMass = true, float upwardsBias = 0.25f)
        {
            Vector3d direction = GetCenter() - explosionPosition;
            double distanceSq = direction.LengthSquared;

            //avoid undefined direction if we're exactly at the explosion
            if (distanceSq < 1e-6)
            {           
                direction = Vector3d.UnitY;
                distanceSq = 0.0;
            }

            double distance = Math.Sqrt(distanceSq);
            if (distance >= radius) return;

            //strongest at the center, zero at the edge
            double falloff = 1.0 - (distance / radius);
            direction /= Math.Max(distance, 0.0001);
            direction.Y += upwardsBias; //slight bias upwards to make explosions feel more natural

            double length = direction.Length;
            if (length > 0.0001) direction /= length;

            if (respectMass) AddImpulse(direction * (force * falloff));
            else AddVelocityChange(direction * (force * falloff));
        }

        //gets the aabb of the rigidbody in world space
        public AABB GetAABB()
        {
            return new AABB(position + boundsMin, position + boundsMax);
        }

        //gets the center of the aabb in world space
        public Vector3d GetCenter()
        {
            return position + (boundsMin + boundsMax) * 0.5;
        }

        //gets the overall size of the rigidbody
        public Vector3d GetSize()
        {
            return boundsMax - boundsMin;
        }

        //gets the half extents of the rigidbody
        public Vector3d GetHalfExtents()
        {
            return (boundsMax - boundsMin) * 0.5;
        }

        //use this over transform.localPosition to avoid interpolation issues
        public void SetPosition(Vector3d newPosition)
        {
            position = newPosition;
            previousPosition = newPosition;
            Transform.localPosition = newPosition;
        }

        //teleports the rigidbody to a new position, resets all forces and velocity
        public void Teleport(Vector3d newPosition)
        {
            SetPosition(newPosition);

            velocity = Vector3d.Zero;
            simAcceleration = Vector3d.Zero;
        }

        //sets the velocity of the rigidbody, disregards mass
        public void SetVelocity(Vector3d newVelocity)
        {
            velocity = newVelocity;
        }

        //adds to the velocity of the rigidbody, disregards mass
        public void AddVelocity(Vector3d amount)
        {
            velocity += amount;
        }

        //resets all velocity of the rigidbody, disregards mass
        public void ClearVelocity()
        {
            velocity = Vector3d.Zero;
        }

        //gets the speed of the rigidbody in the horizontal plane (XZ) *sloooooow*
        public double HorizontalSpeed
        {
            get => Math.Sqrt(velocity.X * velocity.X + velocity.Z * velocity.Z);
        }

        //gets the overall speed of the rigidbody in 3D space *slow*
        public double Speed
        {
            get => velocity.Length;
        }

        //gets the horizontal velocity of the rigidbody in the horizontal plane (XZ)
        public Vector3d HorizontalVelocity
        {
            get => new Vector3d(velocity.X, 0.0, velocity.Z);
        }

        //gets the normalized horizontal velocity of the rigidbody in the horizontal plane (XZ)
        public Vector3d ForwardVelocity
        {
            get
            {
                Vector3d horizontal = new Vector3d(velocity.X, 0.0, velocity.Z);
                double length = horizontal.Length;

                if (length < 1e-8) return Vector3d.Zero;
                return horizontal / length;
            }
        }

        //sets the horizontal velocity of the rigidbody, disregards mass
        public void SetHorizontalVelocity(Vector3d horizontal)
        {
            velocity.X = horizontal.X;
            velocity.Z = horizontal.Z;
        }

        //sets the vertical velocity of the rigidbody, disregards mass
        public void SetVerticalVelocity(double y)
        {
            velocity.Y = y;
        }

        //adds to the horizontal velocity of the rigidbody, disregards mass
        public void AddHorizontalVelocity(Vector3d amount)
        {
            velocity.X += amount.X;
            velocity.Z += amount.Z;
        }

        //adds to the vertical velocity of the rigidbody, disregards mass
        public void AddVerticalVelocity(double amount)
        {
            velocity.Y += amount;
        }

        //checks if the body is on ground
        public bool IsGrounded => grounded;

        //checks if the body is moving at all
        public bool IsMoving => velocity.X != 0.0 || velocity.Y != 0.0 || velocity.Z != 0.0;

        //checks if the body is moving horizontally
        public bool IsMovingHorizontally => velocity.X != 0.0 || velocity.Z != 0.0;

        //gets the interpolated rendering pos for our rigidbody
        public Vector3d GetRenderPos()
        {
            return Vector3d.Lerp(previousPosition, position, EntityManager.Alpha);
        }
    }
}