using OpenTK.Mathematics;
using OurCraft.Entities.Internal;
using OurCraft.Graphics.DebugRendering;

namespace OurCraft.Entities.Components.Rendering
{
    //draws a sphere mesh
    public class DebugSphere : Component
    {
        public Vector3 center = new(0, 0, 0);
        public float radius = 5;
        public SphereMesh mesh = new();

        internal override void Register()
        {
            BaseSystem<DebugSphere>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<DebugSphere>.Unregister(this);
        }

        //build mesh
        public void SetUpSphere(Vector3 color)
        {
            mesh.SetUpMesh(center, radius, color);
        }
    }
}
