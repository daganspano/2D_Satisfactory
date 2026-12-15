using _2D_Satisfactory.Components;
using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Screens.MainGame;

public class ProcessHandler : GameComponent
{
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the ProcessHandler class with the specified game.
    /// </summary>
    /// <param name="game">The game instance.</param>
    public ProcessHandler(Game game) : base(game)
    {
    }

    #endregion

    #region GameComponent Methods

    /// <summary>
    /// Updates the processing progress of every machine building in the game based on the elapsed game time.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        foreach (var building in GameData.Buildings)
        {
            if (!(building is MachineBuilding machineBuilding)) continue;
            machineBuilding.UpdateProgress((float)gameTime.ElapsedGameTime.TotalSeconds);

        }
    }

    #endregion
}