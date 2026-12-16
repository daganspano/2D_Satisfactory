using _2D_Satisfactory.Components;
using _2D_Satisfactory.Screens.AssemblerClasses;
using _2D_Satisfactory.Screens.Crafting;
using _2D_Satisfactory.Screens.Inventory;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Screens.Title;
using _2D_Satisfactory.Screens.WinScreenClasses;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens;

/// <summary>
/// Delegate for handling the start of a new game or loading an existing game.
/// </summary>
/// <param name="isNew">Indicates whether to start a new game (true) or load an existing game (false).</param>
public delegate void PlayGameDelegate(bool isNew = false);

/// <summary>
/// Delegate for handling exiting from the game.
/// </summary>
/// <param name="toDesktop">Indicates whether to exit to the desktop (true) or to the menu (false).</param>
public delegate void ExitGameDelegate(bool toDesktop);

/// <summary>
/// Manages the different screens in the game, handling transitions and updates between them.
/// </summary>
public class ScreenManager : DrawableGameComponent
{
    #region Private Fields

    private Dictionary<string, Screen> _screens = new Dictionary<string, Screen>();
    private readonly InputHandler _inputHandler;
    private readonly Action<SongState> _setMusicPlayerState;

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets the current state of the screen manager, which determines the screens that are updated and drawn.
    /// </summary>
    public ScreenManagerState State { get; private set; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="ScreenManager"/> class.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="onMusicPlayerStateChange">The delegate to set the music player state.</param>
    /// <param name="onToggleMusic">The action to toggle music playback.</param>
    public ScreenManager(Game game, Action<SongState> onMusicPlayerStateChange, Action onToggleMusic) : base(game)
    {
        SetScreens(game);

        _inputHandler = new InputHandler(
            game,
            miningParticles: ((GameScreen)_screens["GameScreen"]).MiningParticles,
            getScreenState: () => State,
            onOpenMenu: HandleOpenMenu,
            onToggleMusic,
            onEscPressed: HandleEscPressed,
            onTabPressed: HandleTabPressed
        );
   
        _setMusicPlayerState = onMusicPlayerStateChange;

        State = ScreenManagerState.AtTitleScreen;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content for all screens managed by the ScreenManager.
    /// </summary>
    protected override void LoadContent()
    {
        foreach (var screen in _screens.Values) screen.LoadContent();
    }

    /// <summary>
    /// Updates the state of the ScreenManager and its managed screens based on user input and game time.
    /// </summary>
    /// <param name="gameTime">The elapsed game time since the last update.</param>
    public override void Update(GameTime gameTime)
    {
        foreach (var screen in GetScreensToUpdate()) screen.Update(gameTime);

        _inputHandler.Update(gameTime);
    }

    /// <summary>
    /// Draws the active screens managed by the ScreenManager.
    /// </summary>
    /// <param name="gameTime">The elapsed game time since the last draw.</param>
    public override void Draw(GameTime gameTime)
    {
        foreach (var screen in GetScreensToDraw()) screen.Draw(gameTime);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Creates all of the screens managed by the ScreenManager.
    /// </summary>
    /// <param name="game">The game instance.</param>
    private void SetScreens(Game game)
    {
        _screens = new Dictionary<string, Screen>()
        { 
            { "TitleScreen", new TitleScreen(
                game, 
                onStart: HandleStart, 
                hasContinue: FileManager.GameExists()
            ) },
            { "GameScreen", new GameScreen(game, getScreenState: () => State) },
            { "PauseScreen", new PauseScreen(
                game, 
                onResume: HandleEscPressed, 
                onExit: HandleExitGame
            ) },
            { "InventoryScreen", new InventoryScreen(game) },
            { "CraftingScreen", new CraftingScreen(game) },
            { "AssemblerScreen", new AssemblerScreen(
                game,
                getMachine: () => GameData.InteractingBuilding as MachineBuilding
            ) },
            { "WinScreen", new WinScreen(
                game, 
                onRestart: () => HandleStart(isNew: true), 
                onExit: HandleExitGame
            ) }
        };
    }

    /// <summary>
    /// Gets the screens that should be updated for the current state.
    /// </summary>
    /// <returns>The list of screens to update.</returns>
    private List<Screen> GetScreensToUpdate()
    {
        switch (State)
        {
            case ScreenManagerState.Idle:
                return [_screens["GameScreen"], _screens["WinScreen"]];
            case ScreenManagerState.Paused:
                return [_screens["PauseScreen"]];
            case ScreenManagerState.AtTitleScreen:
                return [_screens["TitleScreen"]];
            case ScreenManagerState.InInventory:
                return [_screens["GameScreen"], _screens["InventoryScreen"]];
            case ScreenManagerState.InCraftingMenu:
                return [_screens["GameScreen"], _screens["CraftingScreen"]];
            case ScreenManagerState.InAssemblerMenu:
                return [_screens["GameScreen"], _screens["AssemblerScreen"]];
            default:
                return [];
        }
    }

    /// <summary>
    /// Gets the screens that should be drawn for the current state, in the order they are drawn.
    /// </summary>
    /// <returns>The list of screens to draw.</returns>
    private List<Screen> GetScreensToDraw()
    {
        switch (State)
        {
            case ScreenManagerState.Idle:
                return [_screens["GameScreen"], _screens["WinScreen"]];
            case ScreenManagerState.Paused:
                return [_screens["GameScreen"], _screens["PauseScreen"]];
            case ScreenManagerState.AtTitleScreen:
                return [_screens["TitleScreen"]];
            case ScreenManagerState.InInventory:
                return [_screens["GameScreen"], _screens["InventoryScreen"]];
            case ScreenManagerState.InCraftingMenu:
                return [_screens["GameScreen"], _screens["CraftingScreen"]];
            case ScreenManagerState.InAssemblerMenu:
                return [_screens["GameScreen"], _screens["AssemblerScreen"]];
            default:
                return [];
        }
    }

    /// <summary>
    /// Starts a new game or loads the existing game, then switches to the main game screen and its music.
    /// </summary>
    /// <param name="isNew">Indicates whether to start a new game (true) or load the existing game (false).</param>
    private void HandleStart(bool isNew = false)
    {
        if (isNew) GameData.NewGame();
        else GameData.LoadGame();

        (_screens["GameScreen"] as GameScreen).LoadBuildings();
        
        State = ScreenManagerState.Idle;
        _setMusicPlayerState(SongState.MainGame);
    }

    /// <summary>
    /// Opens the menu of the specified machine.
    /// </summary>
    /// <param name="machine">The id of the machine whose menu should be opened.</param>
    private void HandleOpenMenu(string machine)
    {
        if (machine == "craftingBench") State = ScreenManagerState.InCraftingMenu;
        else if (machine == "assembler") State = ScreenManagerState.InAssemblerMenu;
        else State = ScreenManagerState.Idle;
    }

    /// <summary>
    /// Pauses the game when it is idle; otherwise resumes the game or closes the open menu. Nothing happens at the title screen.
    /// </summary>
    private void HandleEscPressed()
    {
        if (State == ScreenManagerState.Idle) State = ScreenManagerState.Paused;
        else if (State != ScreenManagerState.AtTitleScreen) State = ScreenManagerState.Idle;
    }

    /// <summary>
    /// Opens the player's inventory when it is closed; otherwise closes the inventory. Nothing happens when the game is paused or at the title screen.
    /// </summary>
    private void HandleTabPressed()
    {
        if (State == ScreenManagerState.Idle) State = ScreenManagerState.InInventory;
        else if (State == ScreenManagerState.InInventory) State = ScreenManagerState.Idle;
    }

    /// <summary>
    /// Saves the game and exits to the desktop or to the title screen.
    /// </summary>
    /// <param name="toDesktop">Indicates whether to exit to the desktop (true) or to the menu (false).</param>
    private void HandleExitGame(bool toDesktop)
    {
        GameData.SaveGame();
        if (toDesktop) Game.Exit();
        (_screens["TitleScreen"] as TitleScreen).UpdateButtonsWithContinue();

        State = ScreenManagerState.AtTitleScreen;
        _setMusicPlayerState(SongState.TitleScreen);
    }

    #endregion
}