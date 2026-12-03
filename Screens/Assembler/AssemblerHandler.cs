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
        if (machine != null) machine.Recipe = _recipes[recipeIndex];
    }

    public int GetSelectedRecipeIndex()
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return -1;
        return _recipes.FindIndex(r => r.Id == machine.Recipe.Id);
    }

    public (string pluralRecipeName, List<Item> inputItems, List<Item> outputItems, float progress) GetCraftingInfo()
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return ("", [], [], 0f);
        return (machine.Recipe.Plural, machine.Input, machine.Output, machine.Progress);
    }

    public void MoveItems(string itemId, string howMany)
    {
        MachineBuilding machine = _getMachine();
        if (machine == null) return;

        if (!GameData.PlayerInventory.ContainsKey(itemId)) return;

        int amountInInventory = GameData.PlayerInventory[itemId];
        if (amountInInventory <= 0) return;

        if (howMany == "all")
        {
            GameData.PlayerInventory[itemId] = 0;
            foreach (var item in machine.Input)
            {
                if (item.Id == itemId)
                {
                    item.QuantityAvailable += amountInInventory;
                    break;
                }
            }
        }
        else if (howMany == "one")
        {
            GameData.PlayerInventory[itemId] -= 1;
            foreach (var item in machine.Input)
            {
                if (item.Id == itemId)
                {
                    item.QuantityAvailable += 1;
                    break;
                }
            }
        }
    }

    public override void Update(GameTime gameTime)
    {
        _getMachine()?.UpdateProgress((float)gameTime.ElapsedGameTime.TotalSeconds);
    }
}