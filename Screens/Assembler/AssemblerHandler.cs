using _2D_Satisfactory.Components;
using _2D_Satisfactory.Data;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.AssemblerClasses;

public class AssemblerHandler : GameComponent
{
    #region Private Fields

    // Resolved on every use: GameData.Buildings is empty until a game is started and is replaced on every new/loaded game.
    private readonly Func<MachineBuilding> _getMachine;
    private readonly List<Recipe> _recipes;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the AssemblerHandler class with the specified game and a way to get the assembler the player is interacting with.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="getMachine">Gets the machine the player is currently interacting with, or null if there is none.</param>
    public AssemblerHandler(Game game, Func<MachineBuilding> getMachine) : base(game)
    {
        _getMachine = getMachine;
        _recipes = Recipes.GetForMachine("assembler");
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Sets the recipe of the current machine to the recipe at the specified index.
    /// </summary>
    /// <param name="recipeIndex">The index of the recipe in the list of assembler recipes.</param>
    public void SetSelectedRecipe(int recipeIndex)
    {
        MachineBuilding machine = _getMachine();
        if (machine != null) machine.RecipeId = _recipes[recipeIndex].Id;
    }

    /// <summary>
    /// Gets the index of the current machine's recipe in the list of assembler recipes.
    /// </summary>
    /// <returns>The index of the selected recipe, or -1 if there is no current machine.</returns>
    public int GetSelectedRecipeIndex()
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return -1;
        return _recipes.FindIndex(r => r.Id == machine.Recipe.Id);
    }

    /// <summary>
    /// Gets the crafting information of the current machine.
    /// </summary>
    /// <returns>The plural name of the machine's recipe, its input items, its output items, and its progress. Empty values are returned if there is no current machine.</returns>
    public (string pluralRecipeName, List<Recipe.Item> inputItems, List<Recipe.Item> outputItems, float progress) GetCraftingInfo()
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return ("", [], [], 0f);
        return (machine.Recipe.Plural, machine.Input, machine.Output, machine.Progress);
    }

    /// <summary>
    /// Moves items between the player's inventory and the current machine.
    /// </summary>
    /// <param name="itemId">The id of the item to move.</param>
    /// <param name="toMachine">Indicates whether to move the items to the machine (true) or to the player's inventory (false).</param>
    /// <param name="howMany">How many items to move, either "all" or "one".</param>
    /// <exception cref="InvalidOperationException">Thrown if there is no current machine, or if the player does not have the item when moving it to the machine.</exception>
    public void MoveItems(string itemId, bool toMachine, string howMany)
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) throw new InvalidOperationException("Machine is null. Ensure that the machine is properly initialized before calling MoveItems.");

        var itemInMachine = toMachine
            ? machine.Input.Find(item => item.Id == itemId)
            : machine.Output.Find(item => item.Id == itemId) ?? machine.Input.Find(item => item.Id == itemId);
        if (itemInMachine == null) return;

        if (toMachine)
        {
            if (!GameData.PlayerInventory.ContainsKey(itemId)) throw new InvalidOperationException($"Item ID '{itemId}' does not exist in the player's inventory.");

            int amountInInventory = GameData.PlayerInventory[itemId];
            if (amountInInventory <= 0) throw new InvalidOperationException($"No items of ID '{itemId}' are available in the player's inventory to move.");

            GameData.PlayerInventory[itemId] = howMany == "all" ? 0 : GameData.PlayerInventory[itemId] - 1;
            itemInMachine.QuantityAvailable = howMany == "all" ? itemInMachine.QuantityAvailable + amountInInventory : itemInMachine.QuantityAvailable + 1;
        }
        else
        {
            int amountInMachine = itemInMachine.QuantityAvailable;
            if (itemInMachine.QuantityAvailable <= 0) return;
            if (!GameData.PlayerInventory.ContainsKey(itemId)) GameData.PlayerInventory[itemId] = 0;

            GameData.PlayerInventory[itemId] = howMany == "all" ? GameData.PlayerInventory[itemId] + amountInMachine : GameData.PlayerInventory[itemId] + 1;
            itemInMachine.QuantityAvailable = howMany == "all" ? 0 : itemInMachine.QuantityAvailable - 1;
        }
    }

    #endregion
}