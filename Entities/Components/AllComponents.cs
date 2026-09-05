using OurCraft.Entities.Components.Gameplay;
using OurCraft.Entities.Components.Rendering;
using OurCraft.Entities.Components.Visuals;
using OurCraft.Entities.Internal;

//contains all components for entities, used for serialization and deserialization
namespace OurCraft.Entities.Components
{
    //list of different systems
    public class DebugWireBoxRenderSystem : BaseSystem<DebugWireBox>
    { public static List<DebugWireBox> AllRenderBoxes => Components; }

    public class DebugBoxRenderSystem : BaseSystem<DebugBox>
    { public static List<DebugBox> AllRenderBoxes => Components; }

    public class DebugLineRenderSystem : BaseSystem<DebugLine>
    { public static List<DebugLine> AllLines => Components; }

    public class DebugSphereRenderSystem : BaseSystem<DebugSphere>
    { public static List<DebugSphere> AllSpheres => Components; }

    public class DebugWireSphereRenderSystem : BaseSystem<DebugWireSphere>
    { public static List<DebugWireSphere> AllSpheres => Components; }

    public class EntityRenderSystem : BaseSystem<EntityRender>
    { public static List<EntityRender> AllModels => Components; }

    public class CameraRenderSystem : BaseSystem<CameraRender>
    {
        public static CameraRender? Current { get; private set; }
        public static void SetActive(CameraRender camRender) => Current = camRender;
    }

    public class PlayerControllerSystem : BaseSystem<PlayerController> { }
    public class PlayerInteractionSystem : BaseSystem<PlayerInteractions> { }
    public class ConstantMovementSystem : BaseSystem<ConstantMovement> { }
    public class SkyColorSystem : BaseSystem<SkyColorChanger> { }
    public class ViewModelSwaySystem : BaseSystem<ViewModelSway> { }
    public class ViewBobbingSystem : BaseSystem<ViewBobbing> { }
    public class PlayerStructurePlacerSystem : BaseSystem<PlayerStructurePlacer> { }
    public class PlayerHandAnimatorSystem : BaseSystem<PlayerHandAnimator> { }
}