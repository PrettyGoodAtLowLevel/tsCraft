namespace OurCraft.Blocks.BlockData
{
    //represents a saved block state relative to a structure origin
    public struct SavedBlock
    {
        public ushort X;
        public ushort Y;
        public ushort Z;

        public ushort PaletteIndex;
        public ushort MetaData;
    }
}
