using _2D_Satisfactory.Types;
using System.Collections.Generic;

#nullable enable

namespace _2D_Satisfactory.Data;

/// <summary>
/// Represents a static class that provides access to the game's machine data, including a list of machines and methods to retrieve machines by ID or index.
/// </summary>
public static class Machines 
{
    #region Private Fields

    // A private static list of machines available in the game, each represented by an instance of the Machine class.
    private static readonly List<Machine> _machineList =
    [
        new Machine("bench", "Crafting Bench", "bench_icon.png"),
        new Machine("portableMiner", "Portable Miner", "portable_miner_icon.png"),
        new Machine("miner", "Miner", "miner_icon.png"),
        new Machine("smelter", "Smelter", "smelter_icon.png"),
        new Machine("constructor", "Constructor", "constructor_icon.png"),
        new Machine("assembler", "Assembler", "assembler_icon.png"),
    ];

    #endregion

    #region Public Methods

    /// <summary>
    /// Retrieves the complete list of machines available in the game.
    /// </summary>
    /// <returns>A list of all machines available in the game.</returns>
    public static List<Machine> Get() => _machineList;

    /// <summary>
    /// Retrieves a machine from the list based on its unique identifier (ID).
    /// </summary>
    /// <param name="id">The unique identifier of the machine to retrieve.</param>
    /// <returns>The machine with the specified ID, or null if not found.</returns>
    public static Machine? Get(string id) => _machineList.Find(m => m.Id == id);

    /// <summary>
    /// Retrieves a machine from the list based on its index in the list.
    /// </summary>
    /// <param name="index">The index of the machine to retrieve.</param>
    /// <returns>The machine at the specified index.</returns>
    public static Machine Get(int index) => _machineList[index];

    #endregion
}
    