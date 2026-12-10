namespace Maseya.Snes;

using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;

using Debug = System.Diagnostics.Debug;

using static MathHelper;

/// <summary>
/// Represents a color in ARGB (alpha, red, green, blue) space.
/// </summary>
/// <remarks>
/// The primary purpose of this structure over the standard and well-made
/// <see cref="Color"/> structure is the ability to blend colors using different
/// blending techniques, increased precision on color components, color math,
/// and instantiation from other color spaces.
/// <para/>
/// See <see cref="BlendMode"/> for a comprehensive description of each blend
/// mode, or the respective method defined in this structure.
/// <para/>
/// This structure ranges each color component from 0 to 1 inclusive as a
/// <see cref="Single"/> value.
/// <para/>
/// Many blending options are simply color math operations. Their
/// implementations have accompanying overloaded operators.
/// <para/>
/// Beyond the standard alpha, red, green, and blue components, values for the
/// intensity of cyan, magenta, and yellow, as well as the color's lightness,
/// hue, saturation, chroma, and luma are also provided. Static methods are
/// provided to initialize a color given a fully-descriptive set of this
/// information as well.
/// <para/>
/// Most of the ideas implemented in this structure were obtained from
/// <see href="https://en.wikipedia.org/wiki/RGB_color_space"> Wikipedia's
/// article on the RGB color space</see>.
/// </remarks>
/// <seealso cref="Color"/>
/// <seealso cref="BlendMode"/>
/// <threadsafety static="true" instance="false"/>
public struct ColorF : IEquatable<ColorF>
{
    /// <summary>
    /// Represents a <see cref="ColorF"/> that has its <see cref="Alpha"/>,
    /// <see cref="Red"/>, <see cref="Green"/>, and <see cref="Blue"/>
    /// components all set to zero.
    /// </summary>
    public static readonly ColorF Empty = new();

    /// <summary>
    /// Represents a <see cref="ColorF"/> whose RGB components are equal and
    /// sum to unity.
    /// </summary>
    private static readonly ColorF BalancedWeight = FromArgb(0, 1 / 3f, 1 / 3f, 1 / 3f);

    /// <summary>
    /// Represents a <see cref="Color"/> whose RGB components are luma scaled
    /// and sum to unity.
    /// </summary>
    private static readonly ColorF LumaWeight =
        FromArgb(0, LumaRed, LumaGreen, LumaBlue);

    public const float LumaRed = 0.299f;
    public const float LumaGreen = 0.587f;
    public const float LumaBlue = 0.114f;

    /// <summary>
    /// The number of channels that specifies a <see cref="ColorF"/> value.
    /// This field is constant.
    /// </summary>
    private const int NumberOfChannels = 4;
    /// <summary>
    /// The number of channels, excluding the <see cref="Alpha"/> component.
    /// </summary>
    private const int NumberOfColorChannels = NumberOfChannels - 1;

    /// <summary>
    /// The index of the <see cref="Alpha"/> component in <see cref="this[Int32]"/>.
    /// This field is constant.
    /// </summary>
    private const int AlphaIndex = 3;
    /// <summary>
    /// The index of the <see cref="Red"/> component in <see cref="this[Int32]"/>.
    /// This field is constant.
    /// </summary>
    private const int RedIndex = 2;
    /// <summary>
    /// The index of the <see cref="Green"/> component in <see cref="this[Int32]"/>.
    /// This field is constant.
    /// </summary>
    private const int GreenIndex = 1;
    /// <summary>
    /// The index of the <see cref="Blue"/> component in <see cref="this[Int32]"/>.
    /// This field is constant.
    /// </summary>
    private const int BlueIndex = 0;

    /// <summary>
    /// The minimum allowable difference between two values to consider a
    /// component comparison of two <see cref="ColorF"/> channels as equal.
    /// </summary>
    private const float Tolerance = 1e-7f;

    /// <summary>
    /// Gets the alpha component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 (fully transparent) to 1 (fully opaque) inclusive.
    /// </summary>
    /// <seealso cref="this[Int32]"/>
    public float Alpha
    {
        get;
        private set;
    }
    /// <summary>
    /// Gets the red component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 to 1 inclusive.
    /// </summary>
    /// <seealso cref="Green"/>
    /// <seealso cref="Blue"/>
    /// <seealso cref="this[Int32]"/>
    public float Red
    {
        get;
        private set;
    }
    /// <summary>
    /// Gets the green component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 to 1 inclusive.
    /// </summary>
    /// <seealso cref="Red"/>
    /// <seealso cref="Blue"/>
    /// <seealso cref="this[Int32]"/>
    public float Green
    {
        get;
        private set;
    }
    /// <summary>
    /// Gets the blue component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 to 1 inclusive.
    /// </summary>
    /// <seealso cref="Red"/>
    /// <seealso cref="Green"/>
    /// <seealso cref="this[Int32]"/>
    public float Blue
    {
        get;
        private set;
    }

