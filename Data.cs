using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text.Json.Serialization;

#nullable enable

namespace _2D_Satisfactory;

#region Types

public class Item
{
    public string Id { get; }
    public string Name { get; }
    public string Plural { get; }
    public int IconIndex { get; }
    public int? QuantityRequired { get; set; }
    public int? QuantityAvailable { get; set; }

    public Item(
        string id, 
        string name, 
        string plural, 
        int iconIndex, 
        int? quantityRequired = null, 
        int? quantityAvailable = null
    )
    {
        Id = id;
        Name = name;
        Plural = plural;
        IconIndex = iconIndex;
        QuantityRequired = quantityRequired;
        QuantityAvailable = quantityAvailable;
    }

    public Item(Recipe.Item recipeItem)
    {
        var item = Data.GetItem(recipeItem.Id);
        Id = recipeItem.Id;
        Name = item.Name;
        Plural = item.Plural;
        IconIndex = item.IconIndex;
        QuantityRequired = recipeItem.QuantityRequired;
        QuantityAvailable = 0;
    }
}

// Without this, a MachineBuilding stored as a Building is saved and loaded as a plain Building.
[JsonDerivedType(typeof(MachineBuilding), "machine")]
public class Building
{
    public string Id { get; }
    public Point Location { get; }
    public string? Orientation { get; }

    public Building(string id, Point location, string? orientation = null)
    {
        Id = id;
        Location = location;
        Orientation = orientation;
    }
}

#endregion

#region Machine Building

public class MachineBuilding : Building
{
    [JsonInclude, JsonPropertyName("TimeCompleted")]
    private float _timeCompleted;

    private string _recipeId;

    [JsonInclude, JsonPropertyName("Input")]
    private List<Recipe.Item> _input;
    
    [JsonInclude, JsonPropertyName("Output")]
    private List<Recipe.Item> _output;
    
    public string RecipeId
    {
        get => _recipeId;
        set
        {
            if (_recipeId == value) return;
            _recipeId = value;
            SetItems();
            _timeCompleted = 0;
        }
    }

    [JsonIgnore]
    public Recipe Recipe => Data.GetRecipe(_recipeId);

    [JsonIgnore]
    public List<Recipe.Item> Input => _input;

    [JsonIgnore]
    public List<Recipe.Item> Output => _output;

    [JsonIgnore]
    public float Progress => _timeCompleted / Recipe.Time ?? 0;

    [JsonIgnore]
    public bool IsProcessing => _input.All(item => item.QuantityAvailable >= item.QuantityRequired);

    public MachineBuilding(string id, Point location, string recipeId, string? orientation = null)
        : base(id, location, orientation)
    {
        _timeCompleted = 0;
        _recipeId = recipeId;
        _input = new List<Recipe.Item>();
        _output = new List<Recipe.Item>();
        SetItems();
    }

    public void UpdateProgress(float deltaTime)
    {
        float recipeTime = Recipe.Time ?? 0;
        if (recipeTime <= 0) throw new InvalidOperationException($"Recipe '{Recipe.Id}' has an invalid time value of {recipeTime}. Ensure that the recipe is properly defined with a valid time.");

        if (_input.Any(item => item.QuantityAvailable < item.QuantityRequired))
        {
            _timeCompleted = 0;
            return;
        }

        _timeCompleted += deltaTime;

        if (_timeCompleted >= recipeTime)
        {
            _timeCompleted -= recipeTime;
            _input.ForEach(item => item.QuantityAvailable -= item.QuantityRequired);
            _output.ForEach(item => item.QuantityAvailable += item.QuantityRequired);
        }
    }

    private void SetItems()
    {
        // Move any available input and output items back to the player's inventory before resetting the lists.
        MoveItemsToInventory(_input);
        MoveItemsToInventory(_output);

        _input = Recipe.Input.Select(i => new Recipe.Item(i.Id, i.QuantityRequired, i.QuantityAvailable)).ToList();
        _output = Recipe.Output.Select(i => new Recipe.Item(i.Id, i.QuantityRequired, i.QuantityAvailable)).ToList();
    }

    private void MoveItemsToInventory(List<Recipe.Item> items)
    {
        foreach (var item in items)
        {
            if (item.QuantityAvailable > 0)
            {
                if (!GameData.PlayerInventory.ContainsKey(item.Id)) GameData.PlayerInventory[item.Id] = 0;
                GameData.PlayerInventory[item.Id] += item.QuantityAvailable;
                item.QuantityAvailable = 0;
            }
        }
    }
}

