using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace _2D_Satisfactory.Types;

/// <summary>
/// Represents the data structure for saving and loading game state.
/// </summary>
public struct SaveData
{
    #region Public Properties

    /// <summary>
    /// The character selected by the player, represented as an integer identifier.
    /// </summary>
    public int Character { get; }

    /// <summary>
    /// The speed of the player character, represented as an integer value.
    /// </summary>
    public int PlayerSpeed { get; }

    /// <summary>
    /// The position of the player character in the game world, represented as a Point structure.
    /// </summary>
    public Point PlayerPosition { get; }

    /// <summary>
    /// The direction the player character is facing, represented as a Direction enumeration.
    /// </summary>
    public CharacterDirectionFrame PlayerDirection { get; }

    /// <summary>
    /// The inventory of the player character, represented as a dictionary mapping item names to their respective quantities.
    /// </summary>
    public Dictionary<string, int> PlayerInventory { get; }

    /// <summary>
    /// The list of buildings present in the game world, represented as a list of Building structures.
    /// </summary>
    public List<Building> Buildings { get; }

    /// <summary>
    /// The zoom level of the game world.
    /// </summary>
    public float Zoom { get; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the SaveData struct with the specified parameters.
    /// </summary>
    /// <param name="character">The character selected by the player, represented as an integer identifier.</param>
    /// <param name="playerSpeed">The speed of the player character, represented as an integer value.</param>
    /// <param name="playerPosition">The position of the player character in the game world, represented as a Point structure.</param>
    /// <param name="playerDirection">The direction the player character is facing, represented as a Direction enumeration.</param>
    /// <param name="playerInventory">The inventory of the player character, represented as a dictionary mapping item names to their respective quantities.</param>
    /// <param name="buildings">The list of buildings present in the game world, represented as a list of Building structures.</param>
    /// <param name="zoom">The zoom level of the game world.</param>
    [JsonConstructor]
    public SaveData(
        int character,
        int playerSpeed,
        Point playerPosition,
        CharacterDirectionFrame playerDirection,
        Dictionary<string, int> playerInventory,
        List<Building> buildings,
        float zoom
    )
    {
        Character = character;
        PlayerSpeed = playerSpeed;
        PlayerPosition = playerPosition;
        PlayerDirection = playerDirection;
        PlayerInventory = playerInventory;
        Buildings = buildings;
        Zoom = zoom;
    }

    #endregion
}