    /// <summary>
    /// Gets or sets the component of this <see cref="ColorF"/> structure at the specified
    /// index. The range of each component is 0 to 1 inclusive.
    /// </summary>
    /// <param name="index">
    /// One of <see cref="AlphaIndex"/>, <see cref="RedIndex"/>,
    /// <see cref="GreenIndex"/>, or <see cref="BlueIndex"/>.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="index"/> is not one of <see cref="AlphaIndex"/>, <see cref="RedIndex"/>,
    /// <see cref="GreenIndex"/>, or <see cref="BlueIndex"/>.
    /// </exception>
    /// <seealso cref="Alpha"/>
    /// <seealso cref="Red"/>
    /// <seealso cref="Green"/>
    /// <seealso cref="Blue"/>
    private float this[int index]
    {
        readonly get
        {
            switch (index)
            {
            case AlphaIndex:
                return Alpha;
            case RedIndex:
                return Red;
            case GreenIndex:
                return Green;
            case BlueIndex:
                return Blue;
            default:
                Debug.Assert(false);
                return 0;
            }
        }
        set
        {
            switch (index)
            {
            case AlphaIndex:
                Alpha = value;
                return;
            case RedIndex:
                Red = value;
                return;
            case GreenIndex:
                Green = value;
                return;
            case BlueIndex:
                Blue = value;
                return;
            default:
                Debug.Assert(false);
                return;
            }
        }
    }

    /// <summary>
    /// Gets the cyan component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 to 1 inclusive.
    /// </summary>
    /// <seealso cref="Magenta"/>
    /// <seealso cref="Yellow"/>
    public readonly float Cyan
    {
        get
        {
            return 1 - Red;
        }
    }
    /// <summary>
    /// Gets the magenta component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 to 1 inclusive.
    /// </summary>
    /// <seealso cref="Cyan"/>
    /// <seealso cref="Yellow"/>
    public readonly float Magenta
    {
        get
        {
            return 1 - Green;
        }
    }
    /// <summary>
    /// Gets the yellow component of this <see cref="ColorF"/> structure. The range of this
    /// component is 0 to 1 inclusive.
    /// </summary>
    /// <seealso cref="Cyan"/>
    /// <seealso cref="Magenta"/>
    public readonly float Yellow
    {
        get
        {
            return 1 - Blue;
        }
    }

    /// <summary>
    /// Gets the maximum of <see cref="Red"/>, <see cref="Green"/>, or <see cref="Blue"/>
    /// of this <see cref="ColorF"/> structure.
    /// </summary>
    /// <seealso cref="Min"/>
    public readonly float Max
    {
        get
        {
            return Max(Red, Green, Blue);
        }
    }
    /// <summary>
    /// Gets the minimum of <see cref="Red"/>, <see cref="Green"/>, or <see cref="Blue"/>
    /// of this <see cref="ColorF"/> structure.
    /// </summary>
    /// <seealso cref="Max"/>
    public readonly float Min
    {
        get
        {
            return Min(Red, Green, Blue);
        }
    }

    public readonly float Delta
    {
        get
        {
            return Max - Min;
        }
    }

