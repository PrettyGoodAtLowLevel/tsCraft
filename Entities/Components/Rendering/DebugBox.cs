using OurCraft.Graphics.DebugRendering;
using OpenTK.Mathematics;
using OurCraft.Entities.Internal;

namespace OurCraft.Entities.Components.Rendering
{
    //represents a renderable debug aabb mesh component
    public class DebugBox : Component
    {
        public Vector3 min = new(-0.4f, -0.9f, -0.4f);
        public Vector3 max = new(0.4f, 0.9f, 0.4f);
        public BoxMesh mesh = new();

        internal override void Register()
        {
            BaseSystem<DebugBox>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<DebugBox>.Unregister(this);
        }

        //build mesh
        public void SetUpRenderBox(Vector3 color)
        {
            mesh.SetUpMesh(max, min, color);
        }
    }
}
