using OurCraft.Blocks.BlockData;
using OurCraft.World.WorldData.ChunkManaging;

namespace OurCraft.Blocks.BlockEntities
{
    public class ChestBlockEntity : BlockEntity
    {
        public string CustomName = "Chest Entity";
        public List<int> storage = [];

        public override void OnInteract(ChunkManager world, BlockState state)
        {
            Console.WriteLine(GlobalPosition + ", " + CustomName);
        }
    }
}
