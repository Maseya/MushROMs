namespace Maseya.Snes.Tests;

using System;
using System.Drawing;

using Xunit;

public class ColorFTests
{
    private const float Tolerance = 1e-6f;

    private static void AssertColor(
        ColorF expected,
        ColorF actual,
        float tolerance = Tolerance)
    {
        Assert.InRange(
            Math.Abs(expected.Alpha - actual.Alpha),
            0, tolerance);

        Assert.InRange(
            Math.Abs(expected.Red - actual.Red),
            0, tolerance);

        Assert.InRange(
            Math.Abs(expected.Green - actual.Green),
            0, tolerance);

        Assert.InRange(
            Math.Abs(expected.Blue - actual.Blue),
            0, tolerance);
    }

    #region Construction

    [Fact]
    public void Empty_ReturnsTransparentBlack()
    {
        AssertColor(
            ColorF.FromArgb(0, 0, 0, 0),
            ColorF.Empty);
    }

    [Fact]
    public void FromArgb_DefaultAlpha_IsOpaque()
    {
        var color = ColorF.FromArgb(0.25f, 0.5f, 0.75f);

        Assert.Equal(1f, color.Alpha);
        Assert.Equal(0.25f, color.Red);
        Assert.Equal(0.5f, color.Green);
        Assert.Equal(0.75f, color.Blue);
    }

    [Theory]
    [InlineData(-1f, 0f)]
    [InlineData(-0.5f, 0f)]
    [InlineData(0f, 0f)]
    [InlineData(0.5f, 0.5f)]
    [InlineData(1f, 1f)]
    [InlineData(1.5f, 1f)]
    [InlineData(2f, 1f)]
    public void FromArgb_ClampsComponents(float input, float expected)
    {
        var color = ColorF.FromArgb(input, input, input, input);

        Assert.Equal(expected, color.Alpha);
        Assert.Equal(expected, color.Red);
        Assert.Equal(expected, color.Green);
        Assert.Equal(expected, color.Blue);
    }

