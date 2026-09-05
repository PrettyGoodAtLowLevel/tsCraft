namespace OurCraft.Graphics.GpuObjects
{
    //contains index points on where ssbos live on the gpu
    public static class SSBOData
    {
        //block/chunk rendering ssbos
        public static readonly int BlockTextureSSBO = 0;
        public static readonly int BlockPositionSSBO = 1;

        //entity rendering ssbos
        public static readonly int EntityTextureSSBO = 2;
        public static readonly int EntityTransformSSBO = 3;

        //ui rendering ssbos
        public static readonly int UIPositionSSBO = 4;
        public static readonly int UITextureSSBO = 5;
    }
}