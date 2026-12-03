using _2D_Satisfactory.Components.Machines.PopUpDisplay;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.AssemblerClasses;

public class AssemblerScreen : MachineScreen
{
    private List<Recipe> _recipes;
    private SetSelectedRecipeDelegate _setSelectedRecipe;
    private GetSelectedRecipeIndexDelegate _getSelectedRecipeIndex;
    private GetCraftingInfoDelegate _getCraftingInfo;
    private MoveItemsDelegate _moveItems;

    public AssemblerScreen(Game game, Func<MachineBuilding> getMachine) : base(game)
    {
        var assemblerHandler = new AssemblerHandler(game, getMachine);

        _recipes = Data.GetRecipesForMachine("assembler");
        _setSelectedRecipe = assemblerHandler.SetSelectedRecipe;
        _getSelectedRecipeIndex = assemblerHandler.GetSelectedRecipeIndex;
        _getCraftingInfo = assemblerHandler.GetCraftingInfo;
        _moveItems = assemblerHandler.MoveItems;

        Components.Add(assemblerHandler);
    }

    protected override List<Recipe> GetRecipes() => _recipes;

    protected override SetSelectedRecipeDelegate GetSetSelectedRecipe() => _setSelectedRecipe;

    protected override GetSelectedRecipeIndexDelegate GetGetSelectedRecipeIndex() => _getSelectedRecipeIndex;

    protected override GetCraftingInfoDelegate GetGetCraftingInfo() => _getCraftingInfo;

    protected override MoveItemsDelegate GetMoveItems() => _moveItems;
}