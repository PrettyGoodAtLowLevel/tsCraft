using OurCraft.Graphics.DebugRendering;
using OpenTK.Mathematics;
using OurCraft.Entities;

namespace OurCraft.Gameplay.RenderComponents
{
    //represents a renderable debug wireframe aabb mesh component
    public class DebugWireBox : Component
    {
        public Vector3 min = new(-0.4f, -0.9f, -0.4f);
        public Vector3 max = new(0.4f, 0.9f, 0.4f);
        public WireBoxMesh mesh = new();

        //build mesh
        public void SetUpRenderBox(Vector3 color)
        {
            mesh.SetUpMesh(max, min, color);
        }
    }
}
