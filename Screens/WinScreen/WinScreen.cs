using _2D_Satisfactory.Components.ButtonClasses;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.WinScreenClasses;

/// <summary>
/// Delegate for setting the visibility of a component.
/// </summary>
/// <param name="visible">Indicates whether the component should be visible.</param>
public delegate void SetVisibilityDelegate(bool visible);

public class WinScreen : Screen
{
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the WinScreen class, setting up the progress bar, the win display with its buttons, and the handler that controls their visibility.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="onRestart">Called when the player chooses to restart the game.</param>
    /// <param name="onExit">Called when the player chooses to exit to the menu or to the desktop.</param>
    public WinScreen(Game game, Action onRestart, ExitGameDelegate onExit)
    {
        // Progress Bar and Win Display
        WinProgressBar winProgressBar = new WinProgressBar(game){ Visible = true};
        WinDisplay winDisplay = new WinDisplay(game) { Visible = false };

        // Handler for managing visibility of progress bar and win display
        WinHandler winHandler = new WinHandler(game); 

        // Win Display Buttons
        var handleExit = (bool toDesktop) => { winHandler.Continue(); onExit(toDesktop); };
        Dictionary<string, Action> labelsAndActions = new Dictionary<string, Action>
        {
            {"Continue", winHandler.Continue},
            {"Restart", onRestart},
            {"Exit to Menu", () => handleExit(false)},
            {"Exit to Desktop",  () => handleExit(true) }
        };
        float yPosition = winDisplay.GetButtonYPosition();
        ButtonGroup buttonGroup = new ButtonGroup(game, labelsAndActions, yPosition) { Visible = false }; 

        // Set delegates for winHandler to manage visibility of progress bar and win display
        SetVisibilityDelegate setProgressBarVisibility = visible => winProgressBar.Visible = visible;
        SetVisibilityDelegate setWinDisplayVisibility = visible => {
            winDisplay.Visible = visible;
            buttonGroup.Visible = visible;
        };
        winHandler.AssignVisibilityCallbacks(setProgressBarVisibility, setWinDisplayVisibility);

        Components.Add(winProgressBar);
        Components.Add(winDisplay);
        Components.Add(buttonGroup);
        Components.Add(winHandler);
    }

    #endregion
}