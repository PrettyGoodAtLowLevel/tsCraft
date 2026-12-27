namespace OurCraft.Gameplay.Items
{
    //contains the player inventory with data for selected hotbar slot
    public class PlayerInventory
    {
        ///the inventory object, containing the items and hotbar
        public Inventory Inventory { get; private set; }

        //the currently selected hotbar slot, default is 0
        public int SelectedHotbarSlot { get; private set; } = 0;

        //the currently selected item stack, based on the selected hotbar slot
        public ItemStack? SelectedItemStack => Inventory.Hotbar[SelectedHotbarSlot];

        //emtpty constructor, creates a default inventory with 9x3 size and 9 hotbar slots
        public PlayerInventory()
        {
            int width = 9;
            int height = 3;
            int hotbarSize = 9;

            Inventory = new Inventory(width, height, hotbarSize);
        }

        //constructor, creates an inventory with the specified width, height, and hotbar size
        public PlayerInventory(int width, int height, int hotbarSize, int selectedSlot = 0)
        {
            Inventory = new Inventory(width, height, hotbarSize);
            SelectedHotbarSlot = selectedSlot;
        }

        //selects the hotbar slot, if the slot is out of bounds, it does nothing
        public void SelectHotbarSlot(int slot)
        {
            if (slot < 0 || slot >= Inventory.HotbarSize) return;
            SelectedHotbarSlot = slot;
        }

        //selects the next hotbar slot, wrapping around to 0 if it exceeds the hotbar size
        public void SelectNextHotbarSlot()
        {
            SelectedHotbarSlot = (SelectedHotbarSlot + 1) % Inventory.HotbarSize;
        }

        //selects the previous hotbar slot, wrapping around to the last slot if it goes below 0
        public void SelectPreviousHotbarSlot()
        {
            SelectedHotbarSlot = (SelectedHotbarSlot - 1 + Inventory.HotbarSize) % Inventory.HotbarSize;
        }

        //gets the selected item stack from the hotbar, returns null if the slot is empty
        public ItemStack? GetSelectedItemStack()
        {
            return Inventory.Hotbar[SelectedHotbarSlot];
        }

        //sets the selected item stack in the hotbar, replacing any existing item stack in that slot
        public void SetSelectedItemStack(ItemStack itemStack)
        {
            Inventory.Hotbar[SelectedHotbarSlot] = itemStack;
        }

        //gets the item stack at the specified inventory coordinates, returns null if the coordinates are out of bounds or the slot is empty
        public ItemStack? GetInventoryItemStack(int x, int y)
        {
            if (x < 0 || x >= Inventory.InventoryWidth || y < 0 || y >= Inventory.InventoryHeight) return null;
            return Inventory.Items[x, y];
        }

        //sets the item stack at the specified inventory coordinates, replacing any existing item stack in that slot
        public void SetInventoryItemStack(int x, int y, ItemStack itemStack)
        {
            if (x < 0 || x >= Inventory.InventoryWidth || y < 0 || y >= Inventory.InventoryHeight) return;
            Inventory.Items[x, y] = itemStack;
        }

        //increments an item stack count, ensuring it doesn't exceed the maximum stack size
        public static void IncrementItemStack(ItemStack item, int count)
        {
            item.Quantity += count;
            if (item.Quantity < item.Item.MaxStackSize) item.Quantity = item.Item.MaxStackSize;
        }

        //decrements an item stack count, ensuring it doesn't go below 0
        public static void DecrementItemStack(ItemStack item, int count)
        {
            item.Quantity -= count;
            if (item.Quantity < 0) item.Quantity = 0;
        }

        //sets an item stack count, ensuring it doesn't exceed the maximum stack size or go below 0
        public static void SetItemStackQuantity(ItemStack item, int quantity)
        {
            item.Quantity = quantity;

            if (item.Quantity < 0) item.Quantity = 0;
            if (item.Quantity > item.Item.MaxStackSize) item.Quantity = item.Item.MaxStackSize;
        }
    }
}