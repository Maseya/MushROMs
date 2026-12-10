// <copyright file="MathHelper.cs" organization="Maseya">
//     Copyright (c) 2026 spel werdz rite. All rights reserved. Licensed
//     under GNU Affero General Public License. See LICENSE in project
//     root for full license information, or visit
//     https://www.gnu.org/licenses/#AGPL
// </copyright>

namespace Maseya.Snes;

using System.Globalization;
using System.Linq;

/// <summary>
/// Provides utility methods for common mathematical operations.
/// </summary>
public static class MathHelper
{
    /// <summary>
    /// The default tolerance used when comparing floating-point values.
    /// </summary>
    public const float DefaultTolerance = 1e-7f;

    /// <summary>
    /// Calculates the largest power of 2 that is a lower-bound for a given
    /// integer.
    /// </summary>
    /// <param name="x">
    /// The integer to lower-bound.
    /// </param>
    /// <returns>
    /// The largest power of 2 that does not exceed <paramref name="x"/>, or 0
    /// if <paramref name="x"/> is nonpositive.
    /// </returns>
    public static int BitFloor(int x)
    {
        x |= x >> 1;
        x |= x >> 2;
        x |= x >> 4;
        x |= x >> 8;
        x |= x >> 16;

        return x ^ (x >> 1);
    }

    /// <summary>
    /// Calculates the smallest power of 2 that is an upper-bound for a given integer.
    /// </summary>
    /// <param name="x">
    /// The integer to upper-bound.
    /// </param>
    /// <returns>
    /// An integer that is the smallest power of 2 that upper-bounds <paramref
    /// name="x"/>.
    /// </returns>
    /// <exception cref="OverflowException">
    /// The smallest power of 2 that upper-bounds <paramref name="x"/> cannot be
    /// represented as an <see cref="Int32"/>.
    /// </exception>
    public static int BitCeil(int x)
    {
        if (x <= 0)
        {
            return 0;
        }

        x--;
        x |= x >> 1;
        x |= x >> 2;
        x |= x >> 4;
        x |= x >> 8;
        x |= x >> 16;

        return checked(x + 1);
    }

    /// <summary>
    /// Divides <paramref name="x"/> by <paramref name="m"/> and rounds the result
    /// toward negative infinity (floor division).
    /// </summary>
    /// <param name="x">The dividend.</param>
    /// <param name="m">The divisor.</param>
    /// <returns>The quotient rounded toward negative infinity.</returns>
    /// <remarks>
    /// Unlike standard integer division, which truncates toward zero, this method
    /// rounds the quotient toward negative infinity. Intermediate calculations
    /// use <see cref="Int64"/> to avoid overflow during division and rounding.
    /// The result must fit within the range of <see cref="Int32"/>.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="m"/> is zero.
    /// </exception>
    /// <exception cref="OverflowException">
    /// The quotient rounded toward negative infinity cannot be represented as an
    /// <see cref="Int32"/>.
    /// </exception>
    public static int FloorDiv(int x, int m)
    {
        ArgumentOutOfRangeException.ThrowIfZero(m);

        var quotient = (long)x / m;
        var remainder = (long)x % m;

        if (remainder != 0 && (x < 0) != (m < 0))
        {
            quotient--;
        }

        return checked((int)quotient);
    }

    /// <summary>
    /// Divides <paramref name="x"/> by <paramref name="m"/> and rounds the result
    /// toward positive infinity (ceiling division).
    /// </summary>
    /// <param name="x">The dividend.</param>
    /// <param name="m">The divisor.</param>
    /// <returns>The quotient rounded toward positive infinity.</returns>
    /// <remarks>
    /// Unlike standard integer division, which truncates toward zero, this method
    /// rounds the quotient toward positive infinity. Intermediate calculations
    /// use <see cref="Int64"/> to avoid overflow during division and rounding.
    /// The result must fit within the range of <see cref="Int32"/>.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="m"/> is zero.
    /// </exception>
    /// <exception cref="OverflowException">
    /// The quotient rounded toward positive infinity cannot be represented as an
    /// <see cref="Int32"/>.
    /// </exception>
    public static int CeilDiv(int x, int m)
    {
        ArgumentOutOfRangeException.ThrowIfZero(m);

        var quotient = (long)x / m;
        var remainder = (long)x % m;

        if (remainder != 0 && (x < 0) == (m < 0))
        {
            quotient++;
        }

        return checked((int)quotient);
    }

    /// <summary>
    /// Attempts to parse a two-character hexadecimal string as a byte.
    /// </summary>
    /// <param name="token">The text to parse.</param>
    /// <param name="value">
    /// The parsed byte when parsing succeeds, even if <paramref name="token"/>
    /// is not exactly two characters; otherwise, zero.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="token"/> is exactly two
    /// characters and can be parsed as a hexadecimal byte; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool TryGetHexByte(string token, out byte value)
    {
        return Byte.TryParse(
            token,
            NumberStyles.HexNumber,
            CultureInfo.CurrentUICulture,
            out value)
            && token.Length == 2;
    }

    /// <summary>
    /// Determines whether two floating-point values are equal within
    /// <see cref="DefaultTolerance"/>.
    /// </summary>
    /// <param name="left">
    /// The first value to compare.
    /// </param>
    /// <param name="right">
    /// The second value to compare.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the absolute difference between the values is
    /// no greater than <see cref="DefaultTolerance"/>; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool EqualsWithTolerance(float left, float right)
    {
        return EqualsWithTolerance(left, right, DefaultTolerance);
    }