    [Fact]
    public void FromArgb_WithExistingColor_ReplacesAlpha()
    {
        var original = ColorF.FromArgb(
            0.25f, 0.2f, 0.4f, 0.6f);

        var result = ColorF.FromArgb(0.75f, original);

        Assert.Equal(0.75f, result.Alpha);
        Assert.Equal(original.Red, result.Red);
        Assert.Equal(original.Green, result.Green);
        Assert.Equal(original.Blue, result.Blue);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void FromArgb_NaN_ThrowsArgumentException(int component)
    {
        var values = new float[] { 1, 0.5f, 0.5f, 0.5f };
        values[component] = Single.NaN;

        _ = Assert.Throws<NaNArgumentException>(() =>
            ColorF.FromArgb(
                values[0],
                values[1],
                values[2],
                values[3]));
    }

    #endregion

    #region Derived properties

    [Theory]
    [InlineData(1f, 0f, 0f, 1f)]
    [InlineData(0f, 1f, 0f, 1f)]
    [InlineData(0f, 0f, 1f, 1f)]
    [InlineData(0.5f, 0.5f, 0.5f, 0.5f)]
    public void Max_ReturnsLargestRgbComponent(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.Equal(expected, color.Max);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 0f)]
    [InlineData(0f, 1f, 0f, 0f)]
    [InlineData(0f, 0f, 1f, 0f)]
    [InlineData(0.5f, 0.5f, 0.5f, 0.5f)]
    public void Min_ReturnsSmallestRgbComponent(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.Equal(expected, color.Min);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 1f)]
    [InlineData(0f, 1f, 0f, 1f)]
    [InlineData(0f, 0f, 1f, 1f)]
    [InlineData(0.5f, 0.5f, 0.5f, 0f)]
    [InlineData(1f, 0.5f, 0f, 1f)]
    public void Chroma_ReturnsDifferenceBetweenMaxAndMin(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.Equal(expected, color.Chroma);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 0.5f)]
    [InlineData(0f, 1f, 0f, 0.5f)]
    [InlineData(0f, 0f, 1f, 0.5f)]
    [InlineData(0.5f, 0.5f, 0.5f, 0.5f)]
    [InlineData(1f, 1f, 1f, 1f)]
    [InlineData(0f, 0f, 0f, 0f)]
    public void Lightness_ReturnsAverageOfMaxAndMin(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.Equal(expected, color.Lightness);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 0f)]
    [InlineData(0f, 1f, 0f, 1f / 3f)]
    [InlineData(0f, 0f, 1f, 2f / 3f)]
    [InlineData(0f, 0f, 0f, 0f)]
    [InlineData(1f, 1f, 1f, 0f)]
    public void Hue_ReturnsExpectedValue(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.InRange(
            Math.Abs(color.Hue - expected),
            0, Tolerance);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 0f)]
    [InlineData(1f, 1f, 0f, 60f)]
    [InlineData(0f, 1f, 0f, 120f)]
    [InlineData(0f, 1f, 1f, 180f)]
    [InlineData(0f, 0f, 1f, 240f)]
    [InlineData(1f, 0f, 1f, 300f)]
    public void HueDegrees_ReturnsExpectedDegrees(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.InRange(
            Math.Abs(color.HueDegrees - expected),
            0, Tolerance);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 1f)]
    [InlineData(0f, 1f, 0f, 1f)]
    [InlineData(0f, 0f, 1f, 1f)]
    [InlineData(0.5f, 0.5f, 0.5f, 0f)]
    [InlineData(1f, 1f, 1f, 0f)]
    public void Saturation_ReturnsExpectedValue(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.InRange(
            Math.Abs(color.Saturation - expected),
            0, Tolerance);
    }

    [Theory]
    [InlineData(1f, 0f, 0f, 0.299f)]
    [InlineData(0f, 1f, 0f, 0.587f)]
    [InlineData(0f, 0f, 1f, 0.114f)]
    [InlineData(1f, 1f, 1f, 1f)]
    [InlineData(0f, 0f, 0f, 0f)]
    public void Luma_UsesRec601Weights(
        float red, float green, float blue, float expected)
    {
        var color = ColorF.FromArgb(red, green, blue);

        Assert.InRange(
            Math.Abs(color.Luma - expected),
            0, Tolerance);
    }

    #endregion

    #region CMY and CMYK

    [Fact]
    public void FromCmy_ConvertsComponents()
    {
        var color = ColorF.FromCmy(0.2f, 0.4f, 0.6f);

        AssertColor(
            ColorF.FromArgb(0.8f, 0.6f, 0.4f),
            color);
    }

    [Fact]
    public void FromCmy_PreservesAlpha()
    {
        var color = ColorF.FromCmy(
            0.25f, 0.2f, 0.4f, 0.6f);

        Assert.Equal(0.25f, color.Alpha);
    }

    [Fact]
    public void FromCmyk_ConvertsComponents()
    {
        var color = ColorF.FromCmyk(
            0.2f, 0.4f, 0.6f, 0.25f);

        AssertColor(
            ColorF.FromArgb(0.6f, 0.45f, 0.3f),
            color);
    }

    [Fact]
    public void FromCmyk_PreservesAlpha()
    {
        var color = ColorF.FromCmyk(
            0.25f, 0.2f, 0.4f, 0.6f, 0.25f);

        Assert.Equal(0.25f, color.Alpha);
    }

    #endregion

    #region HSL and HCY

    [Theory]
    [InlineData(0f, 1f, 0.5f, 1f, 0f, 0f)]
    [InlineData(1f / 6f, 1f, 0.5f, 1f, 1f, 0f)]
    [InlineData(1f / 3f, 1f, 0.5f, 0f, 1f, 0f)]
    [InlineData(0.5f, 1f, 0.5f, 0f, 1f, 1f)]
    [InlineData(2f / 3f, 1f, 0.5f, 0f, 0f, 1f)]
    [InlineData(5f / 6f, 1f, 0.5f, 1f, 0f, 1f)]
    public void FromHsl_ConvertsPrimaryAndSecondaryColors(
        float hue,
        float saturation,
        float lightness,
        float red,
        float green,
        float blue)
    {
        var color = ColorF.FromHsl(
            hue, saturation, lightness);

        AssertColor(
            ColorF.FromArgb(red, green, blue),
            color);
    }

    [Fact]
    public void FromHsl_ZeroSaturation_ReturnsGray()
    {
        var color = ColorF.FromHsl(0.5f, 0f, 0.4f);

        AssertColor(
            ColorF.FromArgb(0.4f, 0.4f, 0.4f),
            color);
    }

    [Fact]
    public void FromHsl_PreservesAlpha()
    {
        var color = ColorF.FromHsl(
            0.25f, 0f, 1f, 0.5f);

        Assert.Equal(0.25f, color.Alpha);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(1f / 6f)]
    [InlineData(1f / 3f)]
    [InlineData(0.5f)]
    [InlineData(2f / 3f)]
    [InlineData(5f / 6f)]
    public void FromHsl_RoundTripsHue(float hue)
    {
        var original = ColorF.FromHsl(hue, 1f, 0.5f);
        var result = ColorF.FromHsl(
            original.Hue,
            original.Saturation,
            original.Lightness);

        AssertColor(original, result);
    }

    #endregion

    #region System.Drawing.Color conversions

    [Fact]
    public void FromSystemDrawingColor_ConvertsComponents()
    {
        var original = Color.FromArgb(128, 64, 128, 192);

        var result = ColorF.FromSystemDrawingColor(original);

        AssertColor(
            ColorF.FromArgb(
                128f / 255f,
                64f / 255f,
                128f / 255f,
                192f / 255f),
            result);
    }

    [Fact]
    public void ToSystemDrawingColor_RoundsComponents()
    {
        var original = ColorF.FromArgb(
            0.5f, 0.25f, 0.5f, 0.75f);

        var result = ColorF.ToSystemDrawingColor(original);

        Assert.Equal(Color.FromArgb(128, 64, 128, 191), result);
    }

    [Fact]
    public void ExplicitConversion_FromColor_ConvertsComponents()
    {
        var original = Color.FromArgb(128, 64, 128, 192);

        var result = (ColorF)original;

        AssertColor(
            ColorF.FromSystemDrawingColor(original),
            result);
    }

    [Fact]
    public void ExplicitConversion_ToColor_ConvertsComponents()
    {
        var original = ColorF.FromArgb(
            1f, 0.25f, 0.5f, 0.75f);

        var result = (Color)original;

        Assert.Equal(Color.FromArgb(255, 64, 128, 191), result);
    }

    #endregion

    #region Alpha compositing

    [Fact]
    public void SourceOver_TransparentTop_ReturnsBottom()
    {
        var top = ColorF.FromArgb(0f, 1f, 0f, 0f);
        var bottom = ColorF.FromArgb(1f, 0f, 0f, 1f);

        AssertColor(bottom, ColorF.SourceOver(top, bottom));
    }

    [Fact]
    public void SourceOver_OpaqueTop_ReturnsTop()
    {
        var top = ColorF.FromArgb(1f, 1f, 0f, 0f);
        var bottom = ColorF.FromArgb(1f, 0f, 0f, 1f);

        AssertColor(top, ColorF.SourceOver(top, bottom));
    }

    [Fact]
    public void SourceOver_HalfTransparentTop_BlendsCorrectly()
    {
        var top = ColorF.FromArgb(0.5f, 1f, 0f, 0f);
        var bottom = ColorF.FromArgb(1f, 0f, 0f, 1f);

        var result = ColorF.SourceOver(top, bottom);

        AssertColor(
            ColorF.FromArgb(1f, 0.5f, 0f, 0.5f),
            result);
    }

    [Fact]
    public void AlphaBlend_UsesSourceOver()
    {
        var top = ColorF.FromArgb(0.5f, 1f, 0f, 0f);
        var bottom = ColorF.FromArgb(1f, 0f, 0f, 1f);

        AssertColor(
            ColorF.SourceOver(top, bottom),
            top.AlphaBlend(bottom));
    }

    #endregion

    #region Basic color operations

    [Fact]
    public void Invert_InvertsRgbAndPreservesAlpha()
    {
        var color = ColorF.FromArgb(
            0.25f, 0.2f, 0.4f, 0.6f);

        var result = color.Invert();

        AssertColor(
            ColorF.FromArgb(
                0.25f, 0.8f, 0.6f, 0.4f),
            result);
    }

    [Fact]
    public void Invert_Twice_ReturnsOriginalColor()
    {
        var color = ColorF.FromArgb(
            0.5f, 0.2f, 0.4f, 0.6f);

        AssertColor(color, color.Invert().Invert());
    }

    [Fact]
    public void Grayscale_ReturnsEqualRgbComponents()
    {
        var color = ColorF.FromArgb(
            1f, 0.2f, 0.4f, 0.6f);

        var result = color.Grayscale();

        Assert.Equal(result.Red, result.Green);
        Assert.Equal(result.Green, result.Blue);
    }

    [Fact]
    public void LumaGrayscale_UsesRec601Weights()
    {
        var color = ColorF.FromArgb(1f, 1f, 0f, 0f);

        var result = color.LumaGrayscale();

        Assert.InRange(
            Math.Abs(result.Red - ColorF.LumaRed),
            0, Tolerance);

        Assert.Equal(result.Red, result.Green);
        Assert.Equal(result.Green, result.Blue);
    }

    #endregion

    #region Blending

    [Fact]
    public void Multiply_ReturnsComponentProducts()
    {
        var top = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        AssertColor(
            ColorF.FromArgb(1f, 0.1f, 0.2f, 0.3f),
            top.Multiply(bottom));
    }

    [Fact]
    public void ScreenBlend_ReturnsScreenedComponents()
    {
        var top = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        AssertColor(
            ColorF.FromArgb(1f, 0.75f, 0.75f, 0.75f),
            top.ScreenBlend(bottom));
    }

    [Fact]
    public void Difference_ReturnsAbsoluteComponentDifferences()
    {
        var top = ColorF.FromArgb(1f, 0.2f, 0.8f, 0.4f);
        var bottom = ColorF.FromArgb(1f, 0.8f, 0.2f, 0.6f);

        AssertColor(
            ColorF.FromArgb(1f, 0.6f, 0.6f, 0.2f),
            top.Difference(bottom));
    }

    [Fact]
    public void Darken_ReturnsMinimumComponents()
    {
        var top = ColorF.FromArgb(1f, 0.2f, 0.8f, 0.4f);
        var bottom = ColorF.FromArgb(1f, 0.8f, 0.2f, 0.6f);

        AssertColor(
            ColorF.FromArgb(1f, 0.2f, 0.2f, 0.4f),
            top.Darken(bottom));
    }

    [Fact]
    public void Lighten_ReturnsMaximumComponents()
    {
        var top = ColorF.FromArgb(1f, 0.2f, 0.8f, 0.4f);
        var bottom = ColorF.FromArgb(1f, 0.8f, 0.2f, 0.6f);

        AssertColor(
            ColorF.FromArgb(1f, 0.8f, 0.8f, 0.6f),
            top.Lighten(bottom));
    }

    [Fact]
    public void LinearDodge_ClampsAtOne()
    {
        var top = ColorF.FromArgb(1f, 0.8f, 0.8f, 0.8f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        AssertColor(
            ColorF.FromArgb(1f, 1f, 1f, 1f),
            top.LinearDodge(bottom));
    }

    [Fact]
    public void LinearBurn_ClampsAtZero()
    {
        var top = ColorF.FromArgb(1f, 0.2f, 0.2f, 0.2f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        AssertColor(
            ColorF.FromArgb(1f, 0f, 0f, 0f),
            top.LinearBurn(bottom));
    }

    [Fact]
    public void OperatorMultiply_UsesMultiplyBlend()
    {
        var left = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var right = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        AssertColor(
            left.Multiply(right),
            left * right);
    }

    [Fact]
    public void BlendWith_UnknownMode_ReturnsEmpty()
    {
        var color = ColorF.FromArgb(1f, 1f, 0f, 0f);

        AssertColor(
            ColorF.Empty,
            color.BlendWith(ColorF.Empty, (BlendMode)(-1)));
    }

    #endregion

    #region Equality

    [Fact]
    public void Equality_IdenticalColors_ReturnsTrue()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.True(first == second);
        Assert.False(first != second);
    }

    [Fact]
    public void Equality_DifferentColors_ReturnsFalse()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.7f);

        Assert.False(first == second);
        Assert.True(first != second);
    }

    [Fact]
    public void EqualsWithTolerance_ColorsWithinTolerance_ReturnsTrue()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(
            1f, 0.2f + 0.00000001f, 0.4f, 0.6f);

        Assert.True(first.EqualsWithTolerance(second));
    }

    [Fact]
    public void Equals_NonColorObject_ReturnsFalse()
    {
        var color = ColorF.Empty;

        Assert.False(color.Equals(new object()));
        Assert.False(color.Equals(null));
    }

    #endregion

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(1f / 6f, 1f / 6f)]
    [InlineData(2f / 6f, 2f / 6f)]
    [InlineData(3f / 6f, 3f / 6f)]
    [InlineData(4f / 6f, 4f / 6f)]
    [InlineData(5f / 6f, 5f / 6f)]
    [InlineData(1f, 0f)]
    public void FromHcy_HueSectorBoundaries_ReturnsExpectedHue(
    float inputHue,
    float expectedHue)
    {
        var color = ColorF.FromHcy(0.5f, inputHue, 0.6f, 0.5f);

        Assert.InRange(MathF.Abs(color.Hue - expectedHue), 0f, 0.00001f);
        Assert.InRange(MathF.Abs(color.Chroma - 0.6f), 0f, 0.00001f);
        Assert.InRange(MathF.Abs(color.Luma - 0.5f), 0f, 0.00001f);
        Assert.Equal(0.5f, color.Alpha);
    }

    [Fact]
    public void SourceOver_TransparentBottom_ReturnsTopColorWithTopAlpha()
    {
        var top = ColorF.FromArgb(0.5f, 1f, 0f, 0f);
        var bottom = ColorF.Empty;

        var result = ColorF.SourceOver(top, bottom);

        AssertColor(
            ColorF.FromArgb(0.5f, 1f, 0f, 0f),
            result);
    }

    [Fact]
    public void SourceOver_SemiTransparentColors_CompositesCorrectly()
    {
        var top = ColorF.FromArgb(0.5f, 1f, 0f, 0f);
        var bottom = ColorF.FromArgb(0.5f, 0f, 0f, 1f);

        var result = ColorF.SourceOver(top, bottom);

        AssertColor(
            ColorF.FromArgb(0.75f, 2f / 3f, 0f, 1f / 3f),
            result);
    }

    [Fact]
    public void SourceOver_OpaqueBottom_ProducesOpaqueResult()
    {
        var top = ColorF.FromArgb(0.5f, 1f, 0f, 0f);
        var bottom = ColorF.FromArgb(1f, 0f, 0f, 1f);

        var result = ColorF.SourceOver(top, bottom);

        AssertColor(
            ColorF.FromArgb(1f, 0.5f, 0f, 0.5f),
            result);
    }

    [Fact]
    public void Divide_ZeroTopComponent_ReturnsOne()
    {
        var top = ColorF.FromArgb(1f, 0f, 0.5f, 1f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        var result = top.Divide(bottom);

        AssertColor(
            ColorF.FromArgb(1f, 1f, 1f, 0.5f),
            result);
    }

    [Fact]
    public void ColorDodge_FullTopComponent_ReturnsOne()
    {
        var top = ColorF.FromArgb(1f, 1f, 0f, 0.5f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        var result = top.ColorDodge(bottom);

        AssertColor(
            ColorF.FromArgb(1f, 1f, 0.5f, 1f),
            result);
    }

    [Fact]
    public void ColorBurn_ZeroTopComponent_ReturnsZero()
    {
        var top = ColorF.FromArgb(1f, 0f, 0.5f, 1f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        var result = top.ColorBurn(bottom);

        AssertColor(
            ColorF.FromArgb(1f, 0f, 0f, 0.5f),
            result);
    }

    [Fact]
    public void VividLight_ExtremeTopComponents_ReturnsClampedValues()
    {
        var top = ColorF.FromArgb(1f, 0f, 0.5f, 1f);
        var bottom = ColorF.FromArgb(1f, 0.5f, 0.5f, 0.5f);

        var result = top.VividLightBlend(bottom);

        AssertColor(
            ColorF.FromArgb(1f, 0f, 0f, 1f),
            result);
    }

    [Theory]
    [InlineData(0f, 0f, 0f)]
    [InlineData(0f, 0f, 1f)]
    [InlineData(0f, 1f, 0f)]
    [InlineData(0f, 1f, 1f)]
    [InlineData(1f, 0f, 0f)]
    [InlineData(1f, 0f, 1f)]
    [InlineData(1f, 1f, 0f)]
    [InlineData(1f, 1f, 1f)]
    public void BlendWith_ExtremeComponents_ReturnsValidColor(
    float red,
    float green,
    float blue)
    {
        var top = ColorF.FromArgb(1f, red, green, blue);
        var bottom = ColorF.FromArgb(1f, blue, red, green);

        foreach (BlendMode mode in Enum.GetValues(typeof(BlendMode)))
        {
            var result = top.BlendWith(bottom, mode);

            Assert.True(Single.IsFinite(result.Alpha));
            Assert.True(Single.IsFinite(result.Red));
            Assert.True(Single.IsFinite(result.Green));
            Assert.True(Single.IsFinite(result.Blue));

            Assert.InRange(result.Alpha, 0f, 1f);
            Assert.InRange(result.Red, 0f, 1f);
            Assert.InRange(result.Green, 0f, 1f);
            Assert.InRange(result.Blue, 0f, 1f);
        }
    }

    [Fact]
    public void EqualsWithTolerance_IdenticalColors_ReturnsTrue()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.True(first.EqualsWithTolerance(second));
    }

    [Fact]
    public void EqualsWithTolerance_SmallDifference_ReturnsTrue()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.20000005f, 0.4f, 0.6f);

        Assert.True(first.EqualsWithTolerance(second));
    }

    [Fact]
    public void EqualsWithTolerance_DifferenceExceedingTolerance_ReturnsFalse()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.200001f, 0.4f, 0.6f);

        Assert.False(first.EqualsWithTolerance(second));
    }

    [Fact]
    public void EqualsWithTolerance_AlphaDifference_IsConsidered()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(0.5f, 0.2f, 0.4f, 0.6f);

        Assert.False(first.EqualsWithTolerance(second));
    }

    [Fact]
    public void EqualsWithTolerance_DifferenceInEachComponent_IsConsidered()
    {
        var original = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        var alpha = ColorF.FromArgb(0.9f, 0.2f, 0.4f, 0.6f);
        var red = ColorF.FromArgb(1f, 0.1f, 0.4f, 0.6f);
        var green = ColorF.FromArgb(1f, 0.2f, 0.3f, 0.6f);
        var blue = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.5f);

        Assert.False(original.EqualsWithTolerance(alpha));
        Assert.False(original.EqualsWithTolerance(red));
        Assert.False(original.EqualsWithTolerance(green));
        Assert.False(original.EqualsWithTolerance(blue));
    }

    [Fact]
    public void Equals_SameComponents_ReturnsTrue()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.True(first.Equals(second));
    }

    [Fact]
    public void Equals_DifferentAlpha_ReturnsFalse()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(0.5f, 0.2f, 0.4f, 0.6f);

        Assert.False(first.Equals(second));
    }

    [Theory]
    [InlineData(0.1f, 0.4f, 0.6f)]
    [InlineData(0.2f, 0.3f, 0.6f)]
    [InlineData(0.2f, 0.4f, 0.5f)]
    public void Equals_DifferentRgbComponent_ReturnsFalse(
        float red,
        float green,
        float blue)
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, red, green, blue);

        Assert.False(first.Equals(second));
    }

    [Fact]
    public void Equals_ObjectWithSameColor_ReturnsTrue()
    {
        object first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        object second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.True(first.Equals(second));
    }

    [Fact]
    public void Equals_ObjectOfDifferentType_ReturnsFalse()
    {
        object color = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.False(color.Equals("not a color"));
    }

    [Fact]
    public void Equals_NullObject_ReturnsFalse()
    {
        object color = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.False(color.Equals(null));
    }

    [Fact]
    public void EqualityOperators_SameColors_ReturnExpectedResults()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.True(first == second);
        Assert.False(first != second);
    }

    [Fact]
    public void EqualityOperators_DifferentColors_ReturnExpectedResults()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.7f);

        Assert.False(first == second);
        Assert.True(first != second);
    }

    [Fact]
    public void GetHashCode_EqualColors_ReturnsSameHashCode()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void HashSet_EqualColors_ContainsOnlyOneEntry()
    {
        var first = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);
        var second = ColorF.FromArgb(1f, 0.2f, 0.4f, 0.6f);

        var colors = new HashSet<ColorF> { first, second };

        Assert.Single(colors);
    }
}
