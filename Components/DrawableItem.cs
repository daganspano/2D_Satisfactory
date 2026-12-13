using System;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components;

public class DrawableItem : DrawableGameComponent
{
    #region Private Fields

    private bool _isVisible;
    private bool _isHovered;
    private SpriteBatch _spriteBatch;
    private Background _background;

    // Icon properties
    private Texture2D _iconAtlas;
    private Vector2 _iconPosition;
    private Rectangle _iconSourceRectangle;
    private float _iconScale;

    // Number display properties
    private int _numberOfItem;
    private int _numberRequired;
    private SpriteFont _font;
    private Background _numberDisplayBackground;
    private string _numberDisplayText;
    private Vector2 _numberDisplayTextPosition;
    private float _numberDisplayTextScale;

    #endregion

    #region Public Properties

    public bool IsVisible => _isVisible;

    #endregion

    #region Constructor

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

    public void Update(bool isVisible, bool isHovered, Point location, int numberOfItem, int? numberRequired)
    {
        _isVisible = isVisible;
        if (!_isVisible) return;

        if (_isHovered != isHovered)
        {
            _isHovered = isHovered;
            _background.SetColor(_isHovered ? Color.Gray : Color.LightGray);
        }

        _numberOfItem = numberOfItem;
        _numberRequired = numberRequired ?? -1;

        _background.SetBounds(new Rectangle(location, _background.Bounds.Size));
        _iconPosition = _background.Bounds.Center.ToVector2() - new Vector2(32, 32) * _iconScale / 2f;
        SetNumberDisplayProperties();
    }

    #endregion

    #region Override Methods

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

    private void SetIconProperties(int iconIndex)
    {
        Point iconSize = new Point(32, 32);

        // Set source rectangle
        Point sourceLocation = new Point(iconIndex * iconSize.X, 0);
        _iconSourceRectangle = new Rectangle(sourceLocation, iconSize);
   
        // Set scale (4/5 of the bounds width)
        _iconScale = 0.8f * _background.Bounds.Width / iconSize.X;

        // Set position (centered using the scaled icon size)
        _iconPosition = _background.Bounds.Center.ToVector2() - iconSize.ToVector2() * _iconScale / 2f;
    }

    private void SetNumberDisplayProperties()
    {
        _numberDisplayText = _numberOfItem.ToString();
        if (_numberRequired >= 0) _numberDisplayText += $"/{_numberRequired}";
        
        _numberDisplayTextScale = 0.5f;

        Vector2 textSize = _font.MeasureString(_numberDisplayText) * _numberDisplayTextScale;
        Point backgroundSize = new Point((int)(textSize.X + 4), (int)(textSize.Y + 4));
        Point backgroundLocation = _background.Bounds.Location + _background.Bounds.Size - backgroundSize;
        Rectangle numberDisplayBounds = new Rectangle(backgroundLocation, backgroundSize);
        _numberDisplayBackground.SetBounds(numberDisplayBounds);

        _numberDisplayTextPosition = numberDisplayBounds.Location.ToVector2() + new Vector2(2, 2);
    }

    private void DrawIcon()
    {
        _spriteBatch.Begin();

        _spriteBatch.Draw(_iconAtlas, _iconPosition, _iconSourceRectangle, Color.White, rotation: 0f, origin: Vector2.Zero, scale: _iconScale, effects: SpriteEffects.None, layerDepth: 0f);

        _spriteBatch.End();
    }

    private void DrawNumberDisplay(GameTime gameTime)
    {
        _numberDisplayBackground.Draw(gameTime);

        _spriteBatch.Begin();

        _spriteBatch.DrawString(_font, _numberDisplayText, _numberDisplayTextPosition, Color.White, rotation: 0f, origin: Vector2.Zero, scale: _numberDisplayTextScale, effects: SpriteEffects.None, layerDepth: 0f);

        _spriteBatch.End();
    }

    #endregion
}