using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Screens.WinScreenClasses;

public class WinHandler : GameComponent
{
    #region Constants

    private const int SmartPlatingTargetAmount = 50;

    #endregion

    #region States
    private enum WinScreenState
    {
        Incomplete,
        Completed,
        Continued
    }

    #endregion

    #region Private Fields

    private WinScreenState _state;
    private SetVisibilityDelegate _setProgressBarVisibility;
    private SetVisibilityDelegate _setWinDisplayVisibility;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the WinHandler class with the specified game.
    /// </summary>
    /// <param name="game">The game instance.</param>
    public WinHandler(Game game) : base(game)
    {
        _state = WinScreenState.Incomplete;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Assigns the callbacks used to show and hide the progress bar and the win display.
    /// </summary>
    /// <param name="setProgressBarVisibility">Sets whether the progress bar is visible.</param>
    /// <param name="setWinDisplayVisibility">Sets whether the win display is visible.</param>
    public void AssignVisibilityCallbacks(SetVisibilityDelegate setProgressBarVisibility, SetVisibilityDelegate setWinDisplayVisibility)
    {
        _setProgressBarVisibility = setProgressBarVisibility;
        _setWinDisplayVisibility = setWinDisplayVisibility;
    }

    /// <summary>
    /// Marks the win as acknowledged so that the player can continue playing without the win display.
    /// </summary>
    public void Continue()
    {
        _state = WinScreenState.Continued;
    }

    #endregion

    #region GameComponent Methods

    /// <summary>
    /// Updates the win state based on the number of smart plates in the player's inventory, and shows either the progress bar or the win display accordingly.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        int smartPlating = GameData.PlayerInventory.ContainsKey("smartPlate")
            ? GameData.PlayerInventory["smartPlate"] : 0;

        if (smartPlating < SmartPlatingTargetAmount) _state = WinScreenState.Incomplete;

        else if (smartPlating >= SmartPlatingTargetAmount && _state == WinScreenState.Incomplete)
            _state = WinScreenState.Completed;

        switch (_state)
        {
            case WinScreenState.Incomplete:
            case WinScreenState.Continued:
                _setProgressBarVisibility(true);
                _setWinDisplayVisibility(false);
                break;
            case WinScreenState.Completed:
                _setProgressBarVisibility(false);
                _setWinDisplayVisibility(true);
                break;
        }
    }

    #endregion
}