#endregion

#region More Types

public class Machine
{
    public string Id { get; }
    public string Name { get; }
    public string Icon { get; }

    public Machine(string id, string name, string icon)
    {
        Id = id;
        Name = name;
        Icon = icon;
    }
}

public class Recipe
{
    public class Item
    {
        public string Id { get; }
        public int QuantityRequired { get; }
        public int QuantityAvailable { get; set; }

        public Item(string id, int quantityRequired, int? quantityAvailable)
        {
            Id = id;
            QuantityRequired = quantityRequired;
            QuantityAvailable = quantityAvailable ?? 0;
        }

        // Parameter types must match property types exactly for JSON deserialization.
        [JsonConstructor]
        public Item(string id, int quantityRequired, int quantityAvailable)
            : this(id, quantityRequired, (int?)quantityAvailable) { }
    }

    public string Id { get; }
    public string Name { get; }
    public string Plural { get; }
    public string MachineId { get; }
    public List<Item> Input { get; }
    public List<Item> Output { get; }
    public int? Hits { get; }
    public float? Time { get; }

    public Recipe(
        string id, 
        string name, 
        string plural,
        string machineId, 
        List<Item> input, 
        List<Item> output, 
        int? hits = null, 
        float? time = null
    )
    {
        Id = id;
        Name = name;
        Plural = plural;
        MachineId = machineId;
        Input = input;
        Output = output;
        Hits = hits;
        Time = time;
    }
}

#endregion

public static class Data
{
    #region Items

    private static List<Item> _items =
    [
        new Item("ironOre", "Iron Ore", "Iron Ore", 0),
        new Item("ironIngot", "Iron Ingot", "Iron Ingots", 1),
        new Item("ironPlate", "Iron Plate", "Iron Plates", 2),
        new Item("ironRod", "Iron Rod", "Iron Rods", 3),
        new Item("screws", "Screws", "Screws", 4),
        new Item("reinforcedIronPlate", "Reinforced Iron Plate", "Reinforced Iron Plates", 5),
        new Item("rotor", "Rotor", "Rotors", 6),
        new Item("smartPlate", "Smart Plate", "Smart Plates", 7)
    ];

    #endregion

    #region Machines

    private static List<Machine> _machines =
    [
        new Machine("bench", "Crafting Bench", "bench_icon.png"),
        new Machine("portableMiner", "Portable Miner", "portable_miner_icon.png"),
        new Machine("miner", "Miner", "miner_icon.png"),
        new Machine("smelter", "Smelter", "smelter_icon.png"),
        new Machine("constructor", "Constructor", "constructor_icon.png"),
        new Machine("assembler", "Assembler", "assembler_icon.png"),
    ];
    
    #endregion

    #region Recipes

    private static List<Recipe> _recipes =
    [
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
    ];

    #endregion

    #region Public Methods

    public static List<Item> GetItems() => _items;

    public static Item GetItem(string id) => _items.Find(i => i.Id == id);
    public static Item GetItem(int index) => _items[index];

    public static List<Machine> GetMachines() => _machines;

    public static Machine GetMachine(string id) => _machines.Find(m => m.Id == id);
    public static Machine GetMachine(int index) => _machines[index];

    public static List<Recipe> GetRecipes() => _recipes;
    public static List<Recipe> GetRecipesForMachine(string machineId) 
    {
        return _recipes.FindAll(r => r.MachineId == machineId);
    }
    public static List<Recipe> GetInputRecipesForItem(string itemId) 
    {
        return _recipes.FindAll(r => r.Input.Exists(i => i.Id == itemId));
    }
    public static List<Recipe> GetOutputRecipesForItem(string itemId) 
    {
        return _recipes.FindAll(r => r.Output.Exists(i => i.Id == itemId));
    }

    public static Recipe GetRecipe(string id) => _recipes.Find(r => r.Id == id);
    public static Recipe GetRecipe(int index) => _recipes[index];

    public static int GetRecipeImageIndex(Recipe recipe)
    {
        if (recipe.Output.Count > 0)
        {
            string outputItemId = recipe.Output[0].Id;
            Item outputItem = GetItem(outputItemId);
            return outputItem.IconIndex;
        }
        return -1; // Return -1 if no output item is found
    }
    public static int GetRecipeImageIndex(string recipeId) => GetRecipeImageIndex(GetRecipe(recipeId));

    #endregion
}