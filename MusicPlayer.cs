using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Media;

namespace _2D_Satisfactory;

/// <summary>
/// A game component that manages background music for the game.
/// </summary>
public class MusicPlayer : GameComponent
{
    #region Private Fields

    private SongCollection _gameMusic;
    private Song _titleScreenMusic;
    private SongState _currentState;
    private SongState _previousState;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the MusicPlayer class, setting up the music for the game based on the provided game instance.
    /// </summary>
    /// <param name="game">The game instance to which this music player belongs.</param>
    public MusicPlayer(Game game) : base(game)
    {
        _currentState = SongState.TitleScreen;
        _previousState = SongState.TitleScreen;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Sets the current state of the game, which determines which music to play.
    /// </summary>
    /// <param name="state">The new state of the game.</param>
    public void SetState(SongState state)
    {
        _currentState = state;
    }

    /// <summary>
    /// Toggles the music playback between playing and paused states.
    /// </summary>
    public void ToggleMusic()
    {
        if (MediaPlayer.State == MediaState.Playing) MediaPlayer.Pause();
        else if (MediaPlayer.State == MediaState.Paused) MediaPlayer.Resume();
    }

    #endregion

    #region GameComponent Methods

    /// <summary>
    /// Initializes the music player, loading the necessary music content and starting playback based on the current game state.
    /// </summary>
    public override void Initialize()
    {
        // Load the music content
        _titleScreenMusic = Game.Content.Load<Song>("AutomatedDawn");
        Song song2 = Game.Content.Load<Song>("AssemblyLineTrance");
        Song song3 = Game.Content.Load<Song>("ConveyorDawnHorizon");

        // Create a collection of game music
        _gameMusic = SongCollection.Empty;
        _gameMusic.Add(_titleScreenMusic);
        _gameMusic.Add(song2);
        _gameMusic.Add(song3);

        // Start MediaPlayer with the title screen music
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0.08f;
        MediaPlayer.Play(_titleScreenMusic);
    }

    /// <summary>
    /// Updates the music playback based on the current game state.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        if (_currentState != _previousState)
        {
            switch (_currentState)
            {
            case SongState.MainGame:
                MediaPlayer.Stop();
                MediaPlayer.Play(_gameMusic);
                break;

            case SongState.TitleScreen:
                MediaPlayer.Stop();
                MediaPlayer.Play(_titleScreenMusic);
                break;
            }

            _previousState = _currentState;
        }
    }

    #endregion
}