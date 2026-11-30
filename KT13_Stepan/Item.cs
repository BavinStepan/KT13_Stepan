using System;

public enum ItemRarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

public enum ItemSlot
{
    Weapon,
    Armor,
    Accessory
}

public struct Item
{
    public string Name;
    public ItemRarity Rarity;
    public ItemSlot Slot;

    public Item(string name, ItemRarity rarity, ItemSlot slot)
    {
        Name = name;
        Rarity = rarity;
        Slot = slot;
    }

    public override string ToString()
    {
        return $"{Name} ({Rarity}, {Slot})";
    }
}
