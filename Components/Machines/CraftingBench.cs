using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;

namespace _2D_Satisfactory.Components.Machines;

/// <summary>
/// Represents a crafting bench in the game, providing functionality for crafting items. This class inherits from DrawableBuilding and manages the visual representation, interaction bounds, and player interactions specific to crafting benches.
/// </summary>
public class CraftingBench : DrawableBuilding
{
    #region Constants

    private const string AtlasFile = "crafting_bench_atlas";
    private const PlayerInteraction PlayerInteraction = PlayerInteraction.OpenCraftingMenu;

    #endregion

    #region Private Fields

    private readonly Rectangle _hitBox;

    #endregion

    #region Constructor
    
    /// <summary>
    /// Initializes a new instance of the CraftingBench class, setting up the necessary properties for rendering and interaction. This constructor is called by the GameScreen to create a crafting bench based on the provided building data.
    /// </summary>
    /// <param name="game">The game instance to which this crafting bench belongs.</param>
    /// <param name="building">The building data used to initialize the crafting bench.</param>
    public CraftingBench(Game game, Building building):
        base(game, building, AtlasFile, PlayerInteraction)
    {
        bool isHorizontal = building.Orientation == BuildingDirectionFrame.Left ||
            building.Orientation == BuildingDirectionFrame.Right;

        _hitBox = new Rectangle(
            x: building.Location.X * TileSize,
            y: building.Location.Y * TileSize,
            width: isHorizontal ? 3 * TileSize : 2 * TileSize,
            height: isHorizontal ? 2 * TileSize : 3 * TileSize
        );

        bool isSecondInAtlasRow = building.Orientation == BuildingDirectionFrame.Down ||
            building.Orientation == BuildingDirectionFrame.Right;

        _sourceRectangle = new Rectangle(
            x: isSecondInAtlasRow ? _hitBox.Width : 0,
            y: isHorizontal ? _hitBox.Width : 0,
            width: _hitBox.Width,
            height: _hitBox.Height
        );
    }

    #endregion

    #region DrawableBuilding Methods

    /// <summary>
    /// Gets the location of the crafting bench in the game world, which is determined by the hit box's location. This method is used for rendering and interaction purposes, allowing other components to determine where the crafting bench is positioned on the screen.
    /// </summary>
    /// <returns>The location of the crafting bench in the game world as a Vector2.</returns>
    protected override Vector2 GetLocation() => _hitBox.Location.ToVector2();

    /// <summary>
    /// Gets the hit box of the crafting bench, which defines the area that can interact with other game components. This method is used for collision detection and interaction handling in the game, allowing players to interact with the crafting bench when they are within its bounds.
    /// </summary>
    /// <returns>The hit box of the crafting bench as a Rectangle.</returns>
    protected override Rectangle GetHitBox() => _hitBox;

    #endregion
}