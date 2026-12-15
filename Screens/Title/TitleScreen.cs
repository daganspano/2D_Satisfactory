using _2D_Satisfactory.Components;
using _2D_Satisfactory.Components.ButtonClasses;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.Title;

public class TitleScreen : Screen
{
    #region Private Fields

    private readonly Dictionary<string, Action> _buttonsWithContinue;
    private readonly ButtonGroup _buttonGroup;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the TitleScreen class, setting up the tilemap, the wandering characters, the title banner, and the menu buttons.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="onStart">Called when the player chooses to start a new game or continue the existing game.</param>
    /// <param name="hasContinue">Indicates whether a saved game exists, which adds the option to continue it.</param>
    public TitleScreen(Game game, PlayGameDelegate onStart, bool hasContinue)
    {
        float titleHeight = TitleBanner.GetHeight() + 8 + ButtonGroup.GetHeight(3);
        float bannerYPosition = (GameData.ScreenSize.Y - titleHeight) / 2;
        float buttonGroupYPosition = bannerYPosition + TitleBanner.GetHeight() + 8;

        List<TitleCharacter> characters = new List<TitleCharacter>()
        {
            new TitleCharacter(game),
            new TitleCharacter(game),
            new TitleCharacter(game),
            new TitleCharacter(game),
        };
        _buttonsWithContinue = new Dictionary<string, Action>
        {
            { "Continue", () => onStart(isNew: false) },
            { "Restart", () => onStart(isNew: true) },
            { "Exit", game.Exit }
        };
        Dictionary<string, Action> buttons = hasContinue ? _buttonsWithContinue : new Dictionary<string, Action>
        {
            { "Start", () => onStart(isNew: true) },
            { "Exit", game.Exit }
        };
        _buttonGroup = new ButtonGroup(game, buttons, buttonGroupYPosition);

        // components
        Components.Add(new SpriteCollisionHandler(game, characters));
        
        // Drawable components
        Components.Add(new Tilemap(game, disableOffset: true));
        foreach (var character in characters) Components.Add(character);
        Components.Add(new TitleBanner(game, bannerYPosition));
        Components.Add(_buttonGroup);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Updates the menu buttons to include the option to continue. Call after a game has been saved.
    /// </summary>
    public void UpdateButtonsWithContinue()
    {
        _buttonGroup.SetButtons(_buttonsWithContinue);
    }

    #endregion
}