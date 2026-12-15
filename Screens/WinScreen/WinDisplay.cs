using _2D_Satisfactory.Components.ButtonClasses;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Screens.WinScreenClasses;

public class WinDisplay : DrawableGameComponent
{
    #region Private Fields
    private SpriteBatch _spriteBatch;
    private Texture2D _pixel;
    private SpriteFont _font;
    private readonly Rectangle _backgroundBounds;
    private readonly string _text;
    private Vector2 _textPosition;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the WinDisplay class, setting up the background bounds and the text to display.
    /// </summary>
    /// <param name="game">The game instance.</param>
    public WinDisplay(Game game) : base(game)
    {
        var screenSize = GameData.ScreenSize.ToPoint();

        var location = new Point(screenSize.X / 4, (int)(screenSize.Y * 0.1f));
        var size = new Point(screenSize.X / 2, (int)(screenSize.Y * 0.8f));
        _backgroundBounds = new Rectangle(location, size);
        _text = "You Win!";
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets the vertical position for the buttons of the win display, which are placed below the text.
    /// </summary>
    /// <returns>The vertical position of the top of the buttons.</returns>
    public int GetButtonYPosition()
    {
        Vector2 textSize = Game.Content.Load<SpriteFont>("Orbitron-Regular").MeasureString("You Win!");
        int padding = 16;
        int displayHeight = (int)(textSize.Y + padding + ButtonGroup.GetHeight(4));
        int yPosition = ((int)GameData.ScreenSize.Y - displayHeight) / 2 + (int)textSize.Y + padding;
        return yPosition;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content required for the win display, including the sprite batch, pixel texture, and font, and calculates the position of the text.
    /// </summary>
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Load the pixel texture.
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);

        // Load the font
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");
        Vector2 textSize = _font.MeasureString(_text);

        int padding = 16;
        int displayHeight = (int)(textSize.Y + padding + ButtonGroup.GetHeight(4));
        int yPosition = _backgroundBounds.Center.Y - displayHeight / 2;
        _textPosition = new Vector2(_backgroundBounds.Center.X - textSize.X / 2, yPosition);
    }

    /// <summary>
    /// Draws the background and text of the win display when it is visible.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Draw(GameTime gameTime)
    {
        if (!Visible) return;

        _spriteBatch.Begin();

        // Draw background
        _spriteBatch.Draw(_pixel, _backgroundBounds, Color.Black * 0.5f);

        // Draw text
        _spriteBatch.DrawString(_font, _text, _textPosition, Color.White);

        _spriteBatch.End();
    }

    #endregion
}