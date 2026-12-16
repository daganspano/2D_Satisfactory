using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

/// <summary>
/// Represents a display component for showing the player's crafting inventory in the game.
/// </summary>
public class CraftInventoryDisplay : DrawableGameComponent
{
    #region Private Fields

    private readonly Background _background;
    private readonly int _padding;
    private readonly List<ItemsDisplay> _itemsDisplays;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="CraftInventoryDisplay"/> class with the specified parameters.
    /// </summary>
    /// <param name="game">The game instance to which this component belongs.</param>
    /// <param name="bounds">The bounds of the inventory display.</param>
    /// <param name="padding">The padding inside the inventory display.</param>
    /// <param name="getCraftingInfo">A delegate to get crafting information.</param>
    /// <param name="moveItems">A delegate to handle moving items.</param>
    public CraftInventoryDisplay(Game game, Rectangle bounds, int padding, GetCraftingInfoDelegate getCraftingInfo, MoveItemsDelegate moveItems) : base(game)
    {
        _background = new Background(game, bounds, Color.Black * 0.8f);
        _padding = padding;

        _itemsDisplays = new List<ItemsDisplay>
        {
            new RelevantItems(
                game, 
                position: new Vector2(bounds.X + padding, bounds.Y + padding),
                width: bounds.Width - 2 * padding, 
                getCraftingInfo, 
                moveItems
            ),
            new ItemsDisplay(
                game, 
                position: new Vector2(bounds.X + padding, bounds.Y + padding),
                width: bounds.Width - 2 * padding, 
                allowKeyboardAndGamepadInteraction: false,
                labelText: "All Items"
            )
        };
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content for the inventory display, including the background, relevant items, and font.
    /// </summary>
    protected override void LoadContent()
    {        
        // Load background
        _background.Initialize();

        // Load relevant items
        foreach (var itemsDisplay in _itemsDisplays) itemsDisplay.Initialize();
    }

    /// <summary>
    /// Updates the state of the inventory display, including the relevant items, based on the game time.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        foreach (var itemsDisplay in _itemsDisplays) itemsDisplay.Update(gameTime);

        _itemsDisplays[1].Position = _itemsDisplays[0].Position + new Vector2(0, _itemsDisplays[0].Height + 2 * _padding);
    }

    /// <summary>
    /// Draws the inventory display, including the background and relevant items, based on the game time.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Draw(GameTime gameTime)
    {
        // Draw background
        _background.Draw(gameTime);

        // Draw relevant items
        foreach (var itemsDisplay in _itemsDisplays) itemsDisplay.Draw(gameTime);
    }

    #endregion
}