using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace _2D_Satisfactory.Components;

/// <summary>
/// Represents a tilemap component in the game, responsible for rendering the map's tiles and handling interactions with specific tile types, such as iron ore deposits. This class extends DrawableGameComponent and provides methods to load the map, update its offset, and draw the tiles on the screen.
/// </summary>
public class Tilemap: DrawableGameComponent
{
    #region Constants

    private static readonly Point TileSize = new Point(16);
    private static readonly Point AtlasDimensions = new Point(5, 1);
    private static readonly List<int> IronOreDepositTileIndices = [ 4 ];
    private static readonly Matrix TitleScreenTransformMatrix = Matrix.CreateScale(2f, 2f, 1f);

    #endregion

    #region Private Fields

    private static SpriteBatch _spriteBatch;
    private Texture2D _atlas;
    private Point _mapSize;
    private int[][] _map;
    private Rectangle[] _tiles;
    private readonly bool _includeOffset;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the Tilemap class with the specified game instance and an optional parameter to disable offset. The constructor sets up the tilemap component, determining whether to include an offset when rendering the tiles based on the provided disableOffset parameter.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="disableOffset">Indicates whether to disable the offset when rendering the tiles.</param>
    public Tilemap(Game game, bool disableOffset = false): base(game)
    {
        _includeOffset = !disableOffset;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Determines whether a given hitbox (represented as a Rectangle) can mine iron ore deposits on the map. This method checks for collisions between the hitbox and any iron ore deposit tiles by calling the Map's IsCollidingWithIronOreDeposit method. If a collision is detected, it indicates that the hitbox can mine iron ore, and the method returns true; otherwise, it returns false.
    /// </summary>
    /// <param name="hitBox">The hitbox to check for mining iron ore deposits.</param>
    /// <returns>True if the hitbox can mine iron ore deposits; otherwise, false.</returns>
    public bool CanMineIronOre(Rectangle hitBox)
    {
        for (int y = 0; y < _mapSize.Y; y++)
        {
            for (int x = 0; x < _mapSize.X; x++)
            {
                if (IronOreDepositTileIndices.Contains(_map[y][x]))
                {
                    Rectangle tileRectangle = new Rectangle(x * TileSize.X, y * TileSize.Y, TileSize.X, TileSize.Y);
                    if (hitBox.Intersects(tileRectangle))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content required for rendering the tilemap, including the sprite batch, texture atlas, and tile rectangles. This method initializes the necessary resources for drawing the map's tiles on the screen.
    /// </summary>
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

        _atlas = Game.Content.Load<Texture2D>("background_atlas");

        _tiles = new Rectangle[AtlasDimensions.X * AtlasDimensions.Y];
        for (int y = 0; y < AtlasDimensions.Y; y++)
        {
            for (int x = 0; x < AtlasDimensions.X; x++)
            {
                _tiles[y * AtlasDimensions.X + x] = new Rectangle(x * TileSize.X, y * TileSize.Y, TileSize.X, TileSize.Y);
            }
        }

        SetMap();

        _mapSize = new Point(_map[0].Length, _map.Length);
        GameData.WorldSize = (_mapSize * TileSize).ToVector2();
    }

    /// <summary>
    /// Updates the tilemap's state, checking for interactions between the player and specific tile types, such as iron ore deposits. If the player's hitbox intersects with an iron ore deposit tile, the player's interaction state is updated accordingly. This method is called during the game's update phase to handle game logic related to the tilemap.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        GameData.InteractingBuilding = null;
        GameData.PlayerInteraction = CanMineIronOre(GameData.PlayerHitBox) ? PlayerInteraction.HandMineIronOre : PlayerInteraction.None;
    }

    /// <summary>
    /// Draws the tilemap on the screen using the internal SpriteBatch. This method is called during the game's draw phase and handles rendering the map's tiles with the current offset applied. It begins a new sprite batch, iterates through the map's tile data, and draws each tile at its corresponding position, then ends the sprite batch.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Draw(GameTime gameTime)
    {
        if (_includeOffset) _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: GameData.TransformMatrix);
        else _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: TitleScreenTransformMatrix);

        for (int y = 0; y < _mapSize.Y; y++)
        {
            for (int x = 0; x < _mapSize.X; x++)
            {
                Vector2 position = new Vector2(x * TileSize.X, y * TileSize.Y);
                int index = _map[y][x];
                _spriteBatch.Draw(_atlas, position, _tiles[index], Color.White);
            }
        }
                
        _spriteBatch.End();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Sets the internal map data for the tilemap by reading map.csv, defining the layout of tiles in a 2D array. Each line of the file is one row of tiles, written either as one digit per tile or as comma-separated values. Each integer value in the array corresponds to a specific tile type, with 0 representing empty space and 4 representing iron ore deposits. This method initializes the map data used for rendering and interaction within the game.
    /// </summary>
    private void SetMap()
    {
        string mapPath = Path.Combine(AppContext.BaseDirectory, "Components", "map.csv");

        _map = File.ReadLines(mapPath)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .Select(line => line.Contains(',')
                ? line.Split(',').Select(cell => int.Parse(cell.Trim())).ToArray()
                : line.Select(tile => int.Parse(tile.ToString())).ToArray())
            .ToArray();
    }

    #endregion
}