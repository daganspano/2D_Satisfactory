using _2D_Satisfactory.Components;
using _2D_Satisfactory.Components.Machines;
using _2D_Satisfactory.ParticleClasses;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens.MainGame;

/// <summary>
/// Represents the main game screen, managing the game's components and their interactions.
/// </summary>
public class GameScreen : Screen
{
    #region Private Fields

    private readonly Game _game;
    private readonly List<IGameComponent> _buildingComponents = new List<IGameComponent>();

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets the particle system used for the hand mining effects.
    /// </summary>
    public HandMiningParticleSystem MiningParticles { get; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the GameScreen class, setting up the necessary components for the main game screen.
    /// </summary>
    /// <param name="game">The game instance to which this screen belongs.</param>
    /// <param name="getScreenState">Gets the current state of the screen manager.</param>
    public GameScreen(Game game, Func<ScreenManagerState> getScreenState)
    {
        _game = game;
        MiningParticles = new HandMiningParticleSystem(game, 100);
        Components.Add(new Tilemap(game));
        Components.Add(MiningParticles);
        Components.Add(new Player(game));
        Components.Add(new ControlsDisplay(game, getScreenState));
        Components.Add(new InventoryDisplay(game));
        Components.Add(new ProcessHandler(game));
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Rebuilds the building components and their hit boxes from <see cref="GameData.Buildings"/>. Call after a game is created or loaded.
    /// </summary>
    public void LoadBuildings()
    {
        foreach (var component in _buildingComponents)
        {
            Components.Remove(component);
            (component as IDisposable)?.Dispose();
        }
        _buildingComponents.Clear();
        GameData.ObjectHitBoxes.Clear();

        foreach (var building in GameData.Buildings)
        {
            DrawableBuilding component;

            if (building is MachineBuilding machine) component = new Assembler(_game, machine);
            else component = new CraftingBench(_game, building);

            // The hit box is set in Initialize, so it must be read afterwards.
            component.Initialize();
            GameData.ObjectHitBoxes.Add(component.HitBox);
            _buildingComponents.Add(component);

            // Insert after the Tilemap so buildings update after it resets the interaction state and draw on top of it.
            Components.Insert(_buildingComponents.Count, component);
        }
    }

    #endregion

    #region Screen Methods

    /// <summary>
    /// Draws the components of the game screen. Assemblers are drawn last so that they appear on top of the other components.
    /// </summary>
    /// <param name="gameTime">The elapsed game time since the last draw.</param>
    public override void Draw(GameTime gameTime)
    {
        foreach (var component in Components)
        {
            if (component is IDrawable && component is not Assembler)
            {
                ((IDrawable)component).Draw(gameTime);
            }
        }

        foreach (var component in Components)
        {
            if (component is IDrawable && component is Assembler)
            {
                ((IDrawable)component).Draw(gameTime);
            }
        }
    }

    #endregion
}