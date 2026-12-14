using System;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components.Machines;

/// <summary>
/// Represents a crafting bench in the game, allowing players to interact with it for crafting purposes.
/// </summary>
public class CraftingBench : DrawableGameComponent
{
    private SpriteBatch _spriteBatch;
    private Texture2D _atlas;
    private Texture2D _pixel;
    private Rectangle _hitBox;
    private Rectangle _interactionBounds;
    private Building _building;
    private bool _isInInteractionRange;

    /// <summary>
    /// Gets the hit box of the crafting bench, which defines the area it occupies in the game world. This property is used for collision detection and interaction with the player character.
    /// </summary>
    public Rectangle HitBox => _hitBox;

    /// <summary>
    /// Initializes a new instance of the <see cref="CraftingBench"/> class from the given building data. The constructor sets up the hit box and interaction bounds based on the building's tile location and orientation.
    /// </summary>
    /// <param name="game">The game instance that this crafting bench belongs to.</param>
    /// <param name="building">The building data, providing the tile location and orientation ("horizontal" or "vertical").</param>
    /// <exception cref="ArgumentException">Thrown if the orientation is not "horizontal" or "vertical".</exception>
    public CraftingBench(Game game, Building building) : base(game)
    {
        string orientation = building.Orientation;
        if (orientation != "horizontal" && orientation != "vertical")
        {
            throw new ArgumentException("Orientation must be either 'horizontal' or 'vertical'.");
        }

        _building = building;

        int x = building.Location.X * 16;
        int y = building.Location.Y * 16;
        int width = orientation == "horizontal" ? 48 : 32;
        int height = orientation == "horizontal" ? 32 : 48;

        _hitBox = new Rectangle(x, y, width, height);
        _interactionBounds = new Rectangle(x - 16, y - 16, width + 32, height + 32);
    }

    /// <summary>
    /// Loads the content required for the crafting bench, including initializing the sprite batch and creating a pixel texture for rendering. This method is called when the game component is added to the game and is responsible for setting up the necessary graphics resources.
    /// </summary>
    protected override void LoadContent()
    {
        _atlas = Game.Content.Load<Texture2D>("crafting_bench_atlas");
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    /// <summary>
    /// Updates the state of the crafting bench, checking for player interaction. If the player's hit box intersects with the interaction bounds of the crafting bench, it sets the player's interaction state to "openCraftingMenu". This method is called during the game's update phase and handles the logic for detecting player interactions with the crafting bench.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        if (GameData.PlayerHitBox.Intersects(_interactionBounds))
        {
            _isInInteractionRange = true;
            GameData.InteractingBuilding = _building;
            GameData.PlayerInteraction = "openCraftingMenu";
        }
        else
        {
            _isInInteractionRange = false;
        }
    }

    /// <summary>
    /// Draws the crafting bench on the screen, including its hit box and interaction bounds for debugging purposes. This method is called during the game's draw phase and handles rendering the visual representation of the crafting bench, as well as highlighting its hit box and interaction area to assist with development and testing.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: GameData.TransformMatrix);

        if (_isInInteractionRange) _spriteBatch.Draw(_pixel, _interactionBounds, Color.White * 0.4f);
        _spriteBatch.Draw(_atlas, _hitBox.Location.ToVector2(), new Rectangle(0, 0, _hitBox.Width, _hitBox.Height), Color.White);
        _spriteBatch.End();
    }
}