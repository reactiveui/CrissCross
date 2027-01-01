// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// The declarations of a style attribute. Most elements have few or none, so a declaration is looked for in the text when it is asked
/// for, and only its value is made into a string.
/// </summary>
/// <param name="Source">The text of the attribute, or <see langword="null"/> when there is none.</param>
internal readonly record struct InlineStyles(string? Source)
{
    /// <summary>The CSS property that holds font names, whose capitals are kept.</summary>
    internal const string FontFamily = "font-family";

    /// <summary>Gets a value indicating whether there are no declarations to look for.</summary>
    internal bool IsEmpty => string.IsNullOrEmpty(Source);

    /// <summary>Gets the declarations of an element.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The declarations.</returns>
    internal static InlineStyles Of(HtmlNode element) => new(element.GetAttribute("style"));

    /// <summary>Gets the value of a property. The last of several declarations is used.</summary>
    /// <param name="name">The property name, in any case.</param>
    /// <returns>The value, in lower case unless it holds font names, or <see langword="null"/> when the property is not set.</returns>
    internal string? GetValueOrDefault(string name)
    {
        var rest = Source.AsSpan();
        ReadOnlySpan<char> last = default;
        var isFound = false;
        while (CssDeclaration.TryRead(ref rest, out var property, out var value))
        {
            if (!property.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            last = value;
            isFound = true;
        }

        if (!isFound)
        {
            return null;
        }

        // A string that is in lower case already is not copied again.
        var text = last.ToString();
        return name == FontFamily ? text : text.ToLowerInvariant();
    }

    /// <summary>Gets the value of a property when it is set.</summary>
    /// <param name="name">The property name, in any case.</param>
    /// <param name="value">The value, in lower case unless it holds font names.</param>
    /// <returns><see langword="true"/> when the property is set.</returns>
    internal bool TryGetValue(string name, [NotNullWhen(true)] out string? value)
    {
        value = GetValueOrDefault(name);
        return value is not null;
    }
}
