using OurCraft.Graphics.DebugRendering;
using OpenTK.Mathematics;
using OurCraft.Entities.Internal;

namespace OurCraft.Entities.Components.Rendering
{
    //represents a renderable debug wireframe aabb mesh component
    public class DebugWireBox : Component
    {
        public Vector3 min = new(-0.4f, -0.9f, -0.4f);
        public Vector3 max = new(0.4f, 0.9f, 0.4f);
        public WireBoxMesh mesh = new();

        internal override void Register()
        {
            BaseSystem<DebugWireBox>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<DebugWireBox>.Unregister(this);
        }

        //build mesh
        public void SetUpRenderBox(Vector3 color)
        {
            mesh.SetUpMesh(max, min, color);
        }
    }
}
