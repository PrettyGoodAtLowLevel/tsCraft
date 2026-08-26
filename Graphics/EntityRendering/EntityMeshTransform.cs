using OpenTK.Mathematics;
using OurCraft.Graphics.ChunkRendering;
using OurCraft.Physics.PhysicsData;

namespace OurCraft.Graphics.EntityRendering
{
    //contains a mesh cuboid for an entity render part
    public class EntityMeshTransform
    {
        public EntityPart part;
        public GPUMeshHandle handle;

        public Transform transform;
        public Vector3 min;
        public Vector3 max;

        public void CreateMesh(Vector2[,] uvs, int textureID)
        {
            part.SetUpMesh(max, min, uvs, textureID);
            Renderer.AddEntityPart(this);
        }

        public EntityMeshTransform()
        {
            part = new();
            transform = new();
        }
    }
}
