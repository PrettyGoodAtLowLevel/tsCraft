namespace OurCraft.Gameplay.Items
{
    //the base class for all items in the game, can be extended to create new items with unique properties and behaviors
    public class Item
    {
        public const int MAX_STACK_SIZE = 64;

        //the name of the item, used for display and identification
        public string Name { get; set; } = "New Item";

        //the description of the item, used for display and identification
        public string Description { get; set; } = "No description provided";

        //the maximum stack size of the item, used for inventory management
        public int MaxStackSize { get; set; } = MAX_STACK_SIZE;

        //empty ctr
        public Item() { }

        //default ctr, sets the name and description of the item
        public Item(string name, string description, int maxStackSize)
        {
            Name = name;
            Description = description;
            MaxStackSize = maxStackSize;
        }

        //left and right click actions for the item, can be overridden to create unique behaviors for each item
        public virtual void Use() { }
        public virtual void OnAltUse() { }

        //pickup and drop actions for the item, can be overridden to create unique behaviors for each item
        public virtual void OnPickup() { }
        public virtual void OnDrop() { }

        //equip and unequip actions for the item, can be overridden to create unique behaviors for each item
        public virtual void OnEquip() { }
        public virtual void OnUnequip() { }
    }

    //the item stack class, used to represent a quantity of a specific item in the inventory
    public class ItemStack
    {
        //the item that this stack represents
        public Item Item { get; set; }

        //the quantity of the item in this stack
        public int Quantity { get; set; } = 0;

        //constructor, sets the item and quantity of the stack
        public ItemStack(Item item, int quantity)
        { Item = item; Quantity = quantity; }
    }
}