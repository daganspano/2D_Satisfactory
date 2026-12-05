using Microsoft.Xna.Framework;
using _2D_Satisfactory.Screens.MainGame;
using System.Collections.Generic;
using System;

namespace _2D_Satisfactory.Screens.AssemblerClasses;

public class AssemblerHandler : GameComponent
{
    // Resolved on every use: GameData.Buildings is empty until a game is started and is replaced on every new/loaded game.
    private Func<MachineBuilding> _getMachine;
    private List<Recipe> _recipes;

    public AssemblerHandler(Game game, Func<MachineBuilding> getMachine) : base(game)
    {
        _getMachine = getMachine;
        _recipes = Data.GetRecipesForMachine("assembler");
    }

    public void SetSelectedRecipe(int recipeIndex)
    {
        MachineBuilding machine = _getMachine();
        if (machine != null) machine.RecipeId = _recipes[recipeIndex].Id;
    }

    public int GetSelectedRecipeIndex()
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return -1;
        return _recipes.FindIndex(r => r.Id == machine.Recipe.Id);
    }

    public (string pluralRecipeName, List<Recipe.Item> inputItems, List<Recipe.Item> outputItems, float progress) GetCraftingInfo()
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return ("", [], [], 0f);
        return (machine.Recipe.Plural, machine.Input, machine.Output, machine.Progress);
    }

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

    public override void Update(GameTime gameTime)
    {
        _getMachine()?.UpdateProgress((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}