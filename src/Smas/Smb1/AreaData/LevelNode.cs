// <copyright file="LevelNode.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite. All rights reserved. Licensed
//     under GNU Affero General Public License. See LICENSE in project
//     root for full license information, or visit
//     https://www.gnu.org/licenses/#AGPL
// </copyright>

namespace Maseya.Smas.Smb1.AreaData;

using System.Collections.Generic;

/// <summary>
/// Represents a level and its associated sub-areas.
/// </summary>
public class LevelNode
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LevelNode"/> class
    /// with no sub-areas.
    /// </summary>
    public LevelNode()
    {
        SubAreas = [];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LevelNode"/> class
    /// with the specified area number and sub-areas.
    /// </summary>
    /// <param name="area">
    /// The area number for the level.
    /// </param>
    /// <param name="subAreas">
    /// The sub-areas associated with the level.
    /// </param>
    public LevelNode(int area, IEnumerable<SubArea> subAreas)
    {
        AreaNumber = area;
        SubAreas = [.. subAreas];
    }

    /// <summary>
    /// Gets or sets the area number for the level.
    /// </summary>
    public int AreaNumber
    {
        get;
        set;
    }

    /// <summary>
    /// Gets the set of sub-areas associated with the level.
    /// </summary>
    public HashSet<SubArea> SubAreas
    {
        get;
    }
}
