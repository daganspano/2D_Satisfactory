using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

public delegate void SetSelectedRecipeDelegate(int recipeIndex);
public delegate int GetSelectedRecipeIndexDelegate();
public delegate (string pluralRecipeName, List<Recipe.Item> inputItems, List<Recipe.Item> outputItems, float progress) GetCraftingInfoDelegate();

public delegate void MoveItemsDelegate(string itemId, bool toMachine, string howMany);

public abstract class MachineScreen : Screen
{
    #region Private Fields

    private Game _game;
    private Rectangle _backgroundBounds;
    private Rectangle _recipeSelectorBounds;
    private Rectangle _inventoryDisplayBounds;

    #endregion

    #region Constructor

    public MachineScreen(Game game) : base(ScreenState.Inactive)
    {
        _game = game;

        InitializeBounds();
    }

    #endregion

    #region Abstract Methods

    protected abstract List<Recipe> GetRecipes();

    protected abstract SetSelectedRecipeDelegate GetSetSelectedRecipe();

    protected abstract GetSelectedRecipeIndexDelegate GetGetSelectedRecipeIndex();

    protected abstract GetCraftingInfoDelegate GetGetCraftingInfo();

    protected abstract MoveItemsDelegate GetMoveItems();

    #endregion

    #region Virtual Methods

    protected virtual DrawableGameComponent GetBottomDisplay()
    {
        return null;
    }

    #endregion

    #region Override Methods

    public override void LoadContent()
    {
        // Set Components
        setComponents();

        base.LoadContent();
    }
    
    #endregion

    #region Private Methods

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

    protected void setComponents()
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