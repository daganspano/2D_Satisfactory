using System;
using System.Collections.Generic;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _2D_Satisfactory.Components.ButtonClasses;

/// <summary>
/// Represents a button in the game, handling its appearance, text, and click functionality.
/// </summary>
public class Button
{
    #region Constants

    private const int ButtonWidthRaw = 320;
    private const int ButtonHeightRaw = 88;
    private static readonly Dictionary<string, Color> ButtonTextColors = new Dictionary<string, Color>
    {
        { "Default", new Color(0x96, 0x52, 0x14) },
        { "Hover", new Color(0xFF, 0x91, 0x2D) },
        { "Clicked", new Color(0x6E, 0x3C, 0x12) }
    };

    #endregion

    #region Private Fields

    // Texture and font fields
    private Texture2D _buttonTexture;
    private SpriteFont _font;

    // Button fields
    private readonly float _buttonScale;
    private readonly float _buttonWidthScaled;
    private readonly float _buttonHeightScaled;
    private readonly Vector2 _buttonPosition;
    private Rectangle _sourceRectangle;

    // Text fields
    private readonly string _text;
    private Color _textColor;
    private Vector2 _textPosition;

    // Function to call when the button is clicked
    private readonly Action _onClick;
    private bool _isClicked;
    private bool _wasPreviouslyPressed;

    #endregion

    #region Public Properties

    /// <summary>
    /// The position of the button on the screen.
    /// </summary>
    public Vector2 ButtonPosition => _buttonPosition;

    /// <summary>
    /// The width of the button after scaling.
    /// </summary>
    public float ButtonWidthScaled => _buttonWidthScaled;

    /// <summary>
    /// The height of the button after scaling.
    /// </summary>
    public float ButtonHeightScaled => _buttonHeightScaled;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the Button class with the specified text, scale, vertical position, and click action.
    /// </summary>
    /// <param name="text">The text to display on the button.</param>
    /// <param name="buttonScale">The scale factor for the button size.</param>
    /// <param name="yPosition">The vertical position of the button on the screen.</param>
    /// <param name="onClick">The action to perform when the button is clicked.</param>
    public Button(string text, float buttonScale, float yPosition, Action onClick)
    {
        _text = text;
        _buttonScale = buttonScale;
        _onClick = onClick;
        _isClicked = false;
        _wasPreviouslyPressed = true;
        _buttonWidthScaled = ButtonWidthRaw * _buttonScale;
        _buttonHeightScaled = ButtonHeightRaw * _buttonScale;
        _buttonPosition = new Vector2((GameData.ScreenSize.X - _buttonWidthScaled) / 2, yPosition);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Loads the button texture and font, and calculates the text position based on the button size and scale.
    /// </summary>
    /// <param name="content">The content manager used to load the button texture and font.</param>
    public void LoadContent(ContentManager content) 
    {
        _buttonTexture = content.Load<Texture2D>("button_atlas");
        _font = content.Load<SpriteFont>("Orbitron-Bold");
        
        Vector2 textSize = _font.MeasureString(_text);
        _textPosition = _buttonPosition + new Vector2((_buttonWidthScaled - textSize.X) / 2, (_buttonHeightScaled - textSize.Y) / 2);
    }

    /// <summary>
    /// Updates the button's state based on user input, changing its appearance and triggering the click action if necessary.
    /// </summary>
    /// <param name="isSelected">Indicates whether the button is currently selected.</param>
    public void Update(bool isSelected)
    {
        int startX = 0;
        Color newTextColor = ButtonTextColors["Default"];

        // Check current input state
        bool isCurrentlyPressed =
            Mouse.GetState().LeftButton == ButtonState.Pressed || 
            Keyboard.GetState().IsKeyDown(Keys.Enter) || 
            GamePad.GetState(PlayerIndex.One).IsButtonDown(Buttons.A);

        if (_isClicked)
        {
            _onClick();
            _isClicked = false;
            startX = 2;
            newTextColor = ButtonTextColors["Clicked"];
        }
        else if (isSelected)
        {
            if (isCurrentlyPressed)
            {
                startX = 2;
                newTextColor = ButtonTextColors["Clicked"];
                if (!_wasPreviouslyPressed) _isClicked = true;
            }
            else 
            {
                startX = 1;
                newTextColor = ButtonTextColors["Hover"];
            }
        }

        _wasPreviouslyPressed = isCurrentlyPressed;
        _sourceRectangle = new Rectangle(startX * ButtonWidthRaw, 0, ButtonWidthRaw, ButtonHeightRaw);
        _textColor = newTextColor;
    }

    /// <summary>
    /// Draws the button and its text using the provided sprite batch.
    /// </summary>
    /// <param name="spriteBatch">The sprite batch used to draw the button and its text.</param>
    public void Draw(SpriteBatch spriteBatch)
    {
        // Draw the button texture
        spriteBatch.Draw(
            _buttonTexture, 
            _buttonPosition, 
            _sourceRectangle, 
            Color.White, 
            rotation: 0f, 
            origin: Vector2.Zero, 
            _buttonScale, 
            effects: SpriteEffects.None, 
            layerDepth: 0f
        );

        // Draw the button text
        spriteBatch.DrawString(_font, _text, _textPosition, _textColor);
    }

    #endregion
}
