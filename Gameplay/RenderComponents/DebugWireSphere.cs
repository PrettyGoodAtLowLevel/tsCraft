using OpenTK.Mathematics;
using OurCraft.Entities;
using OurCraft.Graphics.DebugRendering;

namespace OurCraft.Gameplay.RenderComponents
{
    //draws a wire sphere mesh
    public class DebugWireSphere : Component
    {
        public Vector3 center = new(0, 0, 0);
        public float radius = 5;
        public WireSphereMesh mesh = new();

        //build mesh
        public void SetUpSphere(Vector3 color)
        {
            mesh.SetUpMesh(center, radius, color);
        }
    }
}
