using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components;

public class Background : DrawableGameComponent
{
    #region Private Fields

    private SpriteBatch _spriteBatch;
    private Texture2D _pixel;
    private Rectangle _bounds;
    private Color _color;

    #endregion

    #region Public Properties

    public Rectangle Bounds
    {
        get => _bounds;
        set => _bounds = value;
    }

    #endregion

    #region Constructor

    public Background(Game game, Rectangle? bounds, Color? color) : base(game)
    {
        _bounds = bounds ?? Rectangle.Empty;
        _color = color ?? Color.White;
    }

    #endregion

    #region Public Methods

    public void SetBounds(Rectangle bounds)
    {
        _bounds = bounds;
    }

    public void SetColor(Color color)
    {
        _color = color;
    }

    #endregion

    #region Override Methods

    protected override void LoadContent()
    {
        // Initialize the sprite batch and pixel texture for drawing
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Create a 1x1 white pixel texture for drawing rectangles
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();

        _spriteBatch.Draw(_pixel, _bounds, _color);

        _spriteBatch.End();
    }

    #endregion
}