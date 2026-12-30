// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The attributes of an element. A name matches in either case on an element of HTML.</summary>
internal sealed partial class HtmlNode
{
    /// <summary>
    /// The attributes, or <see langword="null"/> when there are none. The array is exactly as long as the attributes, since most
    /// elements never gain or lose one after they are read.
    /// </summary>
    private HtmlAttribute[]? _attributes;

    /// <summary>Gets the attributes in the order they were written.</summary>
    internal IReadOnlyList<HtmlAttribute> Attributes => _attributes ?? [];

    /// <summary>Gets the attributes in the order they were written, for reading without an interface call.</summary>
    internal ReadOnlySpan<HtmlAttribute> AttributeSpan => _attributes;

    /// <summary>Gets the value of the id attribute.</summary>
    internal string? Id => GetAttribute("id");

    /// <summary>Gets the value of an attribute.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The value, or <see langword="null"/> when the element does not have the attribute.</returns>
    internal string? GetAttribute(string name)
    {
        var index = IndexOfAttribute(name);
        return index < 0 ? null : _attributes![index].Value;
    }

    /// <summary>Determines whether the element has an attribute.</summary>
    /// <param name="name">The name.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal bool HasAttribute(string name) => IndexOfAttribute(name) >= 0;

    /// <summary>Sets an attribute of an element, adding it when the element does not have it.</summary>
    /// <param name="name">The name.</param>
    /// <param name="value">The value.</param>
    internal void SetAttribute(string name, string? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(name);
        if (Kind != HtmlNodeKind.Element)
        {
            return;
        }

        var index = IndexOfAttribute(name);
        if (index >= 0)
        {
            _attributes![index].Value = value ?? string.Empty;
            return;
        }

        var added = Namespace == HtmlNamespaceKind.Html ? HtmlName.GetLower(name) : HtmlName.Get(name);
        _attributes = [.. AttributeSpan, new(added, value ?? string.Empty)];
    }

    /// <summary>Removes an attribute.</summary>
    /// <param name="name">The name.</param>
    internal void RemoveAttribute(string name)
    {
        var index = IndexOfAttribute(name);
        if (index < 0)
        {
            return;
        }

        var attributes = AttributeSpan;
        _attributes = attributes.Length == 1 ? null : [.. attributes[..index], .. attributes[(index + 1)..]];
    }

    /// <summary>Adds the attributes of a tag that the element does not have, as a repeated html or body tag does.</summary>
    /// <param name="attributes">The attributes of the tag.</param>
    internal void AddMissingAttributes(List<HtmlAttribute>? attributes)
    {
        if (attributes is null)
        {
            return;
        }

        var names = new HashSet<string>(StringComparer.Ordinal);
        var all = new List<HtmlAttribute>(AttributeSpan.Length + attributes.Count);
        foreach (var attribute in AttributeSpan)
        {
            _ = names.Add(attribute.Name);
            all.Add(attribute);
        }

        foreach (var attribute in attributes)
        {
            if (names.Add(attribute.Name))
            {
                all.Add(attribute);
            }
        }

        if (all.Count > AttributeSpan.Length)
        {
            _attributes = [.. all];
        }
    }

    /// <summary>Copies the attributes.</summary>
    /// <returns>The copy, or <see langword="null"/> when there are none.</returns>
    internal HtmlAttribute[]? CopyAttributes()
    {
        if (_attributes is not { } attributes)
        {
            return null;
        }

        var copy = new HtmlAttribute[attributes.Length];
        for (var index = 0; index < copy.Length; index++)
        {
            copy[index] = attributes[index].Copy();
        }

        return copy;
    }

    /// <summary>Finds an attribute.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The position, or -1.</returns>
    private int IndexOfAttribute(string name)
    {
        var attributes = AttributeSpan;
        var ignoreCase = Namespace == HtmlNamespaceKind.Html;
        for (var index = 0; index < attributes.Length; index++)
        {
            if (HtmlAscii.NameEquals(attributes[index].Name, name, ignoreCase))
            {
                return index;
            }
        }

        return -1;
    }
}
