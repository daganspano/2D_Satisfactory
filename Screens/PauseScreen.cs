using _2D_Satisfactory.Components.ButtonClasses;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens;

/// <summary>
/// Represents the pause screen in the game, providing options to resume or exit the game.
/// </summary>
public class PauseScreen : Screen
{
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the PauseScreen class with a vertically centered group of buttons for resuming the game, exiting to the menu, and exiting to the desktop.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="onResume">Called when the player chooses to resume the game.</param>
    /// <param name="onExit">Called when the player chooses to exit to the menu or to the desktop.</param>
    public PauseScreen(Game game, Action onResume, ExitGameDelegate onExit)
    {
        float buttonGroupYPosition = (GameData.ScreenSize.Y - ButtonGroup.GetHeight(3)) / 2;

        Components.Add(new ButtonGroup(game, new Dictionary<string, Action>
        {
            { "Resume", onResume },
            { "Exit to Menu", () => onExit(toDesktop: false) },
            { "Exit to Desktop", () => onExit(toDesktop: true) }
        }, buttonGroupYPosition));
    }

    #endregion
}