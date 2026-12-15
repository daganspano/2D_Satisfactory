using _2D_Satisfactory.Screens;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

/// <summary>
/// Delegate for setting the selected recipe of a machine.
/// </summary>
/// <param name="recipeIndex">The index of the recipe to select.</param>
public delegate void SetSelectedRecipeDelegate(int recipeIndex);

/// <summary>
/// Delegate for getting the index of the currently selected recipe of a machine.
/// </summary>
/// <returns>The index of the currently selected recipe.</returns>
public delegate int GetSelectedRecipeIndexDelegate();

/// <summary>
/// Delegate for getting the current crafting information of a machine.
/// </summary>
/// <returns>The plural name of the selected recipe, its input items, its output items, and the crafting progress from 0 to 1.</returns>
public delegate (string pluralRecipeName, List<Recipe.Item> inputItems, List<Recipe.Item> outputItems, float progress) GetCraftingInfoDelegate();

/// <summary>
/// Delegate for moving items between the player's inventory and a machine.
/// </summary>
/// <param name="itemId">The id of the item to move.</param>
/// <param name="toMachine">Indicates whether to move the items to the machine (true) or to the player's inventory (false).</param>
/// <param name="howMany">How many items to move, either "all" or "one".</param>
public delegate void MoveItemsDelegate(string itemId, bool toMachine, string howMany);

public abstract class MachineScreen : Screen
{
    #region Private Fields

    private readonly Game _game;
    private Rectangle _backgroundBounds;
    private Rectangle _recipeSelectorBounds;
    private Rectangle _inventoryDisplayBounds;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the MachineScreen class and sets up the bounds of its background, recipe selector, and inventory display.
    /// </summary>
    /// <param name="game">The game instance.</param>
    public MachineScreen(Game game)
    {
        _game = game;

        InitializeBounds();
    }

    #endregion

    #region Protected Methods

    /// <summary>
    /// Gets the recipes that can be selected on this machine screen.
    /// </summary>
    /// <returns>The list of recipes to display in the recipe selector.</returns>
    protected abstract List<Recipe> GetRecipes();

    /// <summary>
    /// Gets the delegate used to set the selected recipe.
    /// </summary>
    /// <returns>The delegate that sets the selected recipe.</returns>
    protected abstract SetSelectedRecipeDelegate GetSetSelectedRecipe();

    /// <summary>
    /// Gets the delegate used to get the index of the currently selected recipe.
    /// </summary>
    /// <returns>The delegate that gets the selected recipe index.</returns>
    protected abstract GetSelectedRecipeIndexDelegate GetGetSelectedRecipeIndex();

    /// <summary>
    /// Gets the delegate used to get the current crafting information.
    /// </summary>
    /// <returns>The delegate that gets the crafting information.</returns>
    protected abstract GetCraftingInfoDelegate GetGetCraftingInfo();

    /// <summary>
    /// Gets the delegate used to move items between the player's inventory and the machine.
    /// </summary>
    /// <returns>The delegate that moves items.</returns>
    protected abstract MoveItemsDelegate GetMoveItems();

    /// <summary>
    /// Gets an optional component to display below the craft display. Subclasses can override this method to add their own component.
    /// </summary>
    /// <returns>The component to display, or null if there is none.</returns>
    protected virtual DrawableGameComponent GetBottomDisplay()
    {
        return null;
    }

    #endregion

    #region Screen Methods

    /// <summary>
    /// Creates the components of the machine screen and loads their content.
    /// </summary>
    public override void LoadContent()
    {
        // Set Components
        SetComponents();

        base.LoadContent();
    }
    
    #endregion

    #region Private Methods

    /// <summary>
    /// Initializes the bounds of the background, which is centered on the screen, and of the recipe selector and inventory display inside of it.
    /// </summary>
    private void InitializeBounds()
    {
        // Background Bounds
        Point size = new(1000, 400);
        Point location = new(
            ((int)GameData.ScreenSize.X - size.X) / 2, 
            ((int)GameData.ScreenSize.Y - size.Y) / 2
        );
        _backgroundBounds = new Rectangle(location, size);

        // Recipe Selector Bounds
        location += new Point(8, 8);
        size.X = 300;
        size.Y -= 16;
        _recipeSelectorBounds = new Rectangle(location, size);
        
        location.X = _backgroundBounds.Right - size.X - 8;
        _inventoryDisplayBounds = new Rectangle(location, size);
    }

    /// <summary>
    /// Creates the background, recipe selector, craft display, optional bottom display, and inventory display, and adds them to the screen.
    /// </summary>
    private void SetComponents()
    {
        // Initialize Recipe Selector
        RecipeSelector recipeSelector = new(
            _game,
            _recipeSelectorBounds,
            recipes: GetRecipes(),
            setSelectedRecipe: GetSetSelectedRecipe(),
            getSelectedRecipeIndex: GetGetSelectedRecipeIndex()
        );

        // Initalize Background
        Background background = new(_game, _backgroundBounds, Color.Black * 0.4f);

        // Initialize Craft Display
        CraftDisplay craftDisplay = new(_game, getCraftingInfo: GetGetCraftingInfo(), moveItems: GetMoveItems());

        // Initialize Bottom Display
        DrawableGameComponent bottomDisplay = GetBottomDisplay();
        
        // Initialize Inventory Display
        CraftInventoryDisplay inventoryDisplay = new CraftInventoryDisplay(
            _game,
            _inventoryDisplayBounds,
            padding: 8,
            getCraftingInfo: GetGetCraftingInfo(),
            moveItems: GetMoveItems()
        );

        // Add components to the screen
        Components.Add(background);
        Components.Add(recipeSelector);
        Components.Add(craftDisplay);
        if (bottomDisplay != null) Components.Add(bottomDisplay);
        /** Add Inventory Display */
        Components.Add(inventoryDisplay);
    }

    #endregion
}