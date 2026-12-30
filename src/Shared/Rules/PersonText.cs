// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.ControlRules;

/// <summary>The text a picture of a person shows.</summary>
internal static class PersonText
{
    /// <summary>The largest badge number written in full.</summary>
    private const int LargestBadgeNumber = 99;

    /// <summary>Gets the initials to show: the ones given, or else the ones made from the name.</summary>
    /// <param name="initials">The initials given.</param>
    /// <param name="fromName">The initials made from the display name.</param>
    /// <returns>The initials, or an empty string when there are none.</returns>
    internal static string Initials(string? initials, string? fromName) =>
        initials is { } given && !string.IsNullOrWhiteSpace(given) ? given : fromName ?? string.Empty;

    /// <summary>Gets the text of the badge. A number wins over a glyph, and a number below zero shows no badge.</summary>
    /// <param name="number">The badge number, where zero means none.</param>
    /// <param name="glyph">The badge glyph.</param>
    /// <returns>The badge text, or an empty string for no badge.</returns>
    internal static string Badge(int number, string? glyph) => number switch
    {
        0 => glyph ?? string.Empty,
        < 0 => string.Empty,
        > LargestBadgeNumber => "99+",
        _ => number.ToString(CultureInfo.CurrentCulture),
    };
}
