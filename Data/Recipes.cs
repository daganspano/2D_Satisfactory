using _2D_Satisfactory.Types;
using System.Collections.Generic;

#nullable enable

namespace _2D_Satisfactory.Data;

/// <summary>
/// Represents a static class that provides access to the game's recipe data, including a list of recipes and methods to retrieve recipes by ID or index.
/// </summary>
public static class Recipes
{
    #region Private Fields

    // A private static list of recipes available in the game, each represented by an instance of the Recipe class.
    private static readonly List<Recipe> _recipeList =
    [
        #region Iron Ore Recipes

        new Recipe(
            "ironOre_HandMine",
            "Iron Ore",
            "Iron Ore",
            "",
            new List<Recipe.Item>(),
            new List<Recipe.Item> { new Recipe.Item("ironOre", 1, null) },
            3
        ),
        new Recipe(
            "ironOre_PortableMiner",
            "Iron Ore",
            "Iron Ore",
            "portableMiner",
            new List<Recipe.Item>(),
            new List<Recipe.Item> { new Recipe.Item("ironOre", 1, null) },
            null,
            1.5f
        ),
        new Recipe(
            "ironOre_Miner",
            "Iron Ore",
            "Iron Ore",
            "miner",
            new List<Recipe.Item>(),
            new List<Recipe.Item> { new Recipe.Item("ironOre", 1, null) },
            null,
            1
        ),
        #endregion

        #region Iron Ingot Recipes
        new Recipe(
            "ironIngot_bench",
            "Iron Ingot",
            "Iron Ingots",
            "bench",
            new List<Recipe.Item> { new Recipe.Item("ironOre", 1, null) },
            new List<Recipe.Item> { new Recipe.Item("ironIngot", 1, null) },
            3
        ),
        new Recipe(
            "ironIngot_smelter",
            "Iron Ingot",
            "Iron Ingots",
            "smelter",
            new List<Recipe.Item> { new Recipe.Item("ironOre", 1, null) },
            new List<Recipe.Item> { new Recipe.Item("ironIngot", 1, null) },
            null,
            2
        ),
        #endregion

        #region Iron Plate Recipes
        new Recipe(
            "ironPlate_bench",
            "Iron Plate",
            "Iron Plates",
            "bench",
            new List<Recipe.Item> { new Recipe.Item("ironIngot", 3, null) },
            new List<Recipe.Item> { new Recipe.Item("ironPlate", 2, null) },
            3
        ),
        new Recipe(
            "ironPlate_constructor",
            "Iron Plate",
            "Iron Plates",
            "constructor",
            new List<Recipe.Item> { new Recipe.Item("ironIngot", 3, null) },
            new List<Recipe.Item> { new Recipe.Item("ironPlate", 2, null) },
            null,
            6
        ),
        #endregion

        #region Iron Rod Recipes
        new Recipe(
            "ironRod_bench",
            "Iron Rod",
            "Iron Rods",
            "bench",
            new List<Recipe.Item> { new Recipe.Item("ironIngot", 1, null) },
            new List<Recipe.Item> { new Recipe.Item("ironRod", 1, null) },
            1
        ),
        new Recipe(
            "ironRod_constructor",
            "Iron Rod",
            "Iron Rods",
            "constructor",
            new List<Recipe.Item> { new Recipe.Item("ironIngot", 1, null) },
            new List<Recipe.Item> { new Recipe.Item("ironRod", 1, null) },
            null,
            4
        ),
        #endregion

        #region Screws Recipes
        new Recipe(
            "screws_bench",
            "Screws",
            "Screws",
            "bench",
            new List<Recipe.Item> { new Recipe.Item("ironRod", 1, null) },
            new List<Recipe.Item> { new Recipe.Item("screws", 4, null) },
            3
        ),
        new Recipe(
            "screws_constructor",
            "Screws",
            "Screws",
            "constructor",
            new List<Recipe.Item> { new Recipe.Item("ironRod", 1, null) },
            new List<Recipe.Item> { new Recipe.Item("screws", 4, null) },
            null,
            6
        ),
        #endregion

        #region Reinforced Iron Plate Recipes
        new Recipe(
            "reinforcedIronPlate_bench",
            "Reinforced Iron Plate",
            "Reinforced Iron Plates",
            "bench",
            new List<Recipe.Item> { new Recipe.Item("ironPlate", 6, null), new Recipe.Item("screws", 12, null) },
            new List<Recipe.Item> { new Recipe.Item("reinforcedIronPlate", 1, null) },
            6
        ),
        new Recipe(
            "reinforcedIronPlate_assembler",
            "Reinforced Iron Plate",
            "Reinforced Iron Plates",
            "assembler",
            new List<Recipe.Item> { new Recipe.Item("ironPlate", 6, null), new Recipe.Item("screws", 12, null) },
            new List<Recipe.Item> { new Recipe.Item("reinforcedIronPlate", 1, null) },
            null,
            12
        ),
        #endregion

        #region Rotor Recipes
        new Recipe(
            "rotor_bench",
            "Rotor",
            "Rotors",
            "bench",
            new List<Recipe.Item> { new Recipe.Item("ironRod", 5, null), new Recipe.Item("screws", 25, null) },
            new List<Recipe.Item> { new Recipe.Item("rotor", 1, null) },
            6
        ),
        new Recipe(
            "rotor_assembler",
            "Rotor",
            "Rotors",
            "assembler",
            new List<Recipe.Item> { new Recipe.Item("ironRod", 5, null), new Recipe.Item("screws", 25, null) },
            new List<Recipe.Item> { new Recipe.Item("rotor", 1, null) },
            null,
            15
        ),
        #endregion

        #region Smart Plating Recipes
        new Recipe(
            "smartPlating_assembler",
            "Smart Plating",
            "Smart Plating",
            "assembler",
            new List<Recipe.Item> { new Recipe.Item("reinforcedIronPlate", 2, null), new Recipe.Item("rotor", 2, null) },
            new List<Recipe.Item> { new Recipe.Item("smartPlate", 2, null) },
            null,
            30
        ),
        #endregion
    ];

