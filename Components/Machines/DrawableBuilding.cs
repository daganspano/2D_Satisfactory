using System;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components.Machines;

/// <summary>
/// Represents a drawable building in the game, providing a base class for specific types of buildings such as assemblers and crafting benches. This class manages the visual representation, interaction bounds, and player interactions for buildings in the game.
/// </summary>
public abstract class DrawableBuilding : DrawableGameComponent
{
    #region Constants

    protected const int TileSize = 16;
    private static readonly Point InteractionBoundsPadding = new Point(TileSize, TileSize);
    private static readonly Color InteractionBoundsColor = Color.White * 0.4f;

    #endregion

    #region Private Fields

    private SpriteBatch _spriteBatch;
    private readonly string _atlasFile;
    private Texture2D _atlas;
    private Background _background;
    private readonly Building _building;
    private Vector2 _location;
    private Rectangle _hitBox;
    private Rectangle _interactionBounds;
    private bool _isInInteractionRange;
    private readonly PlayerInteraction _playerInteraction;

    #endregion

    #region Protected Fields

    /// <summary>
    /// Gets or sets the source rectangle used for rendering the building's texture from the atlas. This rectangle defines the portion of the texture to be drawn on the screen.
    /// </summary>
    protected Rectangle _sourceRectangle;

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets the hit box of the building, which defines the area that can interact with other game components. This property is used for collision detection and interaction handling in the game.
    /// </summary>
    public Rectangle HitBox => _hitBox;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the DrawableBuilding class, setting up the necessary properties for rendering and interaction. This constructor is called by derived classes to provide specific building data, atlas file, and player interaction type.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="building">The building data used to initialize the drawable building.</param>
    /// <param name="atlasFile">The file path to the texture atlas for the building.</param>
    /// <param name="playerInteraction">The type of player interaction associated with the building.</param>
    public DrawableBuilding(Game game, Building building, string atlasFile, PlayerInteraction playerInteraction) : base(game)
    {
        _building = building;
        _atlasFile = atlasFile;
        _playerInteraction = playerInteraction;
    }

    #endregion

    #region Protected Methods

    /// <summary>
    /// Gets the location of the building in the game world. This method should be implemented by derived classes to provide the specific location based on the building's properties.
    /// </summary>
    /// <returns>The location of the building in the game world as a Vector2.</returns>
    protected abstract Vector2 GetLocation();

    /// <summary>
    /// Gets the hit box of the building in the game world. This method should be implemented by derived classes to provide the specific hit box based on the building's properties.
    /// </summary>
    /// <returns>The hit box of the building in the game world as a Rectangle.</returns>
    protected abstract Rectangle GetHitBox();

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Initializes the drawable building, setting up its location, hit box, interaction bounds, and background for rendering. This method is called when the component is added to the game and prepares it for interaction and drawing.
    /// </summary>
    public override void Initialize()
    {
        _location = GetLocation();
        _hitBox = GetHitBox();

        _interactionBounds = _hitBox;
        _interactionBounds.Location -= InteractionBoundsPadding;
        _interactionBounds.Size += InteractionBoundsPadding * 2;

        _background = new Background(Game, _interactionBounds, InteractionBoundsColor, doesTransform: true);

        base.Initialize();
    } 

    /// <summary>
    /// Loads the content for the drawable building, including the texture atlas and sprite batch for rendering. This method is called when the game is loading its content and prepares the necessary resources for drawing the building on the screen.
    /// </summary>
    protected override void LoadContent()
    {
        _atlas = Game.Content.Load<Texture2D>(_atlasFile);
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        _background.Initialize();
    }

    /// <summary>
    /// Updates the state of the drawable building, checking for player interaction and updating the interaction range status. This method is called every frame to handle interactions and update the building's state based on the player's position and actions.
    /// </summary>
    /// <param name="gameTime">The game time information for the current frame.</param>
    public override void Update(GameTime gameTime)
    {
        if (GameData.PlayerHitBox.Intersects(_interactionBounds))
        {
            _isInInteractionRange = true;
            GameData.InteractingBuilding = _building;
            GameData.PlayerInteraction = _playerInteraction;
        }
        else
        {
            _isInInteractionRange = false;
        }
    }

    /// <summary>
    /// Draws the drawable building on the screen, including its background if the player is in interaction range. This method is called every frame to render the building's texture from the atlas and handle visual representation based on the player's proximity and interaction state.
    /// </summary>
    /// <param name="gameTime">The game time information for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        if (_isInInteractionRange) _background.Draw(gameTime);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: GameData.TransformMatrix);
        
        _spriteBatch.Draw(_atlas, _location, _sourceRectangle, Color.White);

        _spriteBatch.End();
    }

    #endregion
}