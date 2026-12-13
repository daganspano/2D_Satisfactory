using System;
using System.Collections.Generic;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Screens.Crafting;

/// <summary>
/// Handles the crafting logic for the game, including managing recipes, tracking crafting progress, and updating the display with relevant information.
/// </summary>
public class CraftHandler : GameComponent
{
    #region Private Fields

    private List<Recipe> _recipes;
    private Recipe _selectedRecipe;
    private List<Recipe.Item> _inputItems;
    private List<Recipe.Item> _outputItems;
    private bool _isCrafting;
    private int _hitsCompleted;
    private double _hitTimer;
    private static double _hitSpeed = 0.25;
    private double _completeHoldTimer;
    private static double _completeHoldDuration = 0.1;

    #endregion

    #region Public Properties

    public List<Recipe> Recipes => _recipes;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the CraftHandler class with the specified game and display update delegate.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="updateDisplayInfo">The delegate used to update the crafting display.</param>
    public CraftHandler(Game game) : base(game)
    {
        _recipes = Data.GetRecipesForMachine("bench");
        _selectedRecipe = _recipes[0];
        _inputItems = new List<Recipe.Item>();
        _outputItems = new List<Recipe.Item>();
        SetRecipeItems();
        _hitsCompleted = 0;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Toggles the crafting state. If crafting is currently active, it will stop crafting; if it is inactive, it will start crafting. Validates the availability of required items before toggling.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the required items for crafting are not available.</exception>
    public void ToggleCrafting()
    {
        try
        {
            ValidateCraftingAvailability();
            _isCrafting = !_isCrafting;
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
            _isCrafting = false;
        }
        
        _hitsCompleted = 0;
        _hitTimer = 0;
        _completeHoldTimer = 0;
    }

    public void SetSelectedRecipe(int recipeIndex)
    {
        if (recipeIndex < 0 || recipeIndex >= _recipes.Count) throw new ArgumentOutOfRangeException(nameof(recipeIndex), "Invalid recipe index.");
        if (_selectedRecipe == _recipes[recipeIndex]) return;
        _selectedRecipe = _recipes[recipeIndex];
        SetRecipeItems();
        _isCrafting = false;
        _hitsCompleted = 0;
        _hitTimer = 0;
        _completeHoldTimer = 0;
    }

    public int GetSelectedRecipeIndex() => _recipes.IndexOf(_selectedRecipe);

    public (string pluralRecipeName, List<Recipe.Item> inputItems, List<Recipe.Item> outputItems, float progress) GetCraftingInfo()
    {
        float progress = _completeHoldTimer > 0 ? 1f : _hitsCompleted / (_selectedRecipe.Hits ?? 1f);
        return (_selectedRecipe.Plural, _inputItems, _outputItems, progress);
    }

    #endregion

    #region Override Methods

    /// <summary>
    /// Updates the crafting process based on the elapsed game time. If crafting is active, it checks for item availability, increments the hit timer, and processes completed hits to update the player's inventory accordingly.
    /// </summary>
    /// <param name="gameTime">The elapsed game time since the last update.</param>
    /// <exception cref="InvalidOperationException">Thrown if the required items for crafting are not available.</exception>
    public override void Update(GameTime gameTime)
    {
        SyncQuantitiesWithInventory();

        if (_completeHoldTimer > 0) _completeHoldTimer -= gameTime.ElapsedGameTime.TotalSeconds;

        if (_isCrafting)
        {
            try
            {
                ValidateCraftingAvailability();
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
                _isCrafting = false;
                return;
            }
        
            _hitTimer += gameTime.ElapsedGameTime.TotalSeconds;

            if (_hitTimer >= _hitSpeed)
            {
                _hitsCompleted++;
                _hitTimer = 0;

                if (_hitsCompleted >= (_selectedRecipe.Hits ?? 0))
                {
                    // Remove input items from inventory
                    foreach (var inputItem in _selectedRecipe.Input)
                    {
                        if (!GameData.PlayerInventory.ContainsKey(inputItem.Id)) throw new InvalidOperationException($"Not enough {inputItem.Id} to craft {_selectedRecipe.Name}.");
                        GameData.PlayerInventory[inputItem.Id] -= inputItem.QuantityRequired;

                        _inputItems.Find(item => item.Id == inputItem.Id).QuantityAvailable -= inputItem.QuantityRequired;
                    }

                    // Add output items to inventory
                    foreach (var outputItem in _selectedRecipe.Output)
                    {
                        if (!GameData.PlayerInventory.ContainsKey(outputItem.Id)) GameData.PlayerInventory[outputItem.Id] = 0;
                        GameData.PlayerInventory[outputItem.Id] += outputItem.QuantityRequired;

                        _outputItems.Find(item => item.Id == outputItem.Id).QuantityAvailable += outputItem.QuantityRequired;
                    }
                    
                    _hitsCompleted = 0;
                    _completeHoldTimer = _completeHoldDuration;
                }
            }
        }
    }

    #endregion

    #region Private Methods

    private void SetRecipeItems()
    {
        // Set input items
        _inputItems.Clear();
        foreach (Recipe.Item recipeItem in _selectedRecipe.Input)
        {
            Item item = Data.GetItem(recipeItem.Id);
            _inputItems.Add(new Recipe.Item
            (
                item.Id,
                recipeItem.QuantityRequired,
                quantityAvailable: GameData.PlayerInventory.ContainsKey(item.Id) ? GameData.PlayerInventory[item.Id] : 0
            ));
        }

        // Set output items
        _outputItems.Clear();
        foreach (Recipe.Item recipeItem in _selectedRecipe.Output)
        {
            Item item = Data.GetItem(recipeItem.Id);
            _outputItems.Add(new Recipe.Item
            (
                item.Id,
                recipeItem.QuantityRequired,
                quantityAvailable: GameData.PlayerInventory.ContainsKey(item.Id) ? GameData.PlayerInventory[item.Id] : 0
            ));
        }
    }

    private void SyncQuantitiesWithInventory()
    {
        foreach (Recipe.Item item in _inputItems)
            item.QuantityAvailable = GameData.PlayerInventory.GetValueOrDefault(item.Id);
        foreach (Recipe.Item item in _outputItems)
            item.QuantityAvailable = GameData.PlayerInventory.GetValueOrDefault(item.Id);
    }

    /// <summary>
    /// Validates whether the player has enough of each required input item to craft the selected recipe. If any required item is insufficient, an InvalidOperationException is thrown with a message indicating the missing item and the recipe name.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if the required items for crafting are not available.</exception>
    private void ValidateCraftingAvailability()
    {
        if (_selectedRecipe == null) throw new InvalidOperationException("No recipe selected.");
        for (int i = 0; i < _selectedRecipe.Input.Count; i++)
        {
            var inputItem = _selectedRecipe.Input[i];
            if (!GameData.PlayerInventory.ContainsKey(inputItem.Id) || GameData.PlayerInventory[inputItem.Id] < inputItem.QuantityRequired)
            {
                throw new InvalidOperationException($"Not enough {inputItem.Id} to craft {_selectedRecipe.Name}.");
            }
        }
    }

    #endregion
}