using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace _2D_Satisfactory.Components.Machines;

/// <summary>
/// Represents a drawable machine building in the game, providing functionality for rendering, interaction, and animation.
/// </summary>
public class Assembler : DrawableBuilding
{
    #region Constants

    private const string AtlasFile = "assembler_atlas";
    private const PlayerInteraction Interaction = PlayerInteraction.OpenAssemblerMenu;
    private const double AnimationSpeed = 0.1;
    private static readonly Point BaseSize = new Point(4, 4) * TileSize;
    private static readonly Point SpriteSize = new Point(64, 80);
    private static readonly Vector2 SpriteHeightOffset = (SpriteSize - BaseSize).ToVector2();

    #endregion

    #region Private Fields

    private readonly MachineBuilding _building;
    private Vector2 _location;
    private Rectangle _hitBox;
    private double _animationTimer;
    private int _animationFrame;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the Assembler class, setting up the necessary properties for rendering and interaction. This constructor is called by the GameScreen to create an assembler based on the provided machine building data.
    /// </summary>
    public Assembler(Game game, MachineBuilding building) :
        base(game, building, AtlasFile, Interaction)
    {
        _building = building;
        _hitBox = new Rectangle(building.Location * TileSize, BaseSize);
        _location = _hitBox.Location.ToVector2() - SpriteHeightOffset;
        _sourceRectangle = new Rectangle(Point.Zero, SpriteSize);
        _animationTimer = 0f;
        _animationFrame = 0;
    }

    #endregion

    #region DrawableBuilding Methods

    /// <summary>
    /// Gets the location of the assembler in the game world, which is determined by the hit box's location adjusted for the sprite's height offset. This method is used for rendering and interaction purposes, allowing other components to determine where the assembler is positioned on the screen.
    /// </summary>
    /// <returns>The location of the assembler in the game world.</returns>
    protected override Vector2 GetLocation() => _location;

    /// <summary>
    /// Gets the hit box of the assembler, which defines the area that can interact with other game components. This property is used for collision detection and interaction handling in the game.
    /// </summary>
    /// <returns>The hit box of the assembler.</returns>
    protected override Rectangle GetHitBox() => _hitBox;

    /// <summary>
    /// Updates the assembler's state, including its animation frame based on whether it is processing. This method is called every frame to ensure that the assembler's visual representation reflects its current state in the game.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        UpdateFrame(gameTime);
    }

    #endregion

    # region Private Methods

    /// <summary>
    /// Updates the animation frame of the assembler based on its processing state. If the assembler is processing, it cycles through animation frames at a defined speed; otherwise, it resets to the idle frame. This method ensures that the visual representation of the assembler accurately reflects its operational state in the game.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    private void UpdateFrame(GameTime gameTime)
    {
        if (_building.IsProcessing)
        {
            _animationTimer += gameTime.ElapsedGameTime.TotalSeconds;

            if (_animationTimer >= AnimationSpeed)
            {
                _animationTimer = 0f;
                _animationFrame += 1;
                if (_animationFrame < 2 || _animationFrame > 9) _animationFrame = 2;
                _sourceRectangle.Y = _animationFrame * 80;
            }
        }
        else
        {
            _animationFrame = 0;
            _animationTimer = 0f;
            _sourceRectangle.Y = 0;
        }
    }

    #endregion
}