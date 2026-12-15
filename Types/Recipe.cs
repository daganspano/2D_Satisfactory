using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace _2D_Satisfactory.Types;

public class Recipe
{
    #region Item Type

    public class Item
    {
        #region Public Properties

        /// <summary>
        /// Gets the unique identifier for the item. This property is read-only and is set through the constructor.
        /// </summary>
        public string Id { get; }

        /// <summary>
        /// Gets the quantity of the item required for the recipe. This property is read-only and is set through the constructor.
        /// </summary>
        public int QuantityRequired { get; }

        /// <summary>
        /// Gets or sets the quantity of the item available in the player's inventory. This property can be modified to reflect changes in the inventory.
        /// </summary>
        public int QuantityAvailable { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Item"/> class with the specified item ID, quantity required, and optional quantity available. If the quantity available is not provided, it defaults to 0.
        /// </summary>
        /// <param name="id">The unique identifier for the item.</param>
        /// <param name="quantityRequired">The quantity of the item required for the recipe.</param>
        /// <param name="quantityAvailable">The quantity of the item available in the player's inventory. Defaults to 0 if not provided.</param>
        public Item(string id, int quantityRequired, int? quantityAvailable)
        {
            Id = id;
            QuantityRequired = quantityRequired;
            QuantityAvailable = quantityAvailable ?? 0;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Item"/> class with the specified item ID, quantity required, and quantity available. This constructor is marked with <see cref="JsonConstructor"/> to indicate that it should be used during JSON deserialization. The parameter types must match the property types exactly for successful deserialization.
        /// </summary>
        /// <param name="id">The unique identifier for the item.</param>
        /// <param name="quantityRequired">The quantity of the item required for the recipe.</param>
        /// <param name="quantityAvailable">The quantity of the item available in the player's inventory.</param>
        [JsonConstructor]
        public Item(string id, int quantityRequired, int quantityAvailable)
            : this(id, quantityRequired, (int?)quantityAvailable) { }

            #endregion
    }

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets the unique identifier for the recipe. This property is read-only and is set through the constructor.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the name of the recipe. This property is read-only and is set through the constructor.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the plural form of the recipe name. This property is read-only and is set through the constructor.
    /// </summary>
    public string Plural { get; }

    /// <summary>
    /// Gets the identifier of the machine associated with this recipe. This property is read-only and is set through the constructor.
    /// </summary>
    public string MachineId { get; }

    /// <summary>
    /// Gets the list of input items required for the recipe. This property is read-only and is set through the constructor.
    /// </summary>
    public List<Item> Input { get; }

    /// <summary>
    /// Gets the list of output items produced by the recipe. This property is read-only and is set through the constructor.
    /// </summary>
    public List<Item> Output { get; }

    /// <summary>
    /// Gets the number of hits required to complete the recipe. This property is read-only and is set through the constructor. It can be null if not applicable.
    /// </summary>
    public int? Hits { get; }

    /// <summary>
    /// Gets the time required to complete the recipe in seconds. This property is read-only and is set through the constructor. It can be null if not applicable.
    /// </summary>
    public float? Time { get; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="Recipe"/> class with the specified parameters. This constructor sets the properties of the recipe based on the provided values. The <paramref name="hits"/> and <paramref name="time"/> parameters are optional and can be null if not applicable.
    /// </summary>
    /// <param name="id">The unique identifier for the recipe.</param>
    /// <param name="name">The name of the recipe.</param>
    /// <param name="plural">The plural form of the recipe name.</param>
    /// <param name="machineId">The identifier of the machine associated with this recipe.</param>
    /// <param name="input">The list of input items required for the recipe.</param>
    /// <param name="output">The list of output items produced by the recipe.</param>
    /// <param name="hits">The number of hits required to complete the recipe. Can be null if not applicable.</param>
    /// <param name="time">The time required to complete the recipe in seconds. Can be null if not applicable.</param>
    public Recipe(
        string id, 
        string name, 
        string plural,
        string machineId, 
        List<Item> input, 
        List<Item> output, 
        int? hits = null, 
        float? time = null
    )
    {
        Id = id;
        Name = name;
        Plural = plural;
        MachineId = machineId;
        Input = input;
        Output = output;
        Hits = hits;
        Time = time;
    }

    #endregion
}
