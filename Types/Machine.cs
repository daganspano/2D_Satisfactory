namespace _2D_Satisfactory.Types;

/// <summary>
/// Represents a machine type in the game, including its unique identifier, name, and associated icon.
/// </summary>
public class Machine
{
    #region Public Properties

    /// <summary>
    /// Gets the unique identifier for the machine type.
    /// </summary>
    public string Id { get; }

    /// <summary>
    /// Gets the display name of the machine type.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the icon associated with the machine type, typically used for UI representation.
    /// </summary>
    public string Icon { get; }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="Machine"/> class with the specified identifier, name, and icon.
    /// </summary>
    /// <param name="id">The unique identifier for the machine type.</param>
    /// <param name="name">The display name of the machine type.</param>
    /// <param name="icon">The icon associated with the machine type.</param>
    public Machine(string id, string name, string icon)
    {
        Id = id;
        Name = name;
        Icon = icon;
    }

    #endregion
}
