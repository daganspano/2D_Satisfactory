using _2D_Satisfactory.Data;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

/// <summary>
/// Represents a display that shows items relevant to the current crafting information, allowing the player to interact with these items.
/// </summary>
public class RelevantItems : ItemsDisplay
{
    #region Private Fields

    private readonly GetCraftingInfoDelegate _getCraftingInfo;
    private readonly MoveItemsDelegate _moveItems;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="RelevantItems"/> class with the specified parameters, including the game instance, position, width, and delegates for getting crafting information and moving items.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="position">The position of the display on the screen.</param>
    /// <param name="width">The width of the display.</param>
    /// <param name="getCraftingInfo">The delegate for getting crafting information.</param>
    /// <param name="moveItems">The delegate for moving items.</param>
    public RelevantItems(
        Game game, 
        Vector2 position, 
        int width, 
        GetCraftingInfoDelegate getCraftingInfo,
        MoveItemsDelegate moveItems
    ) : base(
        game, 
        position, 
        width,
        labelText: "Relevant Items"
    )
    {
        _getCraftingInfo = getCraftingInfo;
        _moveItems = moveItems;
    }

    #endregion

    #region ItemsDisplay Methods

    /// <summary>
    /// Gets the items that are relevant to the current crafting information, combining both input and output items from the crafting process.
    /// </summary>
    /// <returns>The list of relevant items.</returns>
    protected override List<Item> GetItems()
    {
        (string _, List<Recipe.Item> inputItems, List<Recipe.Item> outputItems, float _) = _getCraftingInfo();
        List<Item> items = new List<Item>();

        foreach (var recipeItem in inputItems)
        {
            if (!GameData.PlayerInventory.ContainsKey(recipeItem.Id) || GameData.PlayerInventory[recipeItem.Id] <= 0) continue;
            Item item = Items.Get(recipeItem.Id);
            items.Add(item);
        }

        foreach (var recipeItem in outputItems)
        {
            if (!GameData.PlayerInventory.ContainsKey(recipeItem.Id) || GameData.PlayerInventory[recipeItem.Id] <= 0) continue;
            Item item = Items.Get(recipeItem.Id);
            items.Add(item);
        }

        return items;
    }

    /// <summary>
    /// Handles the left click action on an item, moving all of that item to the machine.
    /// </summary>
    /// <param name="itemId">The identifier of the item that was clicked.</param>
    protected override void HandleItemLeftClick(string itemId)
    {
        _moveItems(itemId, toMachine: true, howMany: "all");
    }

    /// <summary>
    /// Handles the right click action on an item, moving one of that item to the machine.
    /// </summary>
    /// <param name="itemId">The identifier of the item that was clicked.</param>
    protected override void HandleItemRightClick(string itemId)
    {
        _moveItems(itemId, toMachine: true, howMany: "one");
    }

    #endregion
}