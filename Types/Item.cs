
using _2D_Satisfactory.Data;
using System.Collections.Generic;

namespace _2D_Satisfactory.Types;

/// <summary>
/// Represents an item in the game, including its properties such as ID, name, plural form, icon index, and quantities required and available.
/// </summary>
public class Item
{
    #region Public Properties

    /// <summary>
    /// Gets the unique identifier for the item.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the name of the item.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the plural form of the item's name.
    /// </summary>
    public string Plural { get; }

    /// <summary>
    /// Gets the index of the icon representing the item in the game's UI.
    /// </summary>
    public int IconIndex { get; }

    /// <summary>
    /// Gets or sets the quantity of the item required for a specific recipe or process. This property is nullable, indicating that it may not always be applicable.
    /// </summary>
    public int? QuantityRequired { get; set; }

    /// <summary>
    /// Gets or sets the quantity of the item currently available in the player's inventory or storage. This property is nullable, indicating that it may not always be applicable.
    /// </summary>
    public int? QuantityAvailable { get; set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="Item"/> class with the specified properties.
    /// </summary>
    /// <param name="id">The unique identifier for the item.</param>
    /// <param name="name">The name of the item.</param>
    /// <param name="plural">The plural form of the item's name.</param>
    /// <param name="iconIndex">The index of the icon representing the item in the game's UI.</param>
    /// <param name="quantityRequired">The quantity of the item required for a specific recipe or process.</param>
    /// <param name="quantityAvailable">The quantity of the item currently available in the player's inventory or storage.</param>
    public Item(
        string id, 
        string name, 
        string plural, 
        int iconIndex, 
        int? quantityRequired = null, 
        int? quantityAvailable = null
    )
    {
        Id = id;
        Name = name;
        Plural = plural;
        IconIndex = iconIndex;
        QuantityRequired = quantityRequired;
        QuantityAvailable = quantityAvailable;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Item"/> class based on a <see cref="Recipe.Item"/> object, mapping its properties to the corresponding properties of the <see cref="Item"/> class.
    /// </summary>
    /// <param name="recipeItem">The <see cref="Recipe.Item"/> object containing the item's properties.</param>
    public Item(KeyValuePair<string, int> recipeItem)
    {
        var item = Items.Get(recipeItem.Key);
        Id = recipeItem.Key;
        Name = item.Name;
        Plural = item.Plural;
        IconIndex = item.IconIndex;
        QuantityRequired = recipeItem.Value;
        QuantityAvailable = 0;
    }

    public Item(string id, int quantityRequired = 0, int quantityAvailable = 0)
    {
        var item = Items.Get(id);
        Id = id;
        Name = item.Name;
        Plural = item.Plural;
        IconIndex = item.IconIndex;
        QuantityRequired = quantityRequired;
        QuantityAvailable = quantityAvailable;
    }

    #endregion
}
