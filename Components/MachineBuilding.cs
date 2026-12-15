using _2D_Satisfactory.Data;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

#nullable enable

namespace _2D_Satisfactory.Components;

/// <summary>
/// Represents a machine building in the game, which is a specific type of building that processes items based on a recipe. This class extends the <see cref="Building"/> class and includes additional properties and methods related to recipes, input and output items, and processing progress.
/// </summary>
public class MachineBuilding : Building
{
    #region Private Fields

    [JsonInclude, JsonPropertyName("TimeCompleted")]
    private float _timeCompleted;

    private string _recipeId;

    [JsonInclude, JsonPropertyName("Input")]
    private List<Recipe.Item> _input;
    
    [JsonInclude, JsonPropertyName("Output")]
    private List<Recipe.Item> _output;

    #endregion

    #region Public Properties
    
    /// <summary>
    /// Gets or sets the unique identifier for the recipe associated with this machine building. When set, it updates the input and output items based on the new recipe and resets the processing time.
    /// </summary>
    public string RecipeId
    {
        get => _recipeId;
        set
        {
            if (_recipeId == value) return;
            _recipeId = value;
            SetInputAndOutput();
            _timeCompleted = 0;
        }
    }

    /// <summary>
    /// Gets the recipe associated with this machine building, retrieved from the game's data using the <see cref="Recipes.Get(string)"/> method. This property is marked with <see cref="JsonIgnore"/> to exclude it from JSON serialization.
    /// </summary>
    [JsonIgnore]
    public Recipe? Recipe => Recipes.Get(_recipeId);

    /// <summary>
    /// Gets the list of input items required for the recipe associated with this machine building. This property is marked with <see cref="JsonIgnore"/> to exclude it from JSON serialization.
    /// </summary>
    [JsonIgnore]
    public List<Recipe.Item> Input => _input;

    /// <summary>
    /// Gets the list of output items produced by the recipe associated with this machine building. This property is marked with <see cref="JsonIgnore"/> to exclude it from JSON serialization.
    /// </summary>
    [JsonIgnore]
    public List<Recipe.Item> Output => _output;

    /// <summary>
    /// Gets the progress of the current processing operation as a float value between 0 and 1, representing the fraction of time completed relative to the total time required for the recipe. This property is marked with <see cref="JsonIgnore"/> to exclude it from JSON serialization.
    /// </summary>
    [JsonIgnore]
    public float Progress => _timeCompleted / (Recipe?.Time ?? 1f);

    /// <summary>
    /// Gets a boolean value indicating whether the machine building is currently processing items. This property checks if all input items have sufficient quantities available to meet the requirements of the recipe. It is marked with <see cref="JsonIgnore"/> to exclude it from JSON serialization.
    /// </summary>
    [JsonIgnore]
    public bool IsProcessing => _input.All(item => item.QuantityAvailable >= item.QuantityRequired);

    #endregion

    #region Constructor
    
    /// <summary>
    /// Initializes a new instance of the <see cref="MachineBuilding"/> class with the specified ID, location, recipe ID, and optional orientation. This constructor sets up the initial state of the machine building, including its input and output items based on the provided recipe ID.
    /// </summary>
    /// <param name="id">The unique identifier for the machine building.</param>
    /// <param name="location">The location of the machine building in the game world.</param>
    /// <param name="recipeId">The unique identifier for the recipe associated with this machine building.</param>
    /// <param name="orientation">The optional orientation of the machine building.</param>
    public MachineBuilding(string id, Point location, string recipeId, BuildingDirectionFrame orientation)
        : base(id, location, orientation)
    {
        _timeCompleted = 0;
        _recipeId = recipeId;
        _input = new List<Recipe.Item>();
        _output = new List<Recipe.Item>();
        SetInputAndOutput();
    }

    #endregion

    #region Public Methods
    
    /// <summary>
    /// Updates the progress of the current processing operation based on the elapsed time (deltaTime). This method checks if all input items have sufficient quantities available to meet the requirements of the recipe. If they do, it increments the processing time and, when the required time for the recipe is reached, it consumes the input items and produces the output items. If any input item is insufficient, the processing time is reset to zero.
    /// </summary>
    /// <param name="deltaTime">The elapsed time since the last update, used to increment the processing progress.</param>
    /// <exception cref="InvalidOperationException">Thrown if the recipe has an invalid time value (less than or equal to zero).</exception>
    public void UpdateProgress(float deltaTime)
    {
        float recipeTime = Recipe?.Time ?? 0;
        if (recipeTime <= 0) throw new InvalidOperationException($"Recipe '{Recipe?.Id}' has an invalid time value of {recipeTime}. Ensure that the recipe is properly defined with a valid time.");

        if (!IsProcessing)
        {
            _timeCompleted = 0;
            return;
        }

        _timeCompleted += deltaTime;

        if (_timeCompleted >= recipeTime)
        {
            _timeCompleted -= recipeTime;
            _input.ForEach(item => item.QuantityAvailable -= item.QuantityRequired);
            _output.ForEach(item => item.QuantityAvailable += item.QuantityRequired);
        }
    }

    #endregion

    #region Private Methods
    
    /// <summary>
    /// Sets the input and output items for the machine building based on the current recipe. This method retrieves the input and output items from the recipe and initializes them with their respective quantities required and available. Before resetting the lists, it moves any available input and output items back to the player's inventory to prevent loss of items.
    /// </summary>
    private void SetInputAndOutput()
    {
        // Move any available input and output items back to the player's inventory before resetting the lists.
        MoveItemsToInventory(_input);
        MoveItemsToInventory(_output);

        _input = SetItems(Recipe?.Input);
        _output = SetItems(Recipe?.Output);
    }

    private List<Recipe.Item> SetItems(List<Recipe.Item>? items) 
    {
        return items?.Select(i => new Recipe.Item(i.Id, i.QuantityRequired, i.QuantityAvailable)).ToList() ?? new List<Recipe.Item>();
    }

    /// <summary>
    /// Moves any available items from the specified list of recipe items back to the player's inventory. This method iterates through the provided list of items and, for each item with a quantity available greater than zero, it adds that quantity to the player's inventory and resets the item's available quantity to zero. This ensures that any items not used in processing are not lost when changing recipes or resetting the machine building's state.
    /// </summary>
    /// <param name="items">The list of recipe items to be moved back to the player's inventory.</param>
    private void MoveItemsToInventory(List<Recipe.Item> items)
    {
        foreach (var item in items)
        {
            if (item.QuantityAvailable > 0)
            {
                if (!GameData.PlayerInventory.ContainsKey(item.Id)) GameData.PlayerInventory[item.Id] = 0;
                GameData.PlayerInventory[item.Id] += item.QuantityAvailable;
                item.QuantityAvailable = 0;
            }
        }
    }

    #endregion
}
