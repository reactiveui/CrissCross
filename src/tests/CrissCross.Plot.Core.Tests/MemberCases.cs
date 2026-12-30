// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Inputs and checks shared by the properties of single members.</summary>
internal static class MemberCases
{
    /// <summary>A pair.</summary>
    internal const int Two = 2;

    /// <summary>Three of something.</summary>
    internal const int Three = 3;

    /// <summary>Four of something.</summary>
    internal const int Four = 4;

    /// <summary>Five of something.</summary>
    internal const int Five = 5;

    /// <summary>Six of something.</summary>
    internal const int Six = 6;

    /// <summary>One half.</summary>
    internal const double OneHalf = 0.5;

    /// <summary>The parts of a whole number that generated values step by.</summary>
    internal const double Quarters = 4.0;

    /// <summary>The parts in a hundred.</summary>
    internal const double Percent = 100.0;

    /// <summary>How close two calculated values must be.</summary>
    internal const double Near = 1e-9;

    /// <summary>The length of the standard picture of a color map.</summary>
    internal const int MapLength = 256;

    /// <summary>The side of a small picture of a plot.</summary>
    internal const int PictureSide = 200;

    /// <summary>The furthest a whole number is from nought.</summary>
    internal const int Reach = 100;

    /// <summary>The number ten.</summary>
    internal const int Ten = 10;

    /// <summary>The degrees in a full turn.</summary>
    internal const int FullTurn = 360;

    /// <summary>The length of the longest short collection.</summary>
    private const int Longest = 12;

    /// <summary>The largest channel of a color.</summary>
    private const int Channel = 255;

    /// <summary>Gets the small whole numbers.</summary>
    internal static Gen<int> Whole { get; } = Gen.Int[-Reach, Reach];

    /// <summary>Gets the counts of a short collection, including none.</summary>
    internal static Gen<int> Count { get; } = Gen.Int[0, Longest];

    /// <summary>Gets numbers, some of them not finite.</summary>
    internal static Gen<double> AnyNumber { get; } = Gen.OneOf(
        Gen.Int[-Reach, Reach].Select(static value => value / Quarters),
        Gen.OneOf(double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue, double.Epsilon));

    /// <summary>Gets colors.</summary>
    internal static Gen<Color> Tints { get; } =
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, static (red, green, blue, alpha) => new Color(red, green, blue, alpha));

    /// <summary>Gets two different ends of each axis, in either order.</summary>
    internal static Gen<AxisLimits> Views { get; } = Gen.Select(Whole, Gen.Int[1, Reach], Whole, Gen.Int[1, Reach], Gen.Bool, Gen.Bool, View);

    /// <summary>Gets a color map whose red says which position was asked for.</summary>
    internal static IColormap Ramp { get; } = new RampColormap();

    /// <summary>Gets the color the ramp gives at a position.</summary>
    /// <param name="position">The position.</param>
    /// <returns>The color.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Color RampAt(double position) => new((byte)Math.Round(Math.Clamp(position, 0, 1) * Channel), 0, 0);

    /// <summary>Checks an action is refused with the expected kind of exception.</summary>
    /// <typeparam name="TException">The expected exception.</typeparam>
    /// <param name="action">The action.</param>
    /// <returns>Whether it was refused that way.</returns>
    internal static bool Refuses<TException>(Action action)
        where TException : Exception
    {
        try
        {
            action();
            return false;
        }
        catch (TException)
        {
            return true;
        }
    }

    /// <summary>Checks a label pass-through agrees with its style, and padding widens what is drawn.</summary>
    /// <param name="style">The style of the labelled item.</param>
    /// <param name="setPadding">Sets the item's padding.</param>
    /// <param name="padding">Gets the item's padding.</param>
    /// <param name="drawn">Gets where the item says its label was drawn.</param>
    /// <param name="value">The padding to ask for.</param>
    /// <returns>Whether all agree.</returns>
    internal static bool LabelFollows(LabelStyle style, Action<float> setPadding, Func<float> padding, Func<PixelRect> drawn, int value)
    {
        using SKBitmap bitmap = new(PictureSide, PictureSide);
        using SKCanvas canvas = new(bitmap);
        using var paint = Paint.NewDisposablePaint();
        style.Text = "label";
        setPadding(0);
        style.Render(canvas, new(Reach, Reach), paint);
        var bare = drawn();
        setPadding(value);
        style.Render(canvas, new(Reach, Reach), paint);
        var padded = drawn();
        return Exactly.Same(padding(), value) && Exactly.Same(style.PixelPadding.Left, value) && Exactly.Same(style.PixelPadding.Bottom, value)
            && padded.Equals(style.LastRenderPixelRect) && bare.Width > 0
            && Math.Abs(padded.Width - bare.Width - (Two * value)) < OneHalf && Math.Abs(padded.Height - bare.Height - (Two * value)) < OneHalf;
    }

    /// <summary>Checks a rule about something applied to a laid out plot.</summary>
    /// <param name="view">The limits of the plot.</param>
    /// <param name="rule">The rule.</param>
    /// <returns>Whether it holds.</returns>
    internal static bool OnLaidOutPlot(in AxisLimits view, Func<Plot, RenderPack, bool> rule)
    {
        using var plot = new Plot();
        plot.Axes.SetLimits(view.Left, view.Right, view.Bottom, view.Top);
        using SKNoDrawCanvas canvas = new(PictureSide, PictureSide);
        using RenderPack pack = new(plot, new(0, PictureSide, PictureSide, 0), canvas);
        RenderActionChecks.LayOut(pack);
        return rule(plot, pack);
    }

    /// <summary>Makes the limits of a view.</summary>
    /// <param name="left">One end across.</param>
    /// <param name="width">The width.</param>
    /// <param name="bottom">One end upwards.</param>
    /// <param name="height">The height.</param>
    /// <param name="reversedX">Whether the horizontal axis runs backwards.</param>
    /// <param name="reversedY">Whether the vertical axis runs backwards.</param>
    /// <returns>The limits.</returns>
    private static AxisLimits View(int left, int width, int bottom, int height, bool reversedX, bool reversedY) =>
        new(reversedX ? left + width : left, reversedX ? left : left + width, reversedY ? bottom + height : bottom, reversedY ? bottom : bottom + height);

    /// <summary>A color map from black to red.</summary>
    private sealed class RampColormap : IColormap
    {
        /// <inheritdoc/>
        public string Name => "Ramp";

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color GetColor(double position) => RampAt(position);
    }
}
