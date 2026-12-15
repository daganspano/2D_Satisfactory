using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components;

public class Background : DrawableGameComponent
{
    #region Private Fields

    private SpriteBatch _spriteBatch;
    private Texture2D _pixel;
    private readonly bool _doesTransform;

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets or sets the bounds of the background rectangle.
    /// </summary>
    public Rectangle Bounds { get; set; }

    /// <summary>
    /// Gets or sets the color of the background rectangle.
    /// </summary>
    public Color Color { get; set; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the Background class with the specified game, bounds, and color.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="bounds">The bounds of the background rectangle.</param>
    /// <param name="color">The color of the background.</param>
    /// <param name="doesTransform">Indicates whether the background should be transformed based on the camera position.</param>
    public Background(Game game, Rectangle? bounds, Color? color, bool doesTransform = false) : base(game)
    {
        Bounds = bounds ?? Rectangle.Empty;
        Color = color ?? Color.White;
        _doesTransform = doesTransform;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Initializes the background component, loading the necessary content for drawing.
    /// </summary>
    protected override void LoadContent()
    {
        // Initialize the sprite batch and pixel texture for drawing
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Create a 1x1 white pixel texture for drawing rectangles
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    /// <summary>
    /// Draws the background rectangle with the specified color and bounds.
    /// </summary>
    /// <param name="gameTime">The game time snapshot for the current frame.</param>
    public override void Draw(GameTime gameTime)
    {
        if (_doesTransform) _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: GameData.TransformMatrix);
        else _spriteBatch.Begin();

        _spriteBatch.Draw(_pixel, Bounds, Color);

        _spriteBatch.End();
    }

    #endregion
}