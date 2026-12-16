using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Screens;

/// <summary>
/// Represents a screen in the game, managing its state and components.
/// </summary>
public abstract class Screen
{
    #region Private Fields

    private readonly GameComponentCollection _components = new GameComponentCollection();

    #endregion

    #region Protected Properties

    /// <summary>
    /// Gets the collection of components associated with the screen.
    /// </summary>
    protected GameComponentCollection Components => _components;

    #endregion

    #region Public Methods

    /// <summary>
    /// Loads the content for the screen and its components. This method should be called when the screen is first displayed or when its content needs to be refreshed.
    /// </summary>
    public virtual void LoadContent()
    {
        foreach (var component in _components)
        {
            component.Initialize();
        }
    }

    /// <summary>
    /// Updates the screen and its components based on the elapsed game time. This method should be called in the game's update loop to handle input, animations, and other dynamic behavior.
    /// </summary>
    /// <param name="gameTime">The elapsed game time since the last update.</param>
    public virtual void Update(GameTime gameTime)
    {
        foreach (var component in _components)
        {
            if (component is IUpdateable)
            {
                ((IUpdateable)component).Update(gameTime);
            }
        }
    }

    /// <summary>
    /// Draws the screen and its components. This method should be called in the game's draw loop to render the visual elements of the screen.
    /// </summary>
    /// <param name="gameTime">The elapsed game time since the last draw.</param>
    public virtual void Draw(GameTime gameTime)
    {
        foreach (var component in _components)
        {
            if (component is IDrawable)
            {
                ((IDrawable)component).Draw(gameTime);
            }
        }
    }

    #endregion
}
