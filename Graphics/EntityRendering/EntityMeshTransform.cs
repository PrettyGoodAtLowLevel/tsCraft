using OpenTK.Mathematics;
using OurCraft.Graphics.GpuObjects;
using OurCraft.Physics.PhysicsData;

namespace OurCraft.Graphics.EntityRendering
{
    //contains a mesh cuboid for an entity render part
    public class EntityMeshTransform
    {
        public EntityMesh mesh;
        public Transform transform;
        public GPUMeshHandle handle;

        //the min and max of the mesh cuboid
        public Vector3 min;
        public Vector3 max;

        //constructor, creates a new mesh and transform
        public EntityMeshTransform()
        {
            mesh = new();
            transform = new();
        }

        //actually creates the mesh with the given UVs and texture ID, then adds it to the renderer
        public void CreateMesh(Vector2[,] uvs, int textureID)
        {
            mesh.SetUpMesh(max, min, uvs, textureID);
            Renderer.AddEntityPart(this);
        }
    }
}