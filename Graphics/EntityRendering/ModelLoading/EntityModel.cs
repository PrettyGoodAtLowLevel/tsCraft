using OurCraft.Physics.PhysicsData;

namespace OurCraft.Graphics.EntityRendering.ModelLoading
{
    //contains entity rendering data imported from block bench
    public class EntityModel
    {
        public Transform root = new();
        public Dictionary<string, Transform> parts = [];
        public Dictionary<string, Transform> defaultPose = [];

        public List<EntityMeshTransform> meshes = [];
        public List<Transform> bones = [];

        //restore default pose, in one frame
        public void RestoreDefaultPose()
        {
            foreach(var pair in parts)
            {
                pair.Value.localPosition = defaultPose[pair.Key].localPosition;
                pair.Value.localRotation = defaultPose[pair.Key].localRotation;
                pair.Value.localScale = defaultPose[pair.Key].localScale;
            }
        }
    }
}