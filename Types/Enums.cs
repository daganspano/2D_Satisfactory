namespace _2D_Satisfactory.Types;

/// <summary>
/// Represents the different states of the game for music playback purposes.
/// </summary>
public enum SongState
{
    TitleScreen = 0,
    MainGame = 1
}

/// <summary>
/// Defines enumerations for player interactions with buildings in the game, representing different types of interactions.
/// </summary>
public enum PlayerInteraction
{
    None = 0,
    HandMineIronOre = 1,
    OpenCraftingMenu = 2,
    OpenAssemblerMenu = 3,
}

/// <summary>
/// Defines enumerations for animation frames and direction frames used in character animations.
/// </summary>
public enum AnimationFrame
{
    Running1 = 0,
    Stationary = 1,
    Running2 = 2,
}

/// <summary>
/// Defines enumerations for direction frames used in character animations, representing the four cardinal directions.
/// </summary>
public enum CharacterDirectionFrame
{
    Down = 0,
    Left = 1,
    Right = 2,
    Up = 3,
}

/// <summary>
/// Defines enumerations for direction frames used in building animations, representing the four cardinal directions.
/// </summary>
public enum BuildingDirectionFrame
{
    Up = 0,
    Down = 1,
    Left = 2,
    Right = 3,
}

/// <summary>
/// Defines enumerations for the different states of the screen manager, representing various game states such as idle, paused, at the title screen, or in specific menus like crafting or assembler menus.
/// </summary>
public enum ScreenManagerState
{
    Idle,
    Paused,
    AtTitleScreen,
    InInventory,
    InCraftingMenu,
    InAssemblerMenu,
}
