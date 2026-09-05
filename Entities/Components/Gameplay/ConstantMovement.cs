using OurCraft.Entities.Internal;
using OurCraft.Physics.PhysicsData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Entities.Components.Gameplay
{
    //moves an entity in the direction they are facing
    public class ConstantMovement : Component
    {
        public int speed = 1;
        public PhysicsObj? rb;

        internal override void Register()
        {
            BaseSystem<ConstantMovement>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<ConstantMovement>.Unregister(this);
        }

        public override void OnFixedUpdate(ChunkManager world)
        {
            rb?.AddForce(Transform.Forward * speed);
        }
    }
}