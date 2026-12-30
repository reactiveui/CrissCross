// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Converts BBCode attributes into text styles, images, links, lists and table rows.</summary>
internal static partial class BbCodeRenderHelpers
{
    /// <summary>The image width attribute name.</summary>
    private const string WidthAttribute = "width";

    /// <summary>The image height attribute name.</summary>
    private const string HeightAttribute = "height";

    /// <summary>Turns author-written text into a brush.</summary>
    private static readonly Func<string, object?> FromText = BrushFromText;

    /// <summary>Applies an author-selected foreground color to a span.</summary>
    /// <param name="span">The text span whose foreground changes.</param>
    /// <param name="value">A WPF brush string. Null, blank or invalid input leaves the foreground unchanged.</param>
    internal static void ApplyColor(Span span, string? value)
    {
        if (!TryCreateBrush(value, FromText, out var brush))
        {
            return;
        }

        span.Foreground = brush;
    }

    /// <summary>Applies an author-selected font family to a span.</summary>
    /// <param name="span">The text span whose font family changes.</param>
    /// <param name="value">The WPF font family name. Null or blank input leaves the font unchanged.</param>
    internal static void ApplyFont(Span span, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        span.FontFamily = new(value);
    }

    /// <summary>Applies an author-selected foreground to a text block.</summary>
    /// <param name="textBlock">The text block whose foreground changes.</param>
    /// <param name="value">A WPF brush string. Null, blank or invalid input leaves the foreground unchanged.</param>
    internal static void ApplyForeground(TextBlock textBlock, string? value)
    {
        if (!TryCreateBrush(value, FromText, out var brush))
        {
            return;
        }

        textBlock.Foreground = brush;
    }

    /// <summary>Applies positive image dimensions up to 4,096 device-independent units on each axis.</summary>
    /// <param name="image">The image whose width and height can change.</param>
    /// <param name="node">The image tag with explicit or shorthand dimensions.</param>
    internal static void ApplyImageSize(Image image, BbCodeNode node)
    {
        AddShorthandDimensions(node);

        if (CrissCross.ControlRules.BbCodeImageAttributes.TryGetDimension(node.Attributes, WidthAttribute, out var width))
        {
            image.Width = width;
        }

        if (CrissCross.ControlRules.BbCodeImageAttributes.TryGetDimension(node.Attributes, HeightAttribute, out var height))
        {
            image.Height = height;
        }
    }

    /// <summary>Applies any size, foreground and font family attributes supplied by a style tag.</summary>
    /// <param name="span">The span whose appearance can change.</param>
    /// <param name="node">The style tag that supplies the attributes.</param>
    internal static void ApplyStyle(Span span, BbCodeNode node)
    {
        _ = node.Attributes.TryGetValue("size", out var size);
        _ = node.Attributes.TryGetValue("color", out var color);
        _ = node.Attributes.TryGetValue("font", out var font);
        ApplySize(span, size);
        ApplyColor(span, color);
        ApplyFont(span, font);
    }

    /// <summary>Applies a named, numeric, or percentage font size to a span.</summary>
    /// <param name="span">The text span whose font size can change.</param>
    /// <param name="value">A named size, a number or a percentage of 14 device-independent units. Invalid input leaves the size unchanged.</param>
    internal static void ApplySize(Span span, string? value)
    {
        if (!TryParseFontSize(value, out var size))
        {
            return;
        }

        span.FontSize = size;
    }

    /// <summary>Initializes a bitmap from one of the app's own resources, a relative link or a WPF pack URI.</summary>
    /// <param name="value">The image source text. An absolute file URI is not permitted.</param>
    /// <param name="bitmap">Receives the initialized bitmap, or null when initialization fails.</param>
    /// <returns><c>true</c> when initialization succeeds; otherwise, <c>false</c>.</returns>
    internal static bool TryCreateBitmap(string value, [NotNullWhen(true)] out BitmapImage? bitmap)
    {
        bitmap = null;
        if (
            !Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out var uri)
            || (uri.IsAbsoluteUri && uri.Scheme != "pack"))
        {
            return false;
        }

        try
        {
            bitmap = new(uri);
            return true;
        }
        catch (Exception exception)
            when (exception is IOException or InvalidOperationException or NotSupportedException or UriFormatException)
        {
            bitmap = null;
            return false;
        }
    }

    /// <summary>Checks the prefix of an image address without validating the full address.</summary>
    /// <param name="value">The address text to inspect.</param>
    /// <returns><c>true</c> for HTTP, HTTPS and pack prefixes, or a leading slash; otherwise, <c>false</c>.</returns>
    internal static bool LooksLikeAddress(string value) =>
        value.StartsWith("http:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("https:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith("pack:", StringComparison.OrdinalIgnoreCase)
        || value.StartsWith('/');

    /// <summary>Converts a color value into a brush.</summary>
    /// <param name="value">A WPF brush string in invariant format.</param>
    /// <param name="convert">Reads the brush from the text.</param>
    /// <param name="brush">Receives the parsed brush, or null when the input is missing or invalid.</param>
    /// <returns><c>true</c> if the text yields a brush; otherwise, <c>false</c>.</returns>
    internal static bool TryCreateBrush(string? value, Func<string, object?> convert, out Brush? brush)
    {
        brush = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        try
        {
            brush = (Brush?)convert(value!);
            return brush is not null;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    /// <summary>Copies shorthand dimensions into the image attributes.</summary>
    /// <param name="node">The image tag. A single number sets width. Two parts separated by a lowercase x set width and height.</param>
    private static void AddShorthandDimensions(BbCodeNode node)
    {
        var dimensions = node.Value ?? string.Empty;
        var parts = dimensions.Split('x');
        if (parts.Length == 2 && IsNumber(parts[0]) && IsNumber(parts[1]))
        {
            node.Attributes[WidthAttribute] = parts[0];
            node.Attributes[HeightAttribute] = parts[1];
            return;
        }

        if (!IsNumber(dimensions))
        {
            return;
        }

        node.Attributes[WidthAttribute] = dimensions;
    }

    /// <summary>Checks whether a text is a number, so that an address is not taken for a size.</summary>
    /// <param name="value">The text.</param>
    /// <returns><c>true</c> for a number in invariant format; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNumber(string value) => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

    /// <summary>Reads a brush from its text.</summary>
    /// <param name="value">A WPF brush string in invariant format.</param>
    /// <returns>The brush.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static object? BrushFromText(string value) => new BrushConverter().ConvertFromInvariantString(value);
}
