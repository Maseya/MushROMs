namespace Maseya.Smas.Smb1.AreaData;

using System.Collections.ObjectModel;

/// <summary>
/// Represents a world and its levels.
/// </summary>
public class WorldNode
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WorldNode"/> class
    /// with no levels.
    /// </summary>
    public WorldNode()
    {
        LevelNodes = [];
    }

    /// <summary>
    /// Gets the collection of levels in the world.
    /// </summary>
    public Collection<LevelNode> LevelNodes
    {
        get;
    }
}
