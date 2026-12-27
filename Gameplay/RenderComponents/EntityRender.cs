using OurCraft.Entities;
using OurCraft.Graphics;
using OurCraft.Graphics.EntityRendering.ModelLoading;

namespace OurCraft.Gameplay.RenderComponents
{
    public class EntityRender : Component
    {
        public EntityModel model = new();
        public int relativeSize = 5;

        public void LoadModel(string modelPath, string texturePath)
        {
            EntityModel? res = BlockBenchModelLoader.Load(modelPath, texturePath);
            if (res != null)
            {
                model = res;
                model.root.parent = Transform;
            }
        }

        //destroys entity mesh and cleans up gpu memory
        public override void OnDestroy()
        {
            foreach (var part in model.meshes)
            {
                Renderer.FreeEntityPart(part);
            }
        }
    }
}