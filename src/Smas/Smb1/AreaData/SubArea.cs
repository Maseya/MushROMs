namespace Maseya.Smas.Smb1.AreaData;

using System;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Represents a sub area and the starting page within that area.
/// </summary>
public readonly struct SubArea : IEquatable<SubArea>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubArea"/> structure.
    /// </summary>
    /// <param name="area">
    /// The index of the level data to load.
    /// </param>
    /// <param name="page">
    /// The starting page where the player is placed.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="area"/> or <paramref name="page"/> is less than zero.
    /// </exception>
    public SubArea(int area, int page)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(area, 0, nameof(area));
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 0, nameof(page));

        Area = area;
        Page = page;
    }

    /// <summary>
    /// Gets the sub area's area index.
    /// </summary>
    public int Area
    {
        get;
    }

    /// <summary>
    /// Gets the starting page where the player is placed.
    /// </summary>
    public int Page
    {
        get;
    }

    /// <summary>
    /// Determines whether two <see cref="SubArea"/> values are equal.
    /// </summary>
    /// <param name="left">
    /// The first value to compare.
    /// </param>
    /// <param name="right">
    /// The second value to compare.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the values are equal; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool operator ==(SubArea left, SubArea right)
    {
        return left.Area == right.Area
            && left.Page == right.Page;
    }

    /// <summary>
    /// Determines whether two <see cref="SubArea"/> values are not equal.
    /// </summary>
    /// <param name="left">
    /// The first value to compare.
    /// </param>
    /// <param name="right">
    /// The second value to compare.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the values are not equal; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool operator !=(SubArea left, SubArea right)
    {
        return !(left == right);
    }

    /// <summary>
    /// Determines whether this instance and another <see cref="SubArea"/>
    /// have the same area and page.
    /// </summary>
    /// <param name="other">
    /// The value to compare with this instance.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="other"/> has the same area
    /// and page as this instance; otherwise, <see langword="false"/>.
    /// </returns>
    public bool Equals(SubArea other)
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
    /// <see cref="SubArea"/> with the same area and page as this instance;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is SubArea other && Equals(other);
    }

    /// <summary>
    /// Returns the hash code for this instance.
    /// </summary>
    /// <returns>
    /// A hash code for this instance.
    /// </returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(Area, Page);
    }

    /// <summary>
    /// Returns the string representation of this instance.
    /// </summary>
    /// <returns>
    /// A string representation of this instance.
    /// </returns>
    public override string ToString()
    {
        return $"[{Area:X2}] P={Page}";
    }
}
