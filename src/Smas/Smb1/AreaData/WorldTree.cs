namespace Maseya.Smas.Smb1.AreaData;

using System.Collections.ObjectModel;

/// <summary>
/// Represents a collection of all levels in all worlds in SMB1.
/// </summary>
public class WorldTree
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WorldTree"/> class
    /// with no worlds.
    /// </summary>
    public WorldTree()
    {
        WorldNodes = [];
    }

    /// <summary>
    /// Gets the collection of worlds in the tree.
    /// </summary>
    public Collection<WorldNode> WorldNodes
    {
        get;
    }
}
