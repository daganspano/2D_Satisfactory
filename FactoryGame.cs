using _2D_Satisfactory.Screens;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory;

public class FactoryGame : Game
{
    #region Private Fields

    // GraphicsDeviceManager is responsible for managing the graphics device and its settings.
    private readonly GraphicsDeviceManager _graphics;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the FactoryGame class, setting up graphics, content, and game components.
    /// </summary>
    public FactoryGame()
    {
        // Initialize the graphics device manager with specific settings for full-screen mode and preferred back buffer dimensions.
        _graphics = new GraphicsDeviceManager(this)
        {
            HardwareModeSwitch = false,
            IsFullScreen = true,
            PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width,
            PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height
        };
        _graphics.ApplyChanges();
        Content.RootDirectory = "Content";
        IsMouseVisible = true;

        // Set game data properties
        GameData.ScreenSize = new Vector2(_graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);
        GameData.PlayerPosition = (0.5f * GameData.ScreenSize).ToPoint();

        // Create components
        MusicPlayer musicPlayer = new MusicPlayer(this);
        ScreenManager screenManager = new ScreenManager(
            this, 
            onMusicPlayerStateChange: musicPlayer.SetState, 
            onToggleMusic: musicPlayer.ToggleMusic
        );

        // Add components
        Components.Add(screenManager);
        Components.Add(musicPlayer);
    }

    #endregion

    #region Game Methods

    /// <summary>
    /// Draws the game screen, clearing it with a sky blue color before rendering the current game state.
    /// </summary>
    /// <param name="gameTime">The game time object providing timing information for the current frame.</param>
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.SkyBlue);
        base.Draw(gameTime);
    }

    #endregion
}
