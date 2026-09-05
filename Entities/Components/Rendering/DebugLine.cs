using OpenTK.Mathematics;
using OurCraft.Entities.Internal;
using OurCraft.Graphics.DebugRendering;

namespace OurCraft.Entities.Components.Rendering
{
    //creates a debug line to render things like raycast
    public class DebugLine : Component
    {
        public Vector3 to = new(-0.4f, -0.9f, -0.4f);
        public Vector3 from = new(0.4f, 0.9f, 0.4f);
        public LineMesh mesh = new();

        internal override void Register()
        {
            BaseSystem<DebugLine>.Register(this);
        }

        internal override void Unregister()
        {
            BaseSystem<DebugLine>.Unregister(this);
        }

        //build mesh
        public void SetUpLine(Vector3 color)
        {
            mesh.SetUpMesh(from, to, color);
        }
    }
}
