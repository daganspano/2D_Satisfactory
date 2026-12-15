using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace _2D_Satisfactory.Components;

/// <summary>
/// Represents a character in the game, handling its movement, animation, and rendering.
/// </summary>
public abstract class Character : DrawableGameComponent
{
    #region Constants

    private const int CharactersPerRow = 4;
    private const float DefaultScale = 1f;
    private static readonly Point SourceLocationStart = new Point(1, 2);
    private static readonly Point CharacterAtlasSize = new Point(126, 104);
    private const int FrameWidth = 18;
    private const int FrameHeight = 26;

    #endregion

    #region Private Fields

    private SpriteBatch _spriteBatch;
    private Texture2D _texture;
    private Rectangle _sourceRectangle;
    private Point _character;
    private int _speed;
    private AnimationFrame _animationFrame;
    private CharacterDirectionFrame _directionFrame;
    private AnimationFrame _previousAnimationFrame;
    private double _animationTimer;
    private double _animationSpeed;

    #endregion

    #region Protected Properties

    /// <summary>
    /// Gets or sets the position of the character in the game world. This property is used to determine where the character is drawn on the screen and can be modified to move the character around the game environment.
    /// </summary>
    protected Vector2 Position { get; set;}

    /// <summary>
    /// Gets or sets the scale the character is drawn at, applied around the center of the sprite.
    /// </summary>
    protected float Scale { get; set; }

    /// <summary>
    /// Gets or sets the current animation frame of the character. This property is used to determine which frame of the character's animation should be displayed, allowing for smooth transitions between different states such as running, walking, or standing still.
    /// </summary>
    protected CharacterDirectionFrame Direction
    {
        get => _directionFrame;
        set => _directionFrame = value;
    }

    /// <summary>
    /// Gets or sets a value indicating whether the character is currently moving. This property is used to control the character's animation and behavior, allowing for different animations to be played when the character is in motion versus when it is stationary.
    /// </summary>
    protected bool IsMoving { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the character was moving in the previous update cycle. This property is used to determine if the character has just started or stopped moving, which can trigger specific animations or behaviors based on changes in movement state.
    /// </summary>
    protected bool WasMoving { get; set; }

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets or sets the speed of the character. This property controls how fast the character moves within the game world and can be adjusted to create different movement dynamics. Changing the speed also affects the animation speed, ensuring that the character's visual representation matches its movement rate.
    /// </summary>
    public int Speed
    {
        get => _speed;
        set 
        {
            _speed = value;
            SetAnimationSpeed();
        }
    }

    /// <summary>
    /// Gets or sets the index of the character within the character atlas. This property is used to determine which character sprite to display, allowing for multiple characters to be represented using a single texture atlas. The index is calculated based on the character's position in the atlas grid.
    /// </summary>
    public int CharacterIndex
    {
        get => _character.Y * CharactersPerRow + _character.X;
        set => _character = new Point(value % CharactersPerRow, value / CharactersPerRow);
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the Character class with the specified game context and character index. This constructor sets up the character's initial state, including its position, animation frame, direction, and speed. It also calculates the animation speed based on the character's movement speed to ensure smooth animations during gameplay.
    /// </summary>
    /// <param name="game">The game instance that this character belongs to.</param>
    /// <param name="characterIndex">The index of the character, used to determine its initial frame and position.</param>
    protected Character(Game game, int characterIndex) : base(game)
    {
        _sourceRectangle = new Rectangle(Point.Zero, GameData.PlayerHitBox.Size);
        CharacterIndex = characterIndex;
        _animationFrame = AnimationFrame.Stationary;
        _directionFrame = CharacterDirectionFrame.Down;
        _animationTimer = 0;
        SetAnimationSpeed();
        Scale = DefaultScale;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content required for rendering the character, including the sprite batch, texture, and sound effect. This method initializes the necessary resources for drawing the character on the screen and playing walking sounds.
    /// </summary>
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        _texture = Game.Content.Load<Texture2D>("construction_workers");
    }

    /// <summary>
    /// Updates the character's state, including its animation frame and source rectangle, based on the elapsed game time. This method is called during the game's update phase and handles the logic for animating the character's movement and updating its visual representation on the screen.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        // Update frame for the animation and direction based on the current direction vector
        UpdateFrame(gameTime);

        // Update the source rectangle based on the current frame and character
        UpdateSourceRectangle();
    }

    /// <summary>
    /// Draws the character on the screen using the internal SpriteBatch. This method is called during the game's draw phase and handles rendering the character sprite at its current position, applying the appropriate source rectangle for the character's frame and orientation. The draw offset is applied to ensure the character is rendered correctly relative to the game world.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // // HitBox
        // var pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        // pixel.SetData([ Color.White ]);
        // _spriteBatch.Draw(pixel, new Rectangle(Position.ToPoint(), GameData.PlayerHitBox.Size), Color.White * 0.4f);

        // Character
        Vector2 origin = _sourceRectangle.Size.ToVector2() * 0.5f;
        _spriteBatch.Draw(_texture, Position + origin, _sourceRectangle, Color.White, 0f, origin, Scale, SpriteEffects.None, 0f);

        _spriteBatch.End();
    }

    #endregion
    
    #region Private Methods

    /// <summary>
    /// Sets the animation speed based on the character's movement speed. This method calculates the appropriate animation speed to ensure that the character's animations are synchronized with its movement, providing a smooth visual experience during gameplay.
    /// </summary>
    private void SetAnimationSpeed()
    {
        _animationSpeed = 0.2 * 100 / 140 * Math.Sqrt(140.0 / _speed);
    }
    
    /// <summary>
    /// Updates the animation frame of the character based on its movement state and elapsed game time. This method handles the logic for transitioning between different animation frames, ensuring that the character's visual representation reflects its current movement status. It also manages the timing of frame changes to create smooth animations during gameplay.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    private void UpdateFrame(GameTime gameTime)
    {
        // Update the animation timer
        _animationTimer += gameTime.ElapsedGameTime.TotalSeconds;

        if (!IsMoving)
        {
            _animationFrame = AnimationFrame.Stationary;
            _animationTimer = 0;
            return;
        }

        // Start the running animation immediately when the character starts moving
        if (!WasMoving) _animationTimer = _animationSpeed;

        // Update the animation
        if (_animationTimer > _animationSpeed)
        {
            switch (_animationFrame)
            {
                case AnimationFrame.Running1:
                case AnimationFrame.Running2:
                    _animationFrame = AnimationFrame.Stationary;
                    break;
                case AnimationFrame.Stationary:
                    _animationFrame = _previousAnimationFrame == AnimationFrame.Running1 ? AnimationFrame.Running2 : AnimationFrame.Running1;
                    _previousAnimationFrame = _animationFrame;
                    break;
            }
            _animationTimer -= _animationSpeed;
        }
    }

    /// <summary>
    /// Updates the source rectangle of the character sprite based on the current animation frame, character index, and texture properties.
    /// </summary>
    private void UpdateSourceRectangle()
    {
        Point frame = new Point(FrameWidth * (int)_animationFrame, FrameHeight * (int)_directionFrame);

        _sourceRectangle.Location = SourceLocationStart + CharacterAtlasSize * _character + frame;
    }
    
    #endregion
}