using _2D_Satisfactory.Components;
using _2D_Satisfactory.Components.Machines.PopUpDisplay;
using _2D_Satisfactory.Data;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.AssemblerClasses;

public class AssemblerScreen : MachineScreen
{
    #region Private Fields

    private readonly List<Recipe> _recipes;
    private readonly SetSelectedRecipeDelegate _setSelectedRecipe;
    private readonly GetSelectedRecipeIndexDelegate _getSelectedRecipeIndex;
    private readonly GetCraftingInfoDelegate _getCraftingInfo;
    private readonly MoveItemsDelegate _moveItems;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the AssemblerScreen class, creating the handler that connects the screen to the assembler the player is interacting with.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="getMachine">Gets the machine the player is currently interacting with, or null if there is none.</param>
    public AssemblerScreen(Game game, Func<MachineBuilding> getMachine) : base(game)
    {
        var assemblerHandler = new AssemblerHandler(game, getMachine);

        _recipes = Recipes.GetForMachine("assembler");
        _setSelectedRecipe = assemblerHandler.SetSelectedRecipe;
        _getSelectedRecipeIndex = assemblerHandler.GetSelectedRecipeIndex;
        _getCraftingInfo = assemblerHandler.GetCraftingInfo;
        _moveItems = assemblerHandler.MoveItems;

        Components.Add(assemblerHandler);
    }

    #endregion

    #region MachineScreen Methods

    /// <summary>
    /// Gets the recipes that can be made in the assembler.
    /// </summary>
    /// <returns>The list of assembler recipes.</returns>
    protected override List<Recipe> GetRecipes() => _recipes;

    /// <summary>
    /// Gets the delegate used to set the assembler's selected recipe.
    /// </summary>
    /// <returns>The delegate that sets the selected recipe.</returns>
    protected override SetSelectedRecipeDelegate GetSetSelectedRecipe() => _setSelectedRecipe;

    /// <summary>
    /// Gets the delegate used to get the index of the assembler's selected recipe.
    /// </summary>
    /// <returns>The delegate that gets the selected recipe index.</returns>
    protected override GetSelectedRecipeIndexDelegate GetGetSelectedRecipeIndex() => _getSelectedRecipeIndex;

    /// <summary>
    /// Gets the delegate used to get the assembler's current crafting information.
    /// </summary>
    /// <returns>The delegate that gets the crafting information.</returns>
    protected override GetCraftingInfoDelegate GetGetCraftingInfo() => _getCraftingInfo;

    /// <summary>
    /// Gets the delegate used to move items between the player's inventory and the assembler.
    /// </summary>
    /// <returns>The delegate that moves items.</returns>
    protected override MoveItemsDelegate GetMoveItems() => _moveItems;

    #endregion
}