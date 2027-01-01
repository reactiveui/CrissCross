// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace CrissCross.ControlRules;

/// <summary>Reads what a BBCode tag asks for: addresses, list styles, headings, alignment and ratings.</summary>
internal static class BbCodeTags
{
    /// <summary>The largest heading font size.</summary>
    private const double HeadingBaseFontSize = 32D;

    /// <summary>The font-size reduction for each heading level.</summary>
    private const double HeadingLevelStep = 3D;

    /// <summary>The length of a heading tag that has its level in its name.</summary>
    private const int NumberedHeadingLength = 2;

    /// <summary>The default heading level.</summary>
    private const int DefaultHeadingLevel = 2;

    /// <summary>The largest heading level.</summary>
    private const int MaximumHeadingLevel = 6;

    /// <summary>The default maximum rating.</summary>
    private const int DefaultMaximumRating = 5;

    /// <summary>The largest supported rating maximum.</summary>
    private const int MaximumRating = 10;

    /// <summary>The scheme of a command link.</summary>
    private const string CommandScheme = "cmd";

    /// <summary>The start of a mail address.</summary>
    private const string MailScheme = "mailto:";

    /// <summary>Gets the parameter of a command link.</summary>
    /// <param name="uri">The address of the link.</param>
    /// <returns>The text after <c>cmd:</c>, or <see langword="null"/> for a link that does not run a command.</returns>
    internal static string? CommandParameter(Uri uri)
    {
        if (!uri.Scheme.Equals(CommandScheme, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var address = uri.OriginalString;
        return address.Length > CommandScheme.Length + 1 ? address[(CommandScheme.Length + 1)..] : string.Empty;
    }

    /// <summary>Checks whether a link may be opened outside the application.</summary>
    /// <param name="uri">The address of the link.</param>
    /// <returns><see langword="true"/> for an HTTP, HTTPS or mail address.</returns>
    internal static bool IsExternalLink(Uri uri) => uri.Scheme is "http" or "https" or "mailto";

    /// <summary>Gets the address a link or mail tag points at.</summary>
    /// <param name="tag">The tag name.</param>
    /// <param name="address">The value of the tag, or its text when it has no value.</param>
    /// <returns>The address. The address of a mail tag starts with <c>mailto:</c>.</returns>
    internal static string LinkAddress(string tag, string address) =>
        tag is "email" or "mail" && !address.StartsWith(MailScheme, StringComparison.OrdinalIgnoreCase)
            ? MailScheme + address
            : address;

    /// <summary>Creates a URI only for a scheme a link may open.</summary>
    /// <param name="value">An absolute address that uses HTTP, HTTPS, mailto or cmd.</param>
    /// <param name="uri">The address, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> for an absolute address with an allowed scheme.</returns>
    internal static bool TryCreateAllowedUri(string? value, [NotNullWhen(true)] out Uri? uri)
    {
        uri = null;
        if (!Uri.TryCreate(value, UriKind.Absolute, out var candidate)
            || candidate.Scheme is not ("http" or "https" or "mailto" or "cmd"))
        {
            return false;
        }

        uri = candidate;
        return true;
    }

    /// <summary>Gets the address of a video tag.</summary>
    /// <param name="tag">The name of the media tag.</param>
    /// <param name="value">The identifier of the video, or its address.</param>
    /// <returns>The address.</returns>
    internal static string MediaAddress(string tag, string value) =>
        tag switch
        {
            "youtube" => $"https://www.youtube.com/watch?v={value}",
            "gvideo" => $"https://video.google.com/videoplay?docid={value}",
            _ => value,
        };

    /// <summary>Gets the marker style of a list tag.</summary>
    /// <param name="tag">The name of the list tag.</param>
    /// <param name="value">The value of the tag, or <see langword="null"/>.</param>
    /// <returns>A numbered style for <c>ol</c>, otherwise the value, otherwise a disc.</returns>
    internal static string ListStyle(string tag, string? value) => tag == "ol" ? "1" : value ?? "disc";

    /// <summary>Gets the alignment of an alignment tag.</summary>
    /// <param name="tag">The name of an alignment, or <c>align</c> with the alignment as its value.</param>
    /// <param name="value">The value of the tag, or <see langword="null"/>.</param>
    /// <returns>The alignment. It is left for an unknown name.</returns>
    internal static BbCodeAlignment Alignment(string tag, string? value)
    {
        var name = tag == "align" ? value : tag;
        if (string.Equals(name, "center", StringComparison.OrdinalIgnoreCase))
        {
            return BbCodeAlignment.Center;
        }

        if (string.Equals(name, "right", StringComparison.OrdinalIgnoreCase))
        {
            return BbCodeAlignment.Right;
        }

        return string.Equals(name, "justify", StringComparison.OrdinalIgnoreCase) ? BbCodeAlignment.Justify : BbCodeAlignment.Left;
    }

    /// <summary>Gets the level of a heading tag.</summary>
    /// <param name="tag">A tag such as <c>h3</c>, or a heading tag with the level as its value.</param>
    /// <param name="value">The value of the tag, or <see langword="null"/>.</param>
    /// <returns>The level from 1 to 6. It is 2 when the tag has no valid level.</returns>
    internal static int HeadingLevel(string tag, string? value)
    {
        if (tag.Length == NumberedHeadingLength && tag[0] == 'h')
        {
            // The one character after the h is read in place.
            return tag[1] is >= '1' and <= '9' ? Math.Min(tag[1] - '0', MaximumHeadingLevel) : DefaultHeadingLevel;
        }

        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var level) && level != 0
            ? Math.Max(1, Math.Min(level, MaximumHeadingLevel))
            : DefaultHeadingLevel;
    }

    /// <summary>Gets the font size of a heading.</summary>
    /// <param name="level">The level from 1 to 6.</param>
    /// <returns>The font size.</returns>
    internal static double HeadingFontSize(int level) => HeadingBaseFontSize - ((level - 1) * HeadingLevelStep);

    /// <summary>Reads a rating tag.</summary>
    /// <param name="value">The rating as text.</param>
    /// <param name="maximumText">The <c>max</c> attribute, or <see langword="null"/>.</param>
    /// <returns>The stars to show and a sentence that describes them.</returns>
    internal static BbCodeRating Rating(string? value, string? maximumText)
    {
        _ = double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var rating);
        var maximum = int.TryParse(maximumText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? Math.Max(1, Math.Min(parsed, MaximumRating))
            : DefaultMaximumRating;
        rating = double.IsNaN(rating) ? 0D : Math.Max(0D, Math.Min(rating, maximum));
        var fullStars = (int)Math.Round(rating, MidpointRounding.AwayFromZero);
        var number = rating.ToString("0.#", CultureInfo.InvariantCulture);
        var total = maximum.ToString(CultureInfo.InvariantCulture);
        return new(
            $"{new string('\u2605', fullStars)}{new string('\u2606', maximum - fullStars)} {number}/{total}",
            $"Rating {number} out of {total}");
    }
}