    #endregion

    #region Public Methods
    
    /// <summary>
    /// Retrieves the complete list of recipes available in the game.
    /// </summary>
    /// <returns>A list of all recipes.</returns>
    public static List<Recipe> Get() => _recipeList;

    /// <summary>
    /// Retrieves a list of recipes that can be produced by a specific machine, identified by its machine ID.
    /// </summary>
    /// <param name="machineId">The ID of the machine.</param>
    /// <returns>A list of recipes that can be produced by the specified machine.</returns>
    public static List<Recipe> GetForMachine(string machineId) 
    {
        return _recipeList.FindAll(r => r.MachineId == machineId);
    }

    /// <summary>
    /// Retrieves a list of recipes that use a specific item as an input or output, identified by its item ID.
    /// </summary>
    /// <param name="itemId">The ID of the item.</param>
    /// <returns>A list of recipes that use the specified item as an input.</returns>
    public static List<Recipe> GetForItemAsInput(string itemId) 
    {
        return _recipeList.FindAll(r => r.Input.Exists(i => i.Id == itemId));
    }

    /// <summary>
    /// Retrieves a list of recipes that produce a specific item as an output, identified by its item ID.
    /// </summary>
    /// <param name="itemId">The ID of the item.</param>
    /// <returns>A list of recipes that produce the specified item as an output.</returns>
    public static List<Recipe> GetForItemAsOutput(string itemId) 
    {
        return _recipeList.FindAll(r => r.Output.Exists(i => i.Id == itemId));
    }

    /// <summary>
    /// Retrieves a recipe from the list based on its unique identifier (ID).
    /// </summary>
    /// <param name="id">The unique identifier of the recipe.</param>
    /// <returns>The recipe with the specified ID, or null if not found.</returns>
    public static Recipe? Get(string id) => _recipeList.Find(r => r.Id == id);

    /// <summary>
    /// Retrieves a recipe from the list based on its index in the list.
    /// </summary>
    /// <param name="index">The index of the recipe in the list.</param>
    /// <returns>The recipe at the specified index.</returns>
    public static Recipe Get(int index) => _recipeList[index];

    /// <summary>
    /// Retrieves the image index associated with the output item of a given recipe. If the recipe has no output items, it returns -1.
    /// </summary>
    /// <param name="recipe">The recipe for which to retrieve the output item's image index.</param>
    /// <returns>The image index of the output item, or -1 if no output item is found.</returns>
    public static int GetImageIndex(Recipe recipe)
    {
        if (recipe.Output.Count > 0)
        {
            string outputItemId = recipe.Output[0].Id;
            Item outputItem = Items.Get(outputItemId)!;
            return outputItem.IconIndex;
        }
        return -1; // Return -1 if no output item is found
    }

    /// <summary>
    /// Retrieves the image index associated with the output item of a recipe identified by its recipe ID. If the recipe is not found or has no output items, it returns null.
    /// </summary>
    /// <param name="recipeId">The ID of the recipe.</param>
    /// <returns>The image index of the output item, or null if the recipe is not found or has no output items.</returns>
    public static int? GetImageIndex(string recipeId) => Get(recipeId) is Recipe recipe ? GetImageIndex(recipe) : null;

    #endregion
}