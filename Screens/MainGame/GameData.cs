
using _2D_Satisfactory.Components.CharacterClasses;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.MainGame;

public enum ControlType
{
    Mouse,
    Keyboard,
    Gamepad
}

/// <summary>
/// Represents a static class that holds game-related data and properties.
/// </summary>
public static class GameData
{
    #region Game Properties

    /// <summary>
    /// The size of the game screen.
    /// </summary>
    public static Vector2 ScreenSize { get; set; } = Vector2.Zero;

    public static List<Rectangle> ObjectHitBoxes { get; set; } = new List<Rectangle>();

    public static List<Building> Buildings { get; set; } = new List<Building>();

    /// <summary>
    /// The building the player is currently in range of, or null if none.
    /// </summary>
    public static Building InteractingBuilding { get; set; }

    #endregion

    #region Player Properties

    /// <summary>
    /// The size of the player sprite.
    /// </summary>
    public static Point SpriteSize => new Point(16, 23);

    /// <summary>
    /// The character index for the player sprite.
    /// </summary>
    public static int Character { get; set; } = 12;

    /// <summary>
    /// The speed of the player.
    /// </summary>
    public static int PlayerSpeed { get; set; } = 200;

    /// <summary>
    /// The hit box of the player.
    /// </summary>
    public static Rectangle PlayerHitBox { get; private set; } = new Rectangle(
        Point.Zero,
        SpriteSize
    );

    /// <summary>
    /// The position of the player in the game world.
    /// </summary>
    public static Point PlayerPosition
    {
        get => PlayerHitBox.Location;
        set => PlayerHitBox = new Rectangle(
            value,
            SpriteSize
        );
    }

    /// <summary>
    /// The direction the player is facing, represented by a DirectionFrame enum value.
    /// </summary>
    public static DirectionFrame PlayerDirection { get; set; } = DirectionFrame.Down;

    /// <summary>
    /// The player's inventory, represented as a dictionary where the key is the item name and the value is the quantity of that item. This property allows for tracking and managing the items the player has collected during gameplay.
    /// </summary>
    public static Dictionary<string, int> PlayerInventory {get; set;} = new Dictionary<string, int>();

    /// <summary>
    /// Whether the player is currently moving.
    /// </summary>
    public static bool IsPlayerMoving { get; set; } = false;

    /// <summary>
    /// The current interaction state of the player, represented as a string. This property is used to determine what actions the player can perform in the game, such as mining resources or interacting with objects. The value of this property is updated based on the player's actions and context within the game world.
    /// </summary>
    public static string PlayerInteraction { get; set; } = string.Empty;

    /// <summary>
    /// The current control type being used by the player, represented by a ControlType enum value. This property indicates whether the player is using a mouse, keyboard, or gamepad for input. It allows the game to adapt its input handling and display appropriate control instructions based on the player's preferred input method.
    /// </summary>
    public static ControlType CurrentControlType { get; set; } = ControlType.Mouse;

    #endregion

    #region Drawing Properties

    /// <summary>
    /// The draw offset for rendering the game world based on the player's position.
    /// </summary>
    public static Vector2 DrawOffset => Vector2.Floor(0.5f * (ScreenSize - PlayerHitBox.Size.ToVector2())) - PlayerHitBox.Location.ToVector2();

    public const float MinZoom = 1f;
    public const float MaxZoom = 3f;
    public const float DefaultZoom = 2f;

    private static float _zoom = DefaultZoom;

    /// <summary>
    /// The zoom level of the game world, clamped between <see cref="MinZoom"/> and <see cref="MaxZoom"/>.
    /// </summary>
    public static float Zoom
    {
        get => _zoom;
        set => _zoom = MathHelper.Clamp(value, MinZoom, MaxZoom);
    }

    /// <summary>
    /// The transform for rendering the game world, scaled by <see cref="Zoom"/> around the player's on-screen center.
    /// </summary>
    public static Matrix TransformMatrix
    {
        get
        {
            Vector2 playerWorldCenter = PlayerHitBox.Location.ToVector2() + 0.5f * PlayerHitBox.Size.ToVector2();
            Vector2 playerScreenCenter = DrawOffset + playerWorldCenter;

            return Matrix.CreateTranslation(-playerWorldCenter.X, -playerWorldCenter.Y, 0f)
                * Matrix.CreateScale(Zoom, Zoom, 1f)
                * Matrix.CreateTranslation(playerScreenCenter.X, playerScreenCenter.Y, 0f);
        }
    }

    #endregion

    #region Storage Methods

    /// <summary>
    /// Initializes a new game by setting default values for the player's character, speed, position, direction, and inventory. This method creates a new SaveData object with these default values and saves it using the FileManager. It is typically called when starting a new game to ensure that the player begins with a clean state and predefined settings.
    /// </summary>
    public static void NewGame()
    {
        Character = 12;
        PlayerSpeed = 200;
        PlayerPosition = (0.5f * ScreenSize).ToPoint();
        PlayerDirection = DirectionFrame.Down;
        PlayerInventory = new Dictionary<string, int>();
        Zoom = DefaultZoom;
        Buildings = new List<Building>
        {
            new Building(
                id: Guid.NewGuid().ToString(), 
                location: new Point(30, 15), 
                orientation: "vertical"
            ),
            new MachineBuilding(
                id: Guid.NewGuid().ToString(), 
                location: new Point(40, 5), 
                recipeId: Data.GetRecipesForMachine("assembler")[0].Id, 
                orientation: "horizontal"
            )
        };
        InteractingBuilding = null;

        SaveData defaultData = new SaveData(
            Character,
            PlayerSpeed,
            PlayerPosition,
            PlayerDirection,
            PlayerInventory,
            Buildings,
            Zoom
        );
        
        FileManager.SaveGame(defaultData);
    }

    /// <summary>
    /// Loads the game state from a saved file using the FileManager. This method retrieves the saved data, including the player's character, speed, position, direction, and inventory, and updates the corresponding properties in the GameData class. It is typically called when resuming a previously saved game to restore the player's progress and settings.
    /// </summary>
    public static void LoadGame()
    {
        SaveData saveData = FileManager.LoadGame();

        Character = saveData.Character;
        PlayerSpeed = saveData.PlayerSpeed;
        PlayerPosition = saveData.PlayerPosition;
        PlayerDirection = saveData.PlayerDirection;
        PlayerInventory = saveData.PlayerInventory;
        Buildings = saveData.Buildings;
        Zoom = saveData.Zoom;
        InteractingBuilding = null;
    }

    /// <summary>
    /// Saves the current game state to a file using the FileManager. This method creates a SaveData object containing the player's current character, speed, position, direction, and inventory, and then saves it to a file. It is typically called when the player chooses to save their progress in the game, ensuring that their current state can be restored later.
    /// </summary>
    public static void SaveGame()
    {
        SaveData saveData = new SaveData(
            Character,
            PlayerSpeed,
            PlayerPosition,
            PlayerDirection,
            PlayerInventory,
            Buildings,
            Zoom
        );

        FileManager.SaveGame(saveData);
    }

    #endregion
}