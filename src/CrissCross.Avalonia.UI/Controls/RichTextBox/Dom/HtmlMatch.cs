// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Which elements to find: those with a name, those with an attribute, or those with both.</summary>
/// <param name="Name">The element name, or <see langword="null"/> for any.</param>
/// <param name="Attribute">The attribute the element must have, or <see langword="null"/> for none.</param>
internal readonly record struct HtmlMatch(string? Name, string? Attribute = null)
{
    /// <summary>Determines whether a node is one of the elements.</summary>
    /// <param name="node">The node.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    internal bool Matches(HtmlNode node) =>
        node.IsElement
        && (Name is null || string.Equals(node.LocalName, Name, StringComparison.Ordinal))
        && (Attribute is null || node.HasAttribute(Attribute));
}
