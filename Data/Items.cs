using _2D_Satisfactory.Types;
using System.Collections.Generic;

#nullable enable

namespace _2D_Satisfactory.Data;

/// <summary>
/// Represents a static class that provides access to the game's item data, including a list of items and methods to retrieve items by ID or index.
/// </summary>
public static class Items
{
    #region Private Fields

    // A private static list of items available in the game, each represented by an instance of the Item class.
    private static readonly List<Item> _itemList =
    [
        new Item("ironOre", "Iron Ore", "Iron Ore", 0),
        new Item("ironIngot", "Iron Ingot", "Iron Ingots", 1),
        new Item("ironPlate", "Iron Plate", "Iron Plates", 2),
        new Item("ironRod", "Iron Rod", "Iron Rods", 3),
        new Item("screws", "Screws", "Screws", 4),
        new Item("reinforcedIronPlate", "Reinforced Iron Plate", "Reinforced Iron Plates", 5),
        new Item("rotor", "Rotor", "Rotors", 6),
        new Item("smartPlate", "Smart Plate", "Smart Plates", 7)
    ];
    
    #endregion

    #region Public Methods

    /// <summary>
    /// Retrieves the complete list of items available in the game.
    /// </summary>
    /// <returns>A list of all items available in the game.</returns>
    public static List<Item> Get() => _itemList;

    /// <summary>
    /// Retrieves an item from the list based on its unique identifier (ID).
    /// </summary>
    /// <param name="id">The unique identifier of the item to retrieve.</param>
    /// <returns>The item with the specified ID, or null if not found.</returns>
    public static Item? Get(string id) => _itemList.Find(i => i.Id == id);

    /// <summary>
    /// Retrieves an item from the list based on its index in the list.
    /// </summary>
    /// <param name="index">The index of the item to retrieve.</param>
    /// <returns>The item at the specified index.</returns>
    public static Item Get(int index) => _itemList[index];

    #endregion
}