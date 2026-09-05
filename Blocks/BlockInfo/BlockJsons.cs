using OurCraft.Utils;

//all json representations of different block types in c#
namespace OurCraft.Blocks.BlockInfo
{
    //default block json, this is the base for majority of all blocks
    public class BlockJson
    {
        public string Name { get; set; } = "";

        public bool IsOpaque { get; set; }
        public bool IsTranslucent { get; set; }

        public bool DetectsCollision { get; set; }
        public bool PhysicsSolid { get; set; }
        public bool Climbable { get; set; }
        public bool IsFluid { get; set; }

        public float Friction { get; set; } = PhysicsConstants.DEFAULT_FRICTION;
        public float Bounce { get; set; } = PhysicsConstants.DEFAULT_BOUNCE;
        public float WallFriction { get; set; } = PhysicsConstants.DEFAULT_FRICTION;

        public int LightR { get; set; }
        public int LightG { get; set; }
        public int LightB { get; set; }
        public int SkyLightAttenuation { get; set; }

        public bool IsLightSource { get; set; }
        public bool IsLightOpaque { get; set; }
    }

    public class DefaultBlockJson : BlockJson
    {
        public string ModelPath { get; set; } = "";
    }

    public class LogBlockJson : BlockJson
    {
        public string ModelX { get; set; } = "";
        public string ModelY { get; set; } = "";
        public string ModelZ { get; set; } = "";
    }

    public class SlabBlockJson : BlockJson
    {
        public string ModelBottom { get; set; } = "";
        public string ModelTop { get; set; } = "";
        public string ModelDouble { get; set; } = "";
    }

    public class CrossBlockJson
    {
        public string Name { get; set; } = "";
        public string TextureName { get; set; } = "";
    }
}