// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A tag, comment or document type that the tokenizer read. One is used again for every token.</summary>
internal sealed class HtmlToken
{
    /// <summary>The list that holds the attributes of one tag after another.</summary>
    private List<HtmlAttribute>? _kept;

    /// <summary>Gets or sets the kind.</summary>
    internal HtmlTokenKind Kind { get; set; }

    /// <summary>Gets or sets the name of a tag or document type.</summary>
    internal HtmlName Name { get; set; } = HtmlName.Get([]);

    /// <summary>Gets the attributes of a tag, or <see langword="null"/> when it has none. The list is used again for the next tag.</summary>
    internal List<HtmlAttribute>? Attributes { get; private set; }

    /// <summary>Gets or sets a value indicating whether a tag ends with a slash.</summary>
    internal bool IsSelfClosing { get; set; }

    /// <summary>Gets or sets the position of a start tag in the source, or -1.</summary>
    internal int SourceIndex { get; set; }

    /// <summary>Gets the text of a comment.</summary>
    internal HtmlBuffer Data { get; } = new();

    /// <summary>Gets or sets a value indicating whether a document type puts the document in quirks mode.</summary>
    internal bool IsQuirks { get; set; }

    /// <summary>Gets the element the token names.</summary>
    internal HtmlTag Tag => Name.Tag;

    /// <summary>Gets the value of an attribute of a tag.</summary>
    /// <param name="name">The name in lower case.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    internal string? GetAttribute(string name)
    {
        if (Attributes is null)
        {
            return null;
        }

        foreach (var attribute in Attributes)
        {
            if (string.Equals(attribute.Name, name, StringComparison.Ordinal))
            {
                return attribute.Value;
            }
        }

        return null;
    }

    /// <summary>Forgets the attributes of the last tag.</summary>
    internal void ClearAttributes()
    {
        Attributes?.Clear();
        Attributes = null;
    }

    /// <summary>Adds an attribute.</summary>
    /// <param name="attribute">The attribute.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void AddAttribute(HtmlAttribute attribute) => (Attributes ??= _kept ??= []).Add(attribute);

    /// <summary>Gets the attributes of the tag for an element to keep.</summary>
    /// <returns>An array of exactly the attributes, or <see langword="null"/> when the tag has none.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal HtmlAttribute[]? TakeAttributes() => Attributes?.ToArray();
}
