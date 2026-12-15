using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Screens.Title;

/// <summary>
/// Represents the title banner displayed on the title screen of the game.
/// </summary>
public class TitleBanner : DrawableGameComponent
{
    #region Private Fields

    private SpriteBatch _spriteBatch;
    private Texture2D _texture;
    private readonly Vector2 _position;
    private readonly float _scale;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the TitleBanner class, centering the banner horizontally on the screen at the specified vertical position.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="yPosition">The vertical position of the top of the banner.</param>
    public TitleBanner(Game game, float yPosition) : base(game)
    {
        _scale = 0.4f;
        _position = new Vector2((GameData.ScreenSize.X - 1147 * _scale) / 2, yPosition);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Gets the height of the title banner as it is drawn on the screen.
    /// </summary>
    /// <returns>The scaled height of the title banner.</returns>
    public static float GetHeight()
    {
        return 193 * 0.4f;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content required for the title banner, including the sprite batch and the banner texture.
    /// </summary>
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        _texture = Game.Content.Load<Texture2D>("title_banner");
    }

    /// <summary>
    /// Draws the title banner on the screen.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();
        _spriteBatch.Draw(_texture, _position, null, Color.White, 0f, Vector2.Zero, _scale, SpriteEffects.None, 0f);
        _spriteBatch.End();
    }

    #endregion
}