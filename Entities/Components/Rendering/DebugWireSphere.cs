using OpenTK.Mathematics;
using OurCraft.Entities.Internal;
using OurCraft.Graphics.DebugRendering;

namespace OurCraft.Entities.Components.Rendering
{
    //draws a wire sphere mesh
    public class DebugWireSphere : Component
    {
        public Vector3 center = new(0, 0, 0);
        public float radius = 5;
        public WireSphereMesh mesh = new();

        internal override void Register()
        {
            BaseSystem<DebugWireSphere>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<DebugWireSphere>.Unregister(this);
        }

        //build mesh
        public void SetUpSphere(Vector3 color)
        {
            mesh.SetUpMesh(center, radius, color);
        }
    }
}