    /// <summary>
    /// Gets the hue of this <see cref="ColorF"/> structure.
    /// Valid values range from 0 inclusive to 1 exclusive.
    /// </summary>
    /// <remarks>
    /// The range of the hue is designed as a color wheel. See <see cref="HueDegrees"/>
    /// for common values.
    /// <para/>
    /// If <see cref="Chroma"/> is zero, then <see cref="Hue"/> is undefined. An undefined
    /// hue is given the value <c>0</c> for simplicity.
    /// </remarks>
    /// <seealso cref="HueDegrees"/>
    /// <seealso cref="Chroma"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public readonly float Hue
    {
        get
        {
            var chroma = Chroma;
            if (MathHelper.EqualsWithTolerance(chroma, 0, Tolerance))
            {
                return 0f;
            }

            var max = Max;
            var hue = max == Red
                ? (((Green - Blue) / chroma) + 6) % 6
                : max == Green
                ? ((Blue - Red) / chroma) + 2
                : ((Red - Green) / chroma) + 4;
            return hue / 6;
        }
    }
    /// <summary>
    /// Gets <see cref="Hue"/> scaled from 0 to 360.
    /// </summary>
    /// <remarks>
    /// The range of the hue is designed as a color wheel. Common values are given below:
    /// <para/>
    /// <list type="table">
    /// <listheader>
    /// <term>Color</term>
    /// <term>Hue</term>
    /// </listheader>
    /// <item>
    /// <description>Red</description>
    /// <description>0</description>
    /// </item>
    /// <item>
    /// <description>Yellow</description>
    /// <description>60</description>
    /// </item>
    /// <item>
    /// <description>Green</description>
    /// <description>120</description>
    /// </item>
    /// <item>
    /// <description>Cyan</description>
    /// <description>180</description>
    /// </item>
    /// <item>
    /// <description>Blue</description>
    /// <description>240</description>
    /// </item>
    /// <item>
    /// <description>Magenta</description>
    /// <description>300</description>
    /// </item>
    /// </list>
    /// </remarks>
    /// <seealso cref="Hue"/>
    /// <seealso cref="Chroma"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public readonly float HueDegrees
    {
        get
        {
            return 360 * Hue;
        }
    }
    /// <summary>
    /// Gets the saturation of this <see cref="ColorF"/> structure.
    /// Valid values range from 0 to 1 inclusive.
    /// </summary>
    /// <remarks>
    /// If <see cref="Chroma"/> is zero, then <see cref="Saturation"/> is undefined. An undefined
    /// saturation is given the value <c>0</c> for simplicity.</remarks>
    /// <seealso cref="Chroma"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public readonly float Saturation
    {
        get
        {
            return !MathHelper.EqualsWithTolerance(Chroma, 0, Tolerance)
                ? Chroma / (1 - Math.Abs((2 * Lightness) - 1))
                : 0;
        }
    }
    /// <summary>
    /// Gets the lightness of this <see cref="ColorF"/> structure.
    /// </summary>
    /// <remarks>
    /// The lightness of a color is defined as the average of <see cref="Max"/> and <see cref="Min"/>.
    /// </remarks>
    /// <seealso cref="Max"/>
    /// <seealso cref="Min"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public readonly float Lightness
    {
        get
        {
            return (Max + Min) / 2;
        }
    }
    /// <summary>
    /// Gets the luma of this <see cref="ColorF"/> structure.
    /// </summary>
    /// <remarks>
    /// Luma is defined as the gamma-corrected, weighted sum of the red, green, and blue components
    /// of a color.
    /// </remarks>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    /// <seealso href="https://en.wikipedia.org/wiki/Luma_(video)">
    /// Wikipedia article of Luma
    /// </seealso>
    public readonly float Luma
    {
        get
        {
            return (LumaRed * Red) + (LumaGreen * Green) + (LumaBlue * Blue);
        }
    }
    /// <summary>
    /// Gets the chroma of this <see cref="ColorF"/> structure.
    /// </summary>
    /// <remarks>
    /// The chroma of a <see cref="ColorF"/> is defined as the difference between <see cref="Max"/> and
    /// <see cref="Min"/>.
    /// </remarks>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public readonly float Chroma
    {
        get
        {
            return Max - Min;
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ColorF"/> struct.
    /// </summary>
    /// <param name="alpha">
    /// The alpha component of this <see cref="ColorF"/>.
    /// </param>
    /// <param name="red">
    /// The red component of this <see cref="ColorF"/>.
    /// </param>
    /// <param name="green">
    /// The green component of this <see cref="ColorF"/>.
    /// </param>
    /// <param name="blue">
    /// The blue component of this <see cref="ColorF"/>.
    /// </param>
    /// <exception cref="ArgumentException">
    /// One of the given components has value <see cref="Single.NaN"/>.
    /// </exception>
    /// <remarks>
    /// If any of the given components are outside of the inclusive range 0 to 1, then the
    /// component is set to the nearest value in that range.
    /// <para/>
    /// None of the components can be <see cref="Single.NaN"/> because it is not within the
    /// range 0 to 1, and its proximity to the range cannot be calculated using the standard
    /// distance metric.
    /// </remarks>
    internal ColorF(float alpha, float red, float green, float blue)
    {
        Debug.Assert(!Single.IsNaN(alpha));
        Debug.Assert(!Single.IsNaN(red));
        Debug.Assert(!Single.IsNaN(green));
        Debug.Assert(!Single.IsNaN(blue));

        Alpha = alpha;
        Red = red;
        Green = green;
        Blue = blue;
    }

    public readonly ColorF BlendWith(ColorF bottom, BlendMode blendMode)
    {
        return blendMode switch
        {
            BlendMode.Alpha => AlphaBlend(bottom),
            BlendMode.Multiply => Multiply(bottom),
            BlendMode.Divide => Divide(bottom),
            BlendMode.Screen => ScreenBlend(bottom),
            BlendMode.Overlay => Overlay(bottom),
            BlendMode.HardLight => HardLightBlend(bottom),
            BlendMode.SoftLight => SoftLightBlend(bottom),
            BlendMode.ColorDodge => ColorDodge(bottom),
            BlendMode.LinearDodge => LinearDodge(bottom),
            BlendMode.ColorBurn => ColorBurn(bottom),
            BlendMode.LinearBurn => LinearBurn(bottom),
            BlendMode.Difference => Difference(bottom),
            BlendMode.Darken => Darken(bottom),
            BlendMode.Lighten => Lighten(bottom),
            BlendMode.VividLight => VividLightBlend(bottom),
            BlendMode.LinearLight => LinearLightBlend(bottom),
            BlendMode.DarkerColor => DarkerColorBlend(bottom),
            BlendMode.LighterColor => LighterColorBlend(bottom),
            BlendMode.Hue => HueBlend(bottom),
            BlendMode.Saturation => ChromaBlend(bottom),
            BlendMode.Luminosity => LumaBlend(bottom),
            BlendMode.Grayscale => Grayscale(),
            _ => Empty,
        };
    }

    /// <summary>
    /// Alpha blends this <see cref="ColorF"/> over another <see cref="ColorF"/>.
    /// </summary>
    /// <param name="bottom">
    /// The <see cref="ColorF"/> structure that acts as the bottom layer to blend over.
    /// </param>
    /// <returns>
    /// A <see cref="ColorF"/> that blends this color over <paramref name="bottom"/>.
    /// </returns>
    public readonly ColorF AlphaBlend(ColorF bottom)
    {
        return SourceOver(this, bottom);
    }

    public readonly ColorF Grayscale()
    {
        return Grayscale(BalancedWeight);
    }

    public readonly ColorF LumaGrayscale()
    {
        return Grayscale(LumaWeight);
    }

    public readonly ColorF Grayscale(ColorF bottom)
    {
        var product = (Red * bottom.Red) + (Green * bottom.Green) + (Blue * bottom.Blue);
        var color = new ColorF(Alpha, product, product, product);
        return SourceOver(color, bottom);
    }

    public readonly ColorF Multiply(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = this[i] * bottom[i];
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF Divide(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = this[i] != 0
                ? Math.Min(bottom[i] / this[i], 1)
                : 1;
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF ScreenBlend(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = Lerp(bottom[i], 1, this[i]);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF Overlay(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = bottom[i] < 0.5f
                ? 2 * bottom[i] * this[i]
                : Lerp((2 * bottom[i]) - 1, 1, this[i]);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF HardLightBlend(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = bottom[i] < 0.5f
                ? 2 * bottom[i] * this[i]
                : Lerp((2 * bottom[i]) - 1, 1, this[i]);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF SoftLightBlend(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            if (bottom[i] < 0.5f)
            {
                color[i] = Lerp(
                    bottom[i] * bottom[i],
                    bottom[i] * (2 - bottom[i]),
                    this[i]);
            }
            else
            {
                var sqrtBottom = (float)Math.Sqrt(bottom[i]);
                color[i] = Lerp(
                    (2 * bottom[i]) - sqrtBottom,
                    sqrtBottom,
                    this[i]);
            }
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF ColorDodge(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = this[i] < 1
                ? Math.Min(bottom[i] / (1 - this[i]), 1)
                : 1;
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF LinearDodge(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = Math.Min(this[i] + bottom[i], 1);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF ColorBurn(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = this[i] > 0
                ? Math.Max(1 - ((1 - bottom[i]) / this[i]), 0)
                : 0;
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF LinearBurn(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = Math.Max(this[i] + bottom[i] - 1, 0);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF Difference(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = this[i] > bottom[i]
                ? this[i] - bottom[i]
                : bottom[i] - this[i];
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF Darken(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = Math.Min(this[i], bottom[i]);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF Lighten(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = Math.Max(this[i], bottom[i]);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF VividLightBlend(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = this[i] > 0.5f
                ? this[i] < 1
                    ? Math.Min(bottom[i] / (1 - this[i]), 1)
                    : 1
                : this[i] > 0
                    ? Math.Max(1 - ((1 - bottom[i]) / this[i]), 0)
                    : 0;
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF LinearLightBlend(ColorF bottom)
    {
        var color = Empty;
        color.Alpha = Alpha;
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            color[i] = Clamp((2 * this[i]) + bottom[i] - 1, 0, 1);
        }

        return SourceOver(color, bottom);
    }

    public readonly ColorF DarkerColorBlend(ColorF bottom)
    {
        return Luma < bottom.Luma ? this : bottom;
    }

    public readonly ColorF LighterColorBlend(ColorF bottom)
    {
        return Luma > bottom.Luma ? this : bottom;
    }

    public readonly ColorF HueBlend(ColorF bottom)
    {
        var color = FromHcy(Alpha, Hue, bottom.Chroma, bottom.Luma);
        return SourceOver(color, bottom);
    }

    public readonly ColorF ChromaBlend(ColorF bottom)
    {
        var color = FromHcy(Alpha, bottom.Hue, Chroma, bottom.Luma);
        return SourceOver(color, bottom);
    }

    public readonly ColorF LumaBlend(ColorF bottom)
    {
        var color = FromHcy(Alpha, bottom.Hue, bottom.Chroma, Luma);
        return SourceOver(color, bottom);
    }

    /// <summary>
    /// Inverts the red, green, and blue color components.
    /// </summary>
    /// <returns>
    /// A <see cref="ColorF"/> structure with the same alpha component as this <see cref="ColorF"/>,
    /// but with inverted red, green, and blue values.
    /// </returns>
    public readonly ColorF Invert()
    {
        return new ColorF(Alpha, 1 - Red, 1 - Green, 1 - Blue);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (red, green,
    /// and blue). The alpha value is implicitly 1 (fully opaque).
    /// </summary>
    /// <param name="red">
    /// The red component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="green">
    /// The green component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="blue">
    /// The blue component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <returns>
    /// A <see cref="ColorF"/> that describes the specified components.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// One of the given components has value <see cref="Single.NaN"/>.
    /// </exception>
    /// <remarks>
    /// If any of the given components are outside of the inclusive range 0 to 1, then the
    /// component is set to the nearest value in that range.
    /// <para/>
    /// None of the components can be <see cref="Single.NaN"/> because it is not within the
    /// range 0 to 1, and its proximity to the range cannot be calculated using the standard
    /// distance metric.
    /// </remarks>
    /// <overloads>
    /// Initializes a new instance of the <see cref="ColorF"/> structure.
    /// </overloads>
    public static ColorF FromArgb(float red, float green, float blue)
    {
        return FromArgb(1, red, green, blue);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified <see cref="ColorF"/> and a
    /// new alpha value
    /// </summary>
    /// <param name="alpha">
    /// The alpha component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="color">
    /// The base <see cref="ColorF"/> value.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    public static ColorF FromArgb(float alpha, ColorF color)
    {
        return FromArgb(alpha, color.Red, color.Green, color.Blue);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (alpha, red, green,
    /// and blue)
    /// </summary>
    /// <param name="alpha">
    /// The alpha component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="red">
    /// The red component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="green">
    /// The green component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="blue">
    /// The blue component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    public static ColorF FromArgb(float alpha, float red, float green, float blue)
    {
        if (Single.IsNaN(alpha))
        {
            throw new NaNArgumentException(nameof(alpha));
        }

        if (Single.IsNaN(red))
        {
            throw new NaNArgumentException(nameof(red));
        }

        if (Single.IsNaN(green))
        {
            throw new NaNArgumentException(nameof(green));
        }

        if (Single.IsNaN(blue))
        {
            throw new NaNArgumentException(nameof(blue));
        }

        alpha = ClampWithTolerance(alpha, 0, 1, Tolerance);
        red = ClampWithTolerance(red, 0, 1, Tolerance);
        green = ClampWithTolerance(green, 0, 1, Tolerance);
        blue = ClampWithTolerance(blue, 0, 1, Tolerance);

        return new ColorF(alpha, red, green, blue);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (cyan, magenta,
    /// and yellow). The alpha value is implicitly 1 (fully opaque).
    /// </summary>
    /// <param name="cyan">
    /// The cyan component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="magenta">
    /// The magenta component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="yellow">
    /// The yellow component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    /// <overloads>
    /// Initializes a new instance of the <see cref="ColorF"/> structure.
    /// </overloads>
    public static ColorF FromCmy(float cyan, float magenta, float yellow)
    {
        return FromCmy(1, cyan, magenta, yellow);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (alpha, cyan, magenta,
    /// and yellow).
    /// </summary>
    /// <param name="alpha">
    /// The alpha component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="cyan">
    /// The cyan component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="magenta">
    /// The magenta component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="yellow">
    /// The yellow component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    public static ColorF FromCmy(float alpha, float cyan, float magenta, float yellow)
    {
        if (Single.IsNaN(alpha))
        {
            throw new NaNArgumentException(nameof(alpha));
        }

        if (Single.IsNaN(cyan))
        {
            throw new NaNArgumentException(nameof(cyan));
        }

        if (Single.IsNaN(magenta))
        {
            throw new NaNArgumentException(nameof(magenta));
        }

        if (Single.IsNaN(yellow))
        {
            throw new NaNArgumentException(nameof(yellow));
        }

        alpha = ClampWithTolerance(alpha, 0, 1, Tolerance);
        cyan = ClampWithTolerance(cyan, 0, 1, Tolerance);
        magenta = ClampWithTolerance(magenta, 0, 1, Tolerance);
        yellow = ClampWithTolerance(yellow, 0, 1, Tolerance);

        var red = 1 - cyan;
        var green = 1 - magenta;
        var blue = 1 - yellow;

        return new ColorF(alpha, red, green, blue);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (cyan, magenta,
    /// yellow, and black). The alpha value is implicitly 1 (fully opaque).
    /// </summary>
    /// <param name="cyan">
    /// The cyan component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="magenta">
    /// The magenta component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="yellow">
    /// The yellow component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="black">
    /// The yellow component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    /// <overloads>
    /// Initializes a new instance of the <see cref="ColorF"/> structure.
    /// </overloads>
    public static ColorF FromCmyk(float cyan, float magenta, float yellow, float black)
    {
        return FromCmyk(1, cyan, magenta, yellow, black);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (alpha, cyan, magenta,
    /// yellow, and black).
    /// </summary>
    /// <param name="alpha">
    /// The alpha component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="cyan">
    /// The cyan component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="magenta">
    /// The magenta component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="yellow">
    /// The yellow component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="black">
    /// The yellow component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    public static ColorF FromCmyk(float alpha, float cyan, float magenta, float yellow, float black)
    {
        if (Single.IsNaN(alpha))
        {
            throw new NaNArgumentException(nameof(alpha));
        }

        if (Single.IsNaN(cyan))
        {
            throw new NaNArgumentException(nameof(cyan));
        }

        if (Single.IsNaN(magenta))
        {
            throw new NaNArgumentException(nameof(magenta));
        }

        if (Single.IsNaN(yellow))
        {
            throw new NaNArgumentException(nameof(yellow));
        }

        if (Single.IsNaN(black))
        {
            throw new NaNArgumentException(nameof(black));
        }

        alpha = ClampWithTolerance(alpha, 0, 1, Tolerance);
        cyan = ClampWithTolerance(cyan, 0, 1, Tolerance);
        magenta = ClampWithTolerance(magenta, 0, 1, Tolerance);
        yellow = ClampWithTolerance(yellow, 0, 1, Tolerance);
        black = ClampWithTolerance(black, 0, 1, Tolerance);

        var white = 1 - black;
        var red = white * (1 - cyan);
        var green = white * (1 - magenta);
        var blue = white * (1 - yellow);

        return new ColorF(alpha, red, green, blue);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (hue, chroma,
    /// and luma). The alpha value is implicitly 1 (fully opaque).
    /// </summary>
    /// <param name="hue">
    /// The hue component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="chroma">
    /// The chroma component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="luma">
    /// The luma component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    /// <overloads>
    /// Initializes a new instance of the <see cref="ColorF"/> structure.
    /// </overloads>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public static ColorF FromHcy(float hue, float chroma, float luma)
    {
        return FromHcy(1, hue, chroma, luma);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (alpha, hue, chroma,
    /// and luma).
    /// </summary>
    /// <param name="alpha">
    /// The alpha component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="hue">
    /// The hue component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="chroma">
    /// The chroma component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="luma">
    /// The luma component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public static ColorF FromHcy(float alpha, float hue, float chroma, float luma)
    {
        if (Single.IsNaN(alpha))
        {
            throw new NaNArgumentException(nameof(alpha));
        }

        if (Single.IsNaN(hue))
        {
            throw new NaNArgumentException(nameof(hue));
        }

        if (Single.IsNaN(chroma))
        {
            throw new NaNArgumentException(nameof(chroma));
        }

        if (Single.IsNaN(luma))
        {
            throw new NaNArgumentException(nameof(luma));
        }

        alpha = ClampWithTolerance(alpha, 0, 1, Tolerance);
        hue = ClampWithTolerance(hue, 0, 1, Tolerance);
        chroma = ClampWithTolerance(chroma, 0, 1, Tolerance);
        luma = ClampWithTolerance(luma, 0, 1, Tolerance);

        hue *= 6;
        var color = Empty;

        if (chroma > 0)
        {
            if (hue < 1)
            {
                color.Red = chroma;
                color.Green = chroma * hue;
            }
            else if (hue < 2)
            {
                color.Red = chroma * (2 - hue);
                color.Green = chroma;
            }
            else if (hue < 3)
            {
                color.Green = chroma;
                color.Blue = chroma * (hue - 2);
            }
            else if (hue < 4)
            {
                color.Green = chroma * (4 - hue);
                color.Blue = chroma;
            }
            else if (hue < 5)
            {
                color.Red = chroma * (hue - 4);
                color.Blue = chroma;
            }
            else //if (hue >= 5 && hue < 6)
            {
                color.Red = chroma;
                color.Blue = chroma * (6 - hue);
            }
        }

        var match = luma - color.Luma;
        return new ColorF(
            alpha,
            ClampWithTolerance(match + color.Red, 0, 1, Tolerance),
            ClampWithTolerance(match + color.Green, 0, 1, Tolerance),
            ClampWithTolerance(match + color.Blue, 0, 1, Tolerance));
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (hue, saturation,
    /// and lightness). The alpha value is implicitly 1 (fully opaque).
    /// </summary>
    /// <param name="hue">
    /// The hue component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="saturation">
    /// The saturation component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="lightness">
    /// The lightness component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    /// <overloads>
    /// Initializes a new instance of the <see cref="ColorF"/> structure.
    /// </overloads>
    /// <seealso cref="Hue"/>
    /// <seealso cref="Saturation"/>
    /// <seealso cref="Lightness"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public static ColorF FromHsl(float hue, float saturation, float lightness)
    {
        return FromHsl(1, hue, saturation, lightness);
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from the specified color values (alpha, hue, chroma,
    /// and luma).
    /// </summary>
    /// <param name="alpha">
    /// The alpha component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="hue">
    /// The hue component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="saturation">
    /// The saturation component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <param name="lightness">
    /// The lightness component value for the new <see cref="ColorF"/>. Cannot be <see cref="Single.NaN"/>.
    /// </param>
    /// <inheritdoc cref="FromArgb(Single, Single, Single)" select="returns|exception|remarks"/>
    /// <seealso cref="Hue"/>
    /// <seealso cref="Saturation"/>
    /// <seealso cref="Lightness"/>
    /// <seealso href="https://en.wikipedia.org/wiki/HSL_and_HSV">
    /// Wikipedia article on HSL and HSV
    /// </seealso>
    public static ColorF FromHsl(float alpha, float hue, float saturation, float lightness)
    {
        if (Single.IsNaN(alpha))
        {
            throw new NaNArgumentException(nameof(alpha));
        }

        if (Single.IsNaN(hue))
        {
            throw new NaNArgumentException(nameof(hue));
        }

        if (Single.IsNaN(saturation))
        {
            throw new NaNArgumentException(nameof(saturation));
        }

        if (Single.IsNaN(lightness))
        {
            throw new NaNArgumentException(nameof(lightness));
        }

        alpha = ClampWithTolerance(alpha, 0, 1, Tolerance);
        hue = ClampWithTolerance(hue, 0, 1, Tolerance);
        saturation = ClampWithTolerance(saturation, 0, 1, Tolerance);
        lightness = ClampWithTolerance(lightness, 0, 1, Tolerance);

        hue *= 6;
        var chroma = (1 - Math.Abs((2 * lightness) - 1)) * saturation;
        var red = 0f;
        var green = 0f;
        var blue = 0f;

        if (chroma > 0)
        {
            if (hue < 1)
            {
                red = chroma;
                green = chroma * hue;
            }
            else if (hue < 2)
            {
                red = chroma * (2 - hue);
                green = chroma;
            }
            else if (hue < 3)
            {
                green = chroma;
                blue = chroma * (hue - 2);
            }
            else if (hue < 4)
            {
                green = chroma * (4 - hue);
                blue = chroma;
            }
            else if (hue < 5)
            {
                red = chroma * (hue - 4);
                blue = chroma;
            }
            else //if (hue >= 5 && hue < 6)
            {
                red = chroma;
                blue = chroma * (6 - hue);
            }
        }

        var match = lightness - (0.5f * chroma);

        return new ColorF(
            alpha,
            ClampWithTolerance(red + match, 0, 1, Tolerance),
            ClampWithTolerance(green + match, 0, 1, Tolerance),
            ClampWithTolerance(blue + match, 0, 1, Tolerance));
    }

    /// <summary>
    /// Creates a <see cref="ColorF"/> structure from a <see cref="Color"/>.
    /// </summary>
    /// <param name="color">
    /// The <see cref="Color"/> to use.
    /// </param>
    /// <returns>
    /// A <see cref="ColorF"/> structure with color components having matching intensities
    /// as those supplied in <paramref name="color"/>.
    /// </returns>
    /// <remarks>
    /// <see cref="Color"/> structures keep track of named colors and distinguish them from
    /// unnamed colors, even if they have identical color components. This is important
    /// to know when testing for color equality against named colors. The name information is
    /// completely lost in the <see cref="ColorF"/> structure. The <see cref="operator ==(Color, ColorF)"/>
    /// and all equivalent methods account for this already, by converting the <see cref="Color"/>
    /// to its ARGB value only.
    /// </remarks>
    /// <seealso cref="Color"/>
    public static ColorF FromSystemDrawingColor(Color color)
    {
        var scale = 1.0f / Byte.MaxValue;
        var alpha = scale * color.A;
        var red = scale * color.R;
        var green = scale * color.G;
        var blue = scale * color.B;

        return new ColorF(alpha, red, green, blue);
    }

    /// <summary>
    /// Converts a <see cref="ColorF"/> structure to a <see cref="Color"/>.
    /// </summary>
    /// <param name="color">
    /// The <see cref="ColorF"/> to convert.
    /// </param>
    /// <returns>
    /// A <see cref="Color"/> structure with color components having matching intensities
    /// as those supplied in <paramref name="color"/>. The components are rounded to the
    /// nearest integer.
    /// </returns>
    /// <inheritdoc cref="FromSystemDrawingColor(Color)" select="remarks"/>
    /// <seealso cref="Color"/>
    public static Color ToSystemDrawingColor(ColorF color)
    {
        var scale = (float)Byte.MaxValue;
        var alpha = (int)MathF.Round(scale * color.Alpha);
        var red = (int)MathF.Round(scale * color.Red);
        var green = (int)MathF.Round(scale * color.Green);
        var blue = (int)MathF.Round(scale * color.Blue);
        return Color.FromArgb(alpha, red, green, blue);
    }

    public static ColorF SourceOver(ColorF top, ColorF bottom)
    {
        if (MathHelper.EqualsWithTolerance(top.Alpha, 0, Tolerance))
        {
            return bottom;
        }

        if (MathHelper.EqualsWithTolerance(top.Alpha, 1, Tolerance))
        {
            return top;
        }

        var result = Empty;
        result.Alpha = Lerp(bottom.Alpha, 1, top.Alpha);
        for (var i = 0; i < NumberOfColorChannels; i++)
        {
            result[i] = Lerp(
                bottom[i] * bottom.Alpha,
                top[i],
                top.Alpha);
            result[i] /= result.Alpha;
        }

        return result;
    }

    public readonly bool EqualsWithTolerance(ColorF other)
    {
        for (var i = 0; i < NumberOfChannels; i++)
        {
            if (!MathHelper.EqualsWithTolerance(this[i], other[i], Tolerance))
            {
                return false;
            }
        }

        return true;
    }

    /// <inheritdoc cref="FromSystemDrawingColor(Color)"/>
    public static explicit operator ColorF(Color color)
    {
        return FromSystemDrawingColor(color);
    }

    /// <inheritdoc cref="ToSystemDrawingColor(ColorF)"/>
    public static explicit operator Color(ColorF color)
    {
        return ToSystemDrawingColor(color);
    }

    /// <inheritdoc cref="Invert"/>
    public static ColorF operator ~(ColorF color)
    {
        return color.Invert();
    }

    public static ColorF operator *(ColorF left, ColorF right)
    {
        return left.Multiply(right);
    }

    /// <summary>
    /// Compares two <see cref="ColorF"/> objects. The result specifies whether
    /// the <see cref="Alpha"/>, <see cref="Red"/>, <see cref="Green"/>, and
    /// <see cref="Blue"/> channels are all equal within <see cref="Tolerance"/>.
    /// </summary>
    /// <param name="left">
    /// A <see cref="ColorF"/> to compare.
    /// </param>
    /// <param name="right">
    /// A <see cref="ColorF"/> to compare.
    /// </param>
    /// <returns>
    /// true if <paramref name="left"/> and <paramref name="right"/> have equal
    /// <see cref="Alpha"/>, <see cref="Red"/>, <see cref="Green"/>, and
    /// <see cref="Blue"/> channels within <see cref="Tolerance"/>; otherwise false.
    /// </returns>
    public static bool operator ==(ColorF left, ColorF right)
    {
        for (var i = 0; i < NumberOfChannels; i++)
        {
            if (left[i] != right[i])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Compares two <see cref="ColorF"/> objects. The result specifies whether
    /// the <see cref="Alpha"/>, <see cref="Red"/>, <see cref="Green"/>, and
    /// <see cref="Blue"/> channels are all equal within <see cref="Tolerance"/>.
    /// </summary>
    /// <param name="left">
    /// A <see cref="ColorF"/> to compare.
    /// </param>
    /// <param name="right">
    /// A <see cref="ColorF"/> to compare.
    /// </param>
    /// <returns>
    /// true if <paramref name="left"/> and <paramref name="right"/> have equal
    /// <see cref="Alpha"/>, <see cref="Red"/>, <see cref="Green"/>, and
    /// <see cref="Blue"/> channels within <see cref="Tolerance"/>; otherwise false.
    /// </returns>
    public static bool operator !=(ColorF left, ColorF right)
    {
        return !(left == right);
    }

    public readonly bool Equals(ColorF other)
    {
        return this == other;
    }

    /// <summary>
    /// Specifies whether this <see cref="ColorF"/> is the same color as
    /// the specified <see cref="Object"/>.
    /// </summary>
    /// <param name="obj">
    /// The <see cref="Object"/> to test.
    /// </param>
    /// <returns>
    /// true if <paramref name="obj"/> is a <see cref="ColorF"/> structure and is the same
    /// color as this <see cref="ColorF"/>.
    /// </returns>
    public readonly override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is ColorF other && Equals(other);
    }

    /// <summary>
    /// Returns a hash code for this <see cref="ColorF"/>.
    /// </summary>
    /// <returns>
    /// An integer value that specifies a hash value for this <see cref="ColorF"/>.
    /// </returns>
    /// <remarks>
    /// The hash code for this <see cref="ColorF"/> is equal to the hash code for its
    /// <see cref="Color"/> equivalent.
    /// </remarks>
    public override readonly int GetHashCode()
    {
        return HashCode.Combine(Alpha, Red, Green, Blue);
    }

    /// <summary>
    /// Converts this <see cref="ColorF"/> to a human-readable <see cref="String"/>.
    /// </summary>
    /// <returns>
    /// A <see cref="String"/> the represent this <see cref="ColorF"/>.
    /// </returns>
    public readonly override string ToString()
    {
        return $"{{A:{Alpha},R:{Red},G:{Green},B:{Blue}}}";
    }
}