    /// <summary>
    /// Determines whether two floating-point values are equal within a
    /// specified tolerance.
    /// </summary>
    /// <param name="left">
    /// The first value to compare.
    /// </param>
    /// <param name="right">
    /// The second value to compare.
    /// </param>
    /// <param name="tolerance">
    /// The maximum allowed absolute difference.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the absolute difference between the values is
    /// no greater than <paramref name="tolerance"/>; otherwise,
    /// <see langword="false"/>.
    /// </returns>
    public static bool EqualsWithTolerance(float left, float right, float tolerance)
    {
        return Math.Abs(left - right) <= tolerance;
    }

    /// <summary>
    /// Replaces a value with a limit when they are within a specified
    /// tolerance.
    /// </summary>
    /// <param name="value">
    /// The value to snap.
    /// </param>
    /// <param name="limit">
    /// The limit to snap to.
    /// </param>
    /// <param name="tolerance">
    /// The maximum allowed absolute difference.
    /// </param>
    /// <returns>
    /// <paramref name="limit"/> if the values are within
    /// <paramref name="tolerance"/>; otherwise, <paramref name="value"/>.
    /// </returns>
    public static float SnapToLimit(float value, float limit, float tolerance)
    {
        return EqualsWithTolerance(value, limit, tolerance) ? limit : value;
    }

    /// <summary>
    /// Clamps a value to an inclusive range.
    /// </summary>
    /// <param name="value">
    /// The value to clamp.
    /// </param>
    /// <param name="min">
    /// The inclusive lower bound.
    /// </param>
    /// <param name="max">
    /// The inclusive upper bound.
    /// </param>
    /// <returns>
    /// The value clamped to the range, or <see cref="Single.NaN"/> if
    /// <paramref name="value"/> is NaN or <paramref name="max"/> is less than
    /// <paramref name="min"/>.
    /// </returns>
    public static float Clamp(float value, float min, float max)
    {
        return ClampWithTolerance(value, min, max, 0);
    }

    /// <summary>
    /// Clamps a value to an inclusive range, treating values within a
    /// specified tolerance of either bound as equal to that bound.
    /// </summary>
    /// <param name="value">
    /// The value to clamp.
    /// </param>
    /// <param name="min">
    /// The inclusive lower bound.
    /// </param>
    /// <param name="max">
    /// The inclusive upper bound.
    /// </param>
    /// <param name="tolerance">
    /// The maximum absolute difference treated as equality.
    /// </param>
    /// <returns>
    /// The value clamped to the range; the midpoint when the bounds are within
    /// <paramref name="tolerance"/>; or <see cref="Single.NaN"/> if
    /// <paramref name="value"/> is NaN or the range is invalid.
    /// </returns>
    public static float ClampWithTolerance(
        float value,
        float min,
        float max,
        float tolerance)
    {
        return
            // NaN cannot be clamped to a range.
            Single.IsNaN(value)
            ? Single.NaN

            // If max and min are equal within the desired precision, clamp to the midpoint.
            : EqualsWithTolerance(max, min, tolerance)
            ? (max + min) / 2

            // No number can be clamped to this range.
            : max < min
            ? Single.NaN

            // Clamp left
            : EqualsWithTolerance(value, min, tolerance) || value < min
            ? min

            // Clamp right
            : EqualsWithTolerance(value, max, tolerance) || value > max
            ? max

            // Return original value
            : value;
    }

    /// <summary>
    /// Returns the largest of the supplied values.
    /// </summary>
    /// <param name="value1">
    /// The first value to compare.
    /// </param>
    /// <param name="value2">
    /// The second value to compare.
    /// </param>
    /// <param name="values">
    /// Additional values to compare.
    /// </param>
    /// <returns>
    /// The largest supplied value.
    /// </returns>
    public static float Max(float value1, float value2, params float[] values)
    {
        var max = Math.Max(value1, value2);
        if (values.Length > 0)
        {
            max = Math.Max(max, values.Max());
        }

        return max;
    }

    /// <summary>
    /// Returns the smallest of the supplied values.
    /// </summary>
    /// <param name="value1">
    /// The first value to compare.
    /// </param>
    /// <param name="value2">
    /// The second value to compare.
    /// </param>
    /// <param name="values">
    /// Additional values to compare.
    /// </param>
    /// <returns>
    /// The smallest supplied value.
    /// </returns>
    public static float Min(float value1, float value2, params float[] values)
    {
        var min = Math.Min(value1, value2);
        if (values.Length > 0)
        {
            min = Math.Min(min, values.Min());
        }

        return min;
    }

    /// <summary>
    /// Linearly interpolates between two values.
    /// </summary>
    /// <param name="left">
    /// The value returned when <paramref name="value"/> is zero.
    /// </param>
    /// <param name="right">
    /// The value returned when <paramref name="value"/> is one.
    /// </param>
    /// <param name="value">
    /// The interpolation amount.
    /// </param>
    /// <returns>
    /// The interpolated value.
    /// </returns>
    public static float Lerp(float left, float right, float value)
    {
        // right * value + (left * (1 - value))
        return left + ((right - left) * value);
    }

    /// <summary>
    /// Linearly interpolates between two colors.
    /// </summary>
    /// <param name="top">
    /// The color returned when <paramref name="alpha"/> is zero.
    /// </param>
    /// <param name="bottom">
    /// The color returned when <paramref name="alpha"/> is one.
    /// </param>
    /// <param name="alpha">
    /// The interpolation amount.
    /// </param>
    /// <returns>
    /// The color with each component interpolated by <paramref name="alpha"/>.
    /// </returns>
    public static ColorF Lerp(ColorF top, ColorF bottom, float alpha)
    {
        return new ColorF(
            Lerp(top.Alpha, bottom.Alpha, alpha),
            Lerp(top.Red, bottom.Red, alpha),
            Lerp(top.Green, bottom.Green, alpha),
            Lerp(top.Blue, bottom.Blue, alpha));
    }
}
