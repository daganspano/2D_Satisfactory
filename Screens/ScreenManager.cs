using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Screens.Title;
using _2D_Satisfactory.Screens.WinScreenClasses;
using _2D_Satisfactory.Screens.Crafting;
using _2D_Satisfactory.Screens.AssemblerClasses;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System;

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

public enum ScreenManagerState
{
    Idle,
    Paused,
    AtTitleScreen,
    InCraftingMenu,
    InAssemblerMenu,
}

/// <summary>
/// Manages the different screens in the game, handling transitions and updates between them.
/// </summary>
public class ScreenManager : DrawableGameComponent
{
    #region Private Fields

    private Dictionary<string, Screen> _screens = new Dictionary<string, Screen>();
    private InputHandler _inputHandler;
    private setMusicPlayerStateDelegate _setMusicPlayerState;

    #endregion

    #region Public Properties

    public ScreenManagerState State { get; private set; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="ScreenManager"/> class.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="onMusicPlayerStateChange">The delegate to set the music player state.</param>
    public ScreenManager(Game game, setMusicPlayerStateDelegate onMusicPlayerStateChange, Action onToggleMusic) : base(game)
    {
        SetScreens(game);

        _inputHandler = new InputHandler(
            game,
            miningParticles: ((GameScreen)_screens["GameScreen"]).MiningParticles,
            getScreenState: () => State,
            onOpenMenu: HandleOpenMenu,
            onToggleMusic,
            onEscPressed: HandleEscPressed
        );
   
        _setMusicPlayerState = onMusicPlayerStateChange;

        State = ScreenManagerState.AtTitleScreen;
    }

    #endregion

    #region Override Methods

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
            case ScreenManagerState.InCraftingMenu:
                return [_screens["GameScreen"], _screens["CraftingScreen"]];
            case ScreenManagerState.InAssemblerMenu:
                return [_screens["GameScreen"], _screens["AssemblerScreen"]];
            default:
                return [];
        }
    }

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
            case ScreenManagerState.InCraftingMenu:
                return [_screens["GameScreen"], _screens["CraftingScreen"]];
            case ScreenManagerState.InAssemblerMenu:
                return [_screens["GameScreen"], _screens["AssemblerScreen"]];
            default:
                return [];
        }
    }

    private void HandleStart(bool isNew = false)
    {
        if (isNew) GameData.NewGame();
        else GameData.LoadGame();

        (_screens["GameScreen"] as GameScreen).LoadBuildings();
        
        State = ScreenManagerState.Idle;
        _setMusicPlayerState(SongState.MainGame);
    }

    private void HandleOpenMenu(string machine)
    {
        if (machine == "craftingBench") State = ScreenManagerState.InCraftingMenu;
        else if (machine == "assembler") State = ScreenManagerState.InAssemblerMenu;
        else State = ScreenManagerState.Idle;
    }

    private void HandleEscPressed()
    {
        if (State == ScreenManagerState.Idle) State = ScreenManagerState.Paused;
        else if (State != ScreenManagerState.AtTitleScreen) State = ScreenManagerState.Idle;
    }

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