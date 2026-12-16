using _2D_Satisfactory.Components.Machines.PopUpDisplay;
using _2D_Satisfactory.Data;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.Crafting;

public class CraftingScreen : MachineScreen
{
    #region Private Fields

    private readonly Game _game;
    private readonly List<Recipe> _recipes;
    private readonly SetSelectedRecipeDelegate _setSelectedRecipe;
    private readonly GetSelectedRecipeIndexDelegate _getSelectedRecipeIndex;
    private readonly Action _toggleCrafting;
    private readonly GetCraftingInfoDelegate _getCraftingInfo;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the CraftingScreen class, creating the handler that manages crafting at the crafting bench.
    /// </summary>
    /// <param name="game">The game instance.</param>
    public CraftingScreen(Game game) : base(game)
    {        
        _game = game;

        CraftHandler craftHandler = new CraftHandler(game);

        _recipes = Recipes.GetForMachine("bench");
        _setSelectedRecipe = craftHandler.SetSelectedRecipe;
        _getSelectedRecipeIndex = craftHandler.GetSelectedRecipeIndex;
        _toggleCrafting = craftHandler.ToggleCrafting;
        _getCraftingInfo = craftHandler.GetCraftingInfo;
        
        Components.Add(craftHandler);
    }

    #endregion

    #region MachineScreen Methods

    /// <summary>
    /// Gets the recipes that can be crafted at the crafting bench.
    /// </summary>
    /// <returns>The list of crafting bench recipes.</returns>
    protected override List<Recipe> GetRecipes() => _recipes;

    /// <summary>
    /// Gets the delegate used to set the selected recipe.
    /// </summary>
    /// <returns>The delegate that sets the selected recipe.</returns>
    protected override SetSelectedRecipeDelegate GetSetSelectedRecipe() => _setSelectedRecipe;

    /// <summary>
    /// Gets the delegate used to get the index of the selected recipe.
    /// </summary>
    /// <returns>The delegate that gets the selected recipe index.</returns>
    protected override GetSelectedRecipeIndexDelegate GetGetSelectedRecipeIndex() => _getSelectedRecipeIndex;

    /// <summary>
    /// Gets the delegate used to get the current crafting information.
    /// </summary>
    /// <returns>The delegate that gets the crafting information.</returns>
    protected override GetCraftingInfoDelegate GetGetCraftingInfo() => _getCraftingInfo;

    /// <summary>
    /// Gets the craft button, which is displayed below the craft display.
    /// </summary>
    /// <returns>The craft button component.</returns>
    protected override DrawableGameComponent GetBottomDisplay() => new CraftButton(_game, _toggleCrafting);

    /// <summary>
    /// Gets a delegate that does nothing, because the crafting bench uses items directly from the player's inventory.
    /// </summary>
    /// <returns>A delegate that ignores requests to move items.</returns>
    protected override MoveItemsDelegate GetMoveItems() => (_, _, _) => {};

    #endregion
}