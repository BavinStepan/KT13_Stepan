using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        DemonstrateCards();
        Console.WriteLine();
        DemonstrateItems();
    }

    static void DemonstrateCards()
    {
        Console.WriteLine("Вариант 1. Игральная карта");

        var cards = new List<Card>
        {
            new Card(Suit.Hearts, Rank.King),
            new Card(Suit.Spades, Rank.Two),
            new Card(Suit.Clubs, Rank.Ten),
            new Card(Suit.Diamonds, Rank.Queen),
            new Card(Suit.Hearts, Rank.Seven)
        };

        Console.WriteLine($"cards[0] до изменения копии: {cards[0]}");

        Card copy = cards[0];
        copy.Rank = Rank.Ace;

        Console.WriteLine($"копия после изменения Rank: {copy}");
        Console.WriteLine($"cards[0] после изменения копии: {cards[0]}");
        Console.WriteLine($"коллекция не изменилась: {cards[0].Rank == Rank.King}");

        Console.WriteLine();

        bool kingParsed = Enum.TryParse("King", out Rank kingRank);
        Console.WriteLine($"Enum.TryParse<Rank>(\"King\"): {kingParsed}, Rank = {kingRank}, совпадает с Rank.King: {kingRank == Rank.King}");

        bool jokerParsed = Enum.TryParse("Joker", out Rank jokerRank);
        Console.WriteLine($"Enum.TryParse<Rank>(\"Joker\"): {jokerParsed}, исключения нет, значение по умолчанию: {jokerRank}");
    }

    static void DemonstrateItems()
    {
        Console.WriteLine("Вариант 2. RPG-предмет");

        var items = new List<Item>
        {
            new Item("Меч дракона", ItemRarity.Legendary, ItemSlot.Weapon),
            new Item("Кожаный доспех", ItemRarity.Common, ItemSlot.Armor),
            new Item("Кольцо мага", ItemRarity.Rare, ItemSlot.Accessory),
            new Item("Клинок ночи", ItemRarity.Epic, ItemSlot.Weapon),
            new Item("Плащ странника", ItemRarity.Common, ItemSlot.Armor)
        };

        Console.WriteLine($"items[0] до изменения копии: {items[0]}");

        Item copy = items[0];
        copy.Rarity = ItemRarity.Common;

        Console.WriteLine($"копия после изменения Rarity: {copy}");
        Console.WriteLine($"items[0] после изменения копии: {items[0]}");
        Console.WriteLine($"коллекция не изменилась: {items[0].Rarity == ItemRarity.Legendary}");

        Console.WriteLine();

        bool epicParsed = Enum.TryParse("Epic", out ItemRarity epicRarity);
        Console.WriteLine($"Enum.TryParse<ItemRarity>(\"Epic\"): {epicParsed}, Rarity = {epicRarity}, совпадает с ItemRarity.Epic: {epicRarity == ItemRarity.Epic}");

        bool mythicParsed = Enum.TryParse("Mythic", out ItemRarity mythicRarity);
        Console.WriteLine($"Enum.TryParse<ItemRarity>(\"Mythic\"): {mythicParsed}, исключения нет, значение по умолчанию: {mythicRarity}");
    }
}
