using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components;

public class DrawableItem : DrawableGameComponent
{
    #region Constants

    private static readonly Point IconSize = new Point(32, 32);
    private const float IconScaleFactor = 0.8f; // Scale factor for the icon size relative to the background bounds
    private static readonly Point NumberDisplayPadding = new Point(2, 2);
    private const float NumberDisplayTextScale = 0.5f;

    #endregion

    #region Private Fields

    private bool _isVisible;
    private bool _isHovered;
    private SpriteBatch _spriteBatch;
    private readonly Background _background;

    // Icon properties
    private Texture2D _iconAtlas;
    private Vector2 _iconPosition;
    private Rectangle _iconSourceRectangle;
    private float _iconScale;

    // Number display properties
    private int _numberOfItem;
    private int _numberRequired;
    private SpriteFont _font;
    private readonly Background _numberDisplayBackground;
    private string _numberDisplayText;
    private Vector2 _numberDisplayTextPosition;

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets or sets a value indicating whether the drawable item is visible.
    /// </summary>
    public bool IsVisible => _isVisible;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="DrawableItem"/> class with the specified parameters, setting up its background, icon, and number display properties.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="isVisible">Indicates whether the drawable item is initially visible.</param>
    /// <param name="location">The location of the drawable item.</param>
    /// <param name="size">The size of the drawable item.</param>
    /// <param name="iconIndex">The index of the icon in the icon atlas.</param>
    /// <param name="numberOfItem">The number of items to display.</param>
    /// <param name="numberRequired">The number of items required.</param>
    public DrawableItem(Game game, bool isVisible, Point location, int size, int iconIndex, int numberOfItem, int? numberRequired): base(game)
    {
        Rectangle bounds = new Rectangle(location, new Point(size, size));
        _background = new Background(game, bounds, Color.LightGray);
        _numberDisplayBackground = new Background(game, null, Color.DarkOrange);
        
        SetIconProperties(iconIndex);
    
        _isVisible = isVisible;
        _numberOfItem = numberOfItem;
        _numberRequired = numberRequired ?? -1;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Updates the drawable item based on its visibility, hover state, location, number of items, and number required. Adjusts the background color based on hover state and updates the icon and number display properties accordingly.
    /// </summary>
    /// <param name="isVisible">Indicates whether the drawable item is visible.</param>
    /// <param name="isHovered">Indicates whether the drawable item is hovered.</param>
    /// <param name="location">The location of the drawable item.</param>
    /// <param name="numberOfItem">The number of items to display.</param>
    /// <param name="numberRequired">The number of items required.</param>
    public void Update(bool isVisible, bool isHovered, Point location, int numberOfItem, int? numberRequired)
    {
        _isVisible = isVisible;
        if (!_isVisible) return;

        if (_isHovered != isHovered)
        {
            _isHovered = isHovered;
            _background.Color = _isHovered ? Color.Gray : Color.LightGray;
        }

        _numberOfItem = numberOfItem;
        _numberRequired = numberRequired ?? -1;

        _background.Bounds = new Rectangle(location, _background.Bounds.Size);
        _iconPosition = _background.Bounds.Center.ToVector2() - IconSize.ToVector2() * _iconScale * 0.5f;
        SetNumberDisplayProperties();
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content required for the drawable item, including initializing the sprite batch, loading the font, setting up the number display properties, and loading the icon atlas texture. This method is called when the game component is added to the game and is responsible for setting up the necessary graphics resources.
    /// </summary>
    protected override void LoadContent()
    {
        // Load SpriteBatch
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

        // Load font
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");

        SetNumberDisplayProperties();
        _numberDisplayBackground.Initialize();

        // Load background
        _background.Initialize();

        // Load the icon atlas texture.
        _iconAtlas = Game.Content.Load<Texture2D>("items_atlas");
    }

    /// <summary>
    /// Draws the drawable item, including its background, icon, and number display, if it is visible. This method is called during the game's draw phase and handles rendering the drawable item on the screen.
    /// </summary>
    /// <param name="gameTime">The game time information.</param>
    public override void Draw(GameTime gameTime)
    {
        if (!_isVisible) return;

        // Draw background
        _background.Draw(gameTime);

        DrawIcon();

        DrawNumberDisplay(gameTime);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Sets the properties for the icon, including its source rectangle, scale, and position based on the specified icon index. This method calculates the appropriate values to ensure the icon is displayed correctly within the drawable item's background.
    /// </summary>
    /// <param name="iconIndex">The index of the icon within the icon atlas texture.</param>
    private void SetIconProperties(int iconIndex)
    {
        // Set source rectangle
        Point sourceLocation = new Point(iconIndex * IconSize.X, 0);
        _iconSourceRectangle = new Rectangle(sourceLocation, IconSize);
   
        // Set scale (4/5 of the bounds width)
        _iconScale = IconScaleFactor * _background.Bounds.Width / IconSize.X;

        // Set position (centered using the scaled icon size)
        _iconPosition = _background.Bounds.Center.ToVector2() - IconSize.ToVector2() * _iconScale * 0.5f;
    }

    /// <summary>
    /// Sets the properties for the number display, including the text to display, its position,
    /// </summary>
    private void SetNumberDisplayProperties()
    {
        _numberDisplayText = _numberOfItem.ToString();
        if (_numberRequired >= 0) _numberDisplayText += $"/{_numberRequired}";
        
        Vector2 textSize = _font.MeasureString(_numberDisplayText) * NumberDisplayTextScale;
        Point backgroundSize = new Point((int)textSize.X, (int)textSize.Y) + NumberDisplayPadding * 2;
        Point backgroundLocation = _background.Bounds.Location + _background.Bounds.Size - backgroundSize;
        Rectangle numberDisplayBounds = new Rectangle(backgroundLocation, backgroundSize);
        _numberDisplayBackground.Bounds = numberDisplayBounds;

        _numberDisplayTextPosition = numberDisplayBounds.Location.ToVector2() + NumberDisplayPadding.ToVector2();
    }

    /// <summary>
    /// Draws the icon on the screen using the sprite batch, applying the specified source rectangle
    /// </summary>
    private void DrawIcon()
    {
        _spriteBatch.Begin();

        _spriteBatch.Draw(_iconAtlas, _iconPosition, _iconSourceRectangle, Color.White, rotation: 0f, origin: Vector2.Zero, scale: _iconScale, effects: SpriteEffects.None, layerDepth: 0f);

        _spriteBatch.End();
    }

    /// <summary>
    /// Draws the number display, including its background and text, on the screen using the sprite batch. This method is called during the drawable item's draw phase and handles rendering the number of items and required items in a visually distinct manner.
    /// </summary>
    /// <param name="gameTime">The game time information.</param>
    private void DrawNumberDisplay(GameTime gameTime)
    {
        _numberDisplayBackground.Draw(gameTime);

        _spriteBatch.Begin();

        _spriteBatch.DrawString(_font, _numberDisplayText, _numberDisplayTextPosition, Color.White, rotation: 0f, origin: Vector2.Zero, scale: NumberDisplayTextScale, effects: SpriteEffects.None, layerDepth: 0f);

        _spriteBatch.End();
    }

    #endregion
}