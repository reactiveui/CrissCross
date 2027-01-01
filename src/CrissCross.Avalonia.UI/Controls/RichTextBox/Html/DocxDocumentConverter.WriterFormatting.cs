// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Provides shared WordprocessingML writer formatting helpers.</summary>
internal static partial class DocxDocumentConverter
{
    /// <summary>The maximum page dimension in CSS pixels.</summary>
    private const int MaximumPagePixels = 100_000;

    /// <summary>The maximum font size in points.</summary>
    private const int MaximumFontSizePoints = 10_000;

    /// <summary>The minimum numeric bold font weight.</summary>
    private const int MinimumBoldWeight = 600;

    /// <summary>The number of twips per CSS pixel.</summary>
    private const int TwipsPerPixel = 15;

    /// <summary>The number of half-points per point.</summary>
    private const int HalfPointsPerPoint = 2;

    /// <summary>The number of characters in a CSS unit suffix.</summary>
    private const int CssUnitSuffixLength = 2;

    /// <summary>The Word run vertical-alignment property name.</summary>
    private const string VerticalAlignmentProperty = "vertAlign";

    /// <summary>The CSS foreground color property name.</summary>
    private const string ColorElementName = "color";

    /// <summary>The Word property for a line through the text.</summary>
    private const string StrikeElementName = "strike";

    /// <summary>The Word property for two lines through the text.</summary>
    private const string DoubleStrikeElementName = "dstrike";

    /// <summary>The number of half-points per CSS pixel.</summary>
    private const double HalfPointsPerPixel = 1.5;

    /// <summary>Creates the package content type declarations.</summary>
    /// <returns>The content types element.</returns>
    private static XElement CreateContentTypes() =>
        new(
            ContentTypes + "Types",
            new XElement(
                ContentTypes + "Default",
                new XAttribute("Extension", "rels"),
                new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
            new XElement(
                ContentTypes + "Default",
                new XAttribute("Extension", "xml"),
                new XAttribute("ContentType", "application/xml")));

    /// <summary>Reads the original properties element saved on an HTML element, or creates an empty one.</summary>
    /// <param name="element">The source HTML element. Its <c>data-docx-properties</c> attribute holds the encoded original properties, if any.</param>
    /// <param name="name">The local name that the Word properties element must have.</param>
    /// <param name="parts">The package.</param>
    /// <returns>A copy of the original properties element, or a new empty element when the attribute is missing.</returns>
    /// <exception cref="InvalidDataException">The saved properties element does not have the Word name given by <paramref name="name"/>.</exception>
    private static XElement Properties(HtmlNode element, string name, Dictionary<string, byte[]> parts)
    {
        var result = element.GetAttribute(PropertiesAttribute) is { } encoded
            ? new XElement(((DocxPackage)parts).GetProperties(encoded))
            : new XElement(Word + name);
        if (result.Name != Word + name)
        {
            throw new InvalidDataException($"DOCX metadata must contain '{name}' properties.");
        }

        return result;
    }

    /// <summary>Applies the CSS text alignment to paragraph properties. An alignment that Word does not have leaves them unchanged.</summary>
    /// <param name="alignment">The CSS text alignment.</param>
    /// <param name="properties">The paragraph properties.</param>
    private static void ApplyTextAlignment(string alignment, XElement properties)
    {
        var justification = alignment switch
        {
            "left" or "right" or "center" or "start" or "end" => alignment,
            "justify" => "both",
            _ => string.Empty,
        };
        if (justification.Length == 0)
        {
            return;
        }

        Set(properties, "jc", justification);
    }

    /// <summary>Sets the list numbering of a paragraph, replacing any existing numbering property.</summary>
    /// <param name="properties">The paragraph properties element to change.</param>
    /// <param name="number">The identifier of the Word numbering definition.</param>
    /// <param name="level">The list level within the numbering definition.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SetNumber(XElement properties, string number, string level) =>
        Replace(properties, new(
            Word + "numPr",
            new XElement(Word + "ilvl", new XAttribute(Word + "val", level)),
            new XElement(Word + "numId", new XAttribute(Word + "val", number))));

    /// <summary>Sets a Word property that stores its setting in a <c>val</c> attribute, replacing any existing one.</summary>
    /// <param name="properties">The properties element to change.</param>
    /// <param name="name">The local name of the Word property.</param>
    /// <param name="value">The text to store in the <c>val</c> attribute.</param>
    private static void Set(XElement properties, string name, string value)
    {
        var existing = properties.Element(Word + name);
        if (existing is null)
        {
            properties.Add(new XElement(Word + name, new XAttribute(Word + "val", value)));
            return;
        }

        // The element is kept in its place, without anything else that the old value had.
        existing.RemoveAll();
        existing.SetAttributeValue(Word + "val", value);
    }

    /// <summary>Replaces a property in its original position, or adds it at the end when it does not exist.</summary>
    /// <param name="properties">The properties element to change.</param>
    /// <param name="property">The new property element. Its name selects the property to replace.</param>
    private static void Replace(XElement properties, XElement property)
    {
        var existing = properties.Element(property.Name);
        if (existing is null)
        {
            properties.Add(property);
            return;
        }

        existing.ReplaceWith(property);
    }

    /// <summary>Applies the formatting of an HTML tag and its CSS declarations to run properties.</summary>
    /// <param name="element">The HTML element. CSS declarations override the formatting implied by its tag.</param>
    /// <param name="properties">The properties element of the Word run to change. A run is text that shares one format.</param>
    private static void ApplyRunStyles(HtmlNode element, XElement properties)
    {
        ApplySemanticRunStyles(element, properties);
        var styles = InlineStyles.Of(element);
        if (styles.IsEmpty)
        {
            return;
        }

        ApplyTypographyStyles(styles, properties);
        ApplyForeground(styles, properties);
        ApplyBackground(styles, properties);
        ApplyVerticalAlignment(styles, properties);
    }

    /// <summary>Applies the bold, italic, underline, strikethrough, superscript or subscript format implied by an HTML tag.</summary>
    /// <param name="element">The HTML element.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplySemanticRunStyles(HtmlNode element, XElement properties)
    {
        var formatting = element.LocalName switch
        {
            "b" or "strong" => new DocxRunProperty(Property: "b", Value: "1"),
            "i" or "em" => new DocxRunProperty(Property: "i", Value: "1"),
            "u" => new DocxRunProperty(Property: "u", Value: "single"),
            "s" or "strike" or "del" => new DocxRunProperty(Property: StrikeElementName, Value: "1"),
            "sup" => new DocxRunProperty(Property: VerticalAlignmentProperty, Value: "superscript"),
            "sub" => new DocxRunProperty(Property: VerticalAlignmentProperty, Value: "subscript"),
            _ => new DocxRunProperty(Property: string.Empty, Value: string.Empty),
        };
        if (formatting.Property.Length == 0)
        {
            return;
        }

        Set(properties, formatting.Property, formatting.Value);
    }

    /// <summary>Applies font family, weight, style, decoration, and size. A numeric weight of 600 or more is bold.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplyTypographyStyles(InlineStyles styles, XElement properties)
    {
        if (styles.TryGetValue("font-weight", out var weight))
        {
            var isBold = weight == "bold"
                || (int.TryParse(weight, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numeric)
                    && numeric >= MinimumBoldWeight);
            Set(properties, "b", isBold ? "1" : "0");
        }

        if (styles.TryGetValue("font-style", out var fontStyle))
        {
            Set(properties, "i", fontStyle is "italic" or "oblique" ? "1" : "0");
        }

        ApplyTextDecoration(styles, properties);
        ApplyFontFamily(styles, properties);
        ApplyFontSize(styles, properties);
    }

    /// <summary>Turns underline and strikethrough on or off from the text decoration declarations, if present.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplyTextDecoration(InlineStyles styles, XElement properties)
    {
        if (!styles.TryGetValue("text-decoration", out var decoration)
            && !styles.TryGetValue("text-decoration-line", out decoration))
        {
            return;
        }

        Set(properties, "u", decoration.Contains("underline", StringComparison.Ordinal) ? "single" : "none");
        if (decoration.Contains("line-through", StringComparison.Ordinal))
        {
            // Double strikethrough is the same CSS. Word allows only one of the two.
            if (!Enabled(properties.Element(Word + DoubleStrikeElementName)))
            {
                Set(properties, StrikeElementName, "1");
            }

            return;
        }

        Set(properties, StrikeElementName, "0");
        properties.Element(Word + DoubleStrikeElementName)?.Remove();
    }

    /// <summary>Applies the first font in the CSS font family list, if present.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplyFontFamily(InlineStyles styles, XElement properties)
    {
        if (!styles.TryGetValue(InlineStyles.FontFamily, out var font))
        {
            return;
        }

        font = font.Split(',')[0].Trim().Trim('"', '\'');
        if (string.IsNullOrWhiteSpace(font))
        {
            return;
        }

        Replace(properties, new(
            Word + "rFonts",
            new XAttribute(Word + "ascii", font),
            new XAttribute(Word + "hAnsi", font)));
    }

    /// <summary>Applies a CSS font size converted to Word half-points. A value in <c>px</c> is pixels; a value in <c>pt</c> or with no unit is points.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    /// <exception cref="NotSupportedException">The font size is not a finite number above 0 and at most 10,000, in pixels or points.</exception>
    private static void ApplyFontSize(InlineStyles styles, XElement properties)
    {
        if (!styles.TryGetValue("font-size", out var size))
        {
            return;
        }

        var pixels = size.EndsWith("px", StringComparison.OrdinalIgnoreCase);
        var hasUnit = pixels || size.EndsWith("pt", StringComparison.OrdinalIgnoreCase);
        var numeric = hasUnit ? size[..^CssUnitSuffixLength] : size;
        if (!double.TryParse(numeric, NumberStyles.Float, CultureInfo.InvariantCulture, out var points)
            || !double.IsFinite(points) || points <= 0 || points > MaximumFontSizePoints)
        {
            throw new NotSupportedException("DOCX export requires finite font sizes in points or pixels.");
        }

        var halfPoints = Math.Round(points * (pixels ? HalfPointsPerPixel : HalfPointsPerPoint));
        Set(properties, "sz", halfPoints.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Applies the text color. A color that cannot be read is ignored.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplyForeground(InlineStyles styles, XElement properties)
    {
        if (!styles.TryGetValue(ColorElementName, out var text) || !Color.TryParse(text, out var color))
        {
            return;
        }

        Set(properties, ColorElementName, $"{color.R:X2}{color.G:X2}{color.B:X2}");
    }

    /// <summary>Applies the background color. A color that cannot be read is ignored.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplyBackground(InlineStyles styles, XElement properties)
    {
        var text = styles.GetValueOrDefault("background-color") ?? styles.GetValueOrDefault("background");
        if (!Color.TryParse(text, out var fill))
        {
            return;
        }

        Replace(properties, new(
            Word + "shd",
            new XAttribute(Word + "val", "clear"),
            new XAttribute(Word + "fill", $"{fill.R:X2}{fill.G:X2}{fill.B:X2}")));
    }

    /// <summary>Applies CSS vertical alignment, if present. Values other than <c>super</c> and <c>sub</c> become baseline alignment.</summary>
    /// <param name="styles">The CSS declarations.</param>
    /// <param name="properties">The run properties.</param>
    private static void ApplyVerticalAlignment(InlineStyles styles, XElement properties)
    {
        if (!styles.TryGetValue("vertical-align", out var vertical))
        {
            return;
        }

        var alignment = vertical switch
        {
            "super" => "superscript",
            "sub" => "subscript",
            _ => "baseline",
        };
        Set(properties, VerticalAlignmentProperty, alignment);
    }

    /// <summary>Returns the next numeric identifier for a Word element type.</summary>
    /// <param name="root">The element whose direct children are searched.</param>
    /// <param name="tag">The local name of the Word child elements to search.</param>
    /// <param name="attribute">The name of the attribute that holds the identifier.</param>
    /// <returns>One more than the largest identifier found, or 1 when no positive identifier exists.</returns>
    private static string NextNumericId(XElement root, string tag, string attribute)
    {
        var maximum = 0;
        foreach (var element in root.Elements(Word + tag))
        {
            if (int.TryParse(Value(element, attribute), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
                && id > maximum)
            {
                maximum = id;
            }
        }

        return (maximum + 1).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Converts a page dimension from CSS pixels to twips. A twip is one twentieth of a point.</summary>
    /// <param name="value">The size in CSS pixels, written as a number with no unit.</param>
    /// <returns>The size in twips, rounded to a whole number.</returns>
    /// <exception cref="InvalidDataException">The text is not a finite number from 0 to 100,000.</exception>
    private static long PixelsTwips(string value)
    {
        if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var pixels)
            || !double.IsFinite(pixels) || pixels < 0 || pixels > MaximumPagePixels)
        {
            throw new InvalidDataException("Invalid DOCX page dimension.");
        }

        return (long)Math.Round(pixels * TwipsPerPixel);
    }
}
