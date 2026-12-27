namespace OurCraft.Gameplay.Items
{
    //the inventory class, used to manage items and their quantities
    //the inventory is represented as a 2D array of item stacks, with a separate array for the hotbar
    public class Inventory
    {
        //how wide the inventory is, in terms of slots
        public int InventoryWidth { get; set; } = 9;

        //how tall the inventory is, in terms of slots
        public int InventoryHeight { get; set; } = 3;

        //how many slots are in the hotbar, usually 9
        public int HotbarSize { get; set; } = 9;

        //outer inventory items
        public ItemStack[,] Items { get; private set; }

        //hotbar items
        public ItemStack[] Hotbar { get; private set; }

        //empty ctor
        public Inventory() 
        {
            Items = new ItemStack[InventoryWidth, InventoryHeight];
            Hotbar = new ItemStack[HotbarSize];
        }

        //constructor, sets the inventory width, height, and hotbar size
        public Inventory(int inventoryWidth, int inventoryHeight, int hotbarSize)
        {
            InventoryWidth = inventoryWidth;
            InventoryHeight = inventoryHeight;
            HotbarSize = hotbarSize;

            Items = new ItemStack[InventoryWidth, InventoryHeight];
            Hotbar = new ItemStack[HotbarSize];
        }
    }
}