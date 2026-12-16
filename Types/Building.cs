using _2D_Satisfactory.Components;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

#nullable enable

namespace _2D_Satisfactory.Types;

/// <summary>
/// Represents a building in the game, including its properties such as ID, location, and orientation. This class serves as a base class for specific types of buildings, such as machines.
/// </summary>
[JsonDerivedType(typeof(MachineBuilding), "machine")]
public class Building
{
    #region Public Properties

    /// <summary>
    /// Gets the unique identifier for the building.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the location of the building in the game world, represented as a Point structure.
    /// </summary>
    public Point Location { get; }

    /// <summary>
    /// Gets the orientation of the building, which can be either "horizontal" or "vertical". This property is nullable, indicating that it may not always be applicable.
    /// </summary>
    public BuildingDirectionFrame Orientation { get; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="Building"/> class with the specified ID, location, and optional orientation.
    /// </summary>
    /// <param name="id">The unique identifier for the building.</param>
    /// <param name="location">The location of the building in the game world.</param>
    /// <param name="orientation">The orientation of the building, which can be either "horizontal" or "vertical". This parameter is optional.</param>
    public Building(string id, Point location, BuildingDirectionFrame orientation)
    {
        Id = id;
        Location = location;
        Orientation = orientation;
    }

    #endregion
}
