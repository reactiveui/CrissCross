// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// A CSS selector with no combinators: an element name or <c>*</c>, then any number of classes and identifiers. These are the
/// selectors the stylesheets of word processors use for their text.
/// </summary>
internal sealed class CssCompoundSelector
{
    /// <summary>The element name, or <see langword="null"/> for any.</summary>
    private readonly string? _name;

    /// <summary>The classes and identifiers, each with the <c>.</c> or <c>#</c> before it.</summary>
    private readonly List<string> _parts;

    /// <summary>Initializes a new instance of the <see cref="CssCompoundSelector"/> class.</summary>
    /// <param name="name">The element name.</param>
    /// <param name="parts">The classes and identifiers.</param>
    private CssCompoundSelector(string? name, List<string> parts)
    {
        _name = name;
        _parts = parts;
    }

    /// <summary>Reads a selector.</summary>
    /// <param name="selector">The selector.</param>
    /// <returns>The selector, or <see langword="null"/> when it is not one of the supported form.</returns>
    internal static CssCompoundSelector? Parse(ReadOnlySpan<char> selector)
    {
        var rest = selector;
        return !rest.IsEmpty && TryReadName(ref rest, out var name) && ReadParts(rest) is { } parts ? new(name, parts) : null;
    }

    /// <summary>Determines whether the selector selects an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal bool Matches(HtmlNode element)
    {
        if (_name is not null && !string.Equals(element.LocalName, _name, element.IsHtmlElement ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal))
        {
            return false;
        }

        foreach (var part in _parts)
        {
            var wanted = part.AsSpan(1);
            var matched = part[0] == '#'
                ? wanted.SequenceEqual(element.GetAttribute("id"))
                : HasClass(element.GetAttribute("class"), wanted);
            if (!matched)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Reads the element name or <c>*</c> that a selector may start with.</summary>
    /// <param name="rest">The selector, which is moved past the name.</param>
    /// <param name="name">Receives the name, or <see langword="null"/> for any element.</param>
    /// <returns><see langword="false"/> when something else starts the selector.</returns>
    private static bool TryReadName(ref ReadOnlySpan<char> rest, out string? name)
    {
        name = null;
        if (rest is ['*', .. var afterStar])
        {
            rest = afterStar;
            return true;
        }

        return rest is ['.' or '#', ..] || TryReadIdentifier(ref rest, out name);
    }

    /// <summary>Reads the classes and identifiers of a selector.</summary>
    /// <param name="rest">What follows the name.</param>
    /// <returns>The parts, or <see langword="null"/> when something else follows.</returns>
    private static List<string>? ReadParts(ReadOnlySpan<char> rest)
    {
        var parts = new List<string>();
        while (rest is [var kind and ('.' or '#'), .. var after])
        {
            rest = after;
            if (!TryReadIdentifier(ref rest, out var identifier))
            {
                return null;
            }

            parts.Add($"{kind}{identifier}");
        }

        return rest.IsEmpty ? parts : null;
    }

    /// <summary>Determines whether a list of classes holds one.</summary>
    /// <param name="classes">The value of the class attribute.</param>
    /// <param name="wanted">The class.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool HasClass(string? classes, ReadOnlySpan<char> wanted)
    {
        var rest = classes.AsSpan();
        while (!rest.IsEmpty)
        {
            var end = rest.IndexOfAny(HtmlAscii.Spaces);
            var name = end < 0 ? rest : rest[..end];
            if (name.SequenceEqual(wanted))
            {
                return true;
            }

            rest = end < 0 ? default : rest[(end + 1)..];
        }

        return false;
    }

    /// <summary>Reads a CSS identifier, which cannot start with a digit, or with a hyphen and a digit.</summary>
    /// <param name="rest">The text, which is moved past the identifier.</param>
    /// <param name="identifier">Receives the identifier.</param>
    /// <returns><see langword="false"/> when no identifier starts there.</returns>
    private static bool TryReadIdentifier(ref ReadOnlySpan<char> rest, out string? identifier)
    {
        var length = 0;
        while (length < rest.Length && (char.IsLetterOrDigit(rest[length]) || rest[length] is '-' or '_'))
        {
            length++;
        }

        var found = rest[..length];
        if (found.IsEmpty || char.IsAsciiDigit(found[0]) || found is "-" || (found is ['-', var second, ..] && char.IsAsciiDigit(second)))
        {
            identifier = null;
            return false;
        }

        identifier = found.ToString();
        rest = rest[length..];
        return true;
    }
}
