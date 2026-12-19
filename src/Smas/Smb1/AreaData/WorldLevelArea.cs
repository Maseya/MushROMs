namespace Maseya.Smas.Smb1.AreaData;

using System;

/// <summary>
/// Represents a level's area identified by its world and level numbers.
/// </summary>
public readonly struct WorldLevelArea : IEquatable<WorldLevelArea>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WorldLevelArea"/>
    /// structure.
    /// </summary>
    /// <param name="worldNumber">
    /// The zero-based world number.
    /// </param>
    /// <param name="levelNumber">
    /// The zero-based level number within the world.
    /// </param>
    /// <param name="areaNumber">
    /// The area number associated with the level, or -1 if unspecified.
    /// </param>
    /// <param name="subAreaPage">
    /// The starting page of a sub-area, or -1 if this is not a sub-area.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="worldNumber"/> or <paramref name="levelNumber"/>
    /// is less than zero, or <paramref name="areaNumber"/> or
    /// <paramref name="subAreaPage"/> is less than -1.
    /// </exception>
    public WorldLevelArea(
        int worldNumber,
        int levelNumber,
        int areaNumber = -1,
        int subAreaPage = -1)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(
            worldNumber,
            0,
            nameof(worldNumber));
        ArgumentOutOfRangeException.ThrowIfLessThan(
            levelNumber,
            0,
            nameof(levelNumber));
        ArgumentOutOfRangeException.ThrowIfLessThan(
            areaNumber,
            -1,
            nameof(areaNumber));
        ArgumentOutOfRangeException.ThrowIfLessThan(
            subAreaPage,
            -1,
            nameof(subAreaPage));

        WorldNumber = worldNumber;
        LevelNumber = levelNumber;
        AreaNumber = areaNumber;
        SubAreaPage = subAreaPage;
    }

    /// <summary>
    /// Gets the zero-based world number.
    /// </summary>
    public int WorldNumber
    {
        get;
    }

    /// <summary>
    /// Gets the zero-based level number within the world.
    /// </summary>
    public int LevelNumber
    {
        get;
    }

    /// <summary>
    /// Gets the area number associated with the level, or -1 if unspecified.
    /// </summary>
    public int AreaNumber
    {
        get;
    }

    /// <summary>
    /// Gets a value indicating whether this instance represents a sub-area.
    /// </summary>
    public bool IsSubArea
    {
        get
        {
            return SubAreaPage != -1;
        }
    }

    /// <summary>
    /// Gets the starting page of the sub-area, or -1 if this is not a sub-area.
    /// </summary>
    public int SubAreaPage
    {
        get;
    }

    /// <summary>
    /// Determines whether two <see cref="WorldLevelArea"/> values are equal.
    /// </summary>
    /// <param name="left">
    /// The first value to compare.
    /// </param>
    /// <param name="right">
    /// The second value to compare.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the values have the same world, level, and
    /// area numbers; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator ==(WorldLevelArea left, WorldLevelArea right)
    {
        return left.WorldNumber == right.WorldNumber
            && left.LevelNumber == right.LevelNumber
            && left.AreaNumber == right.AreaNumber;
    }

    /// <summary>
    /// Determines whether two <see cref="WorldLevelArea"/> values are not
    /// equal.
    /// </summary>
    /// <param name="left">
    /// The first value to compare.
    /// </param>
    /// <param name="right">
    /// The second value to compare.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the values do not have the same world,
    /// level, and area numbers; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool operator !=(WorldLevelArea left, WorldLevelArea right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Determines whether this instance has the same world, level, and area
    /// numbers as another <see cref="WorldLevelArea"/>.
    /// </summary>
    /// <param name="other">
    /// The value to compare with this instance.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the values have the same world, level, and
    /// area numbers; otherwise, <see langword="false"/>.
    /// </returns>
    public bool Equals(WorldLevelArea other)
    {
        return this == other;
    }

    /// <summary>
    /// Determines whether this instance is equal to a specified object.
    /// </summary>
    /// <param name="obj">
    /// The object to compare with this instance.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="obj"/> is a
    /// <see cref="WorldLevelArea"/> with the same world, level, and area
    /// numbers; otherwise, <see langword="false"/>.
    /// </returns>
    public override bool Equals(object? obj)
    {
        return obj is WorldLevelArea other && Equals(other);
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance.
    /// </returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(WorldNumber, LevelNumber, AreaNumber);
    }

    /// <summary>
    /// Returns the string representation of this instance.
    /// </summary>
    /// <returns>
    /// A string representation of this instance.
    /// </returns>
    public override string ToString()
    {
        return !IsSubArea
            ? $"W{WorldNumber + 1:X}-{LevelNumber + 1:X} [{AreaNumber:X2}H]"
            : $"[{AreaNumber:X2}H] p=[{SubAreaPage}]";
    }
}
