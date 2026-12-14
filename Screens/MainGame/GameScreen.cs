using System;
using System.Collections.Generic;
using _2D_Satisfactory.Components;
using _2D_Satisfactory.Components.Machines;
using _2D_Satisfactory.ParticleClasses;
using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Screens.MainGame;

/// <summary>
/// Represents the main game screen, managing the game's components and their interactions.
/// </summary>
public class GameScreen : Screen
{
    private Game _game;
    private List<IGameComponent> _buildingComponents = new List<IGameComponent>();

    public HandMiningParticleSystem MiningParticles { get; private set; }

    /// <summary>
    /// Initializes a new instance of the GameScreen class, setting up the necessary components for the main game screen.
    /// </summary>
    /// <param name="game">The game instance to which this screen belongs.</param>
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
            Rectangle hitBox;
            DrawableGameComponent component;

            if (building is MachineBuilding machine)
            {
                var assembler = new Assembler(_game, machine);
                hitBox = assembler.HitBox;
                component = assembler;
            }
            else
            {
                var craftingBench = new CraftingBench(_game, building);
                hitBox = craftingBench.HitBox;
                component = craftingBench;
            }

            component.Initialize();
            GameData.ObjectHitBoxes.Add(hitBox);
            _buildingComponents.Add(component);

            // Insert after the Tilemap so buildings update after it resets the interaction state and draw on top of it.
            Components.Insert(_buildingComponents.Count, component);
        }
    }
}