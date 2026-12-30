// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Follows the tags of a document through its drawings and formulas, where a tag that ends with a slash closes its element at once.
/// Some elements of a drawing or formula hold HTML again. This only estimates how deeply a document nests before it is parsed.
/// </summary>
internal sealed class HtmlForeignContent
{
    /// <summary>The start tags that end a drawing or a formula, so the content after them is read as HTML again.</summary>
    private static readonly string[] Breakouts =
    [
        "b", "big", "blockquote", "body", "br", "center", "code", "dd", "div", "dl", "dt", "em", "embed", "h1", "h2", "h3", "h4", "h5", "h6", "head",
        "hr", "i", "img", "li", "listing", "menu", "meta", "nobr", "ol", "p", "pre", "ruby", "s", "small", "span", "strong", "strike", "sub", "sup",
        "table", "tt", "u", "ul", "var",
    ];

    /// <summary>The elements of a drawing or formula whose content is HTML.</summary>
    private static readonly string[] HtmlContainers = ["foreignobject", "desc", "title", "mi", "mo", "mn", "ms", "mtext", "annotation-xml"];

    /// <summary>The HTML elements that never stay open.</summary>
    private static readonly string[] VoidElements = ["area", "br", "col", "embed", "hr", "img", "input", "link", "meta", "source", "track", "wbr"];

    /// <summary>The elements open since the outermost drawing or formula began.</summary>
    private readonly List<OpenElement> _open = [];

    /// <summary>How an open element reads its content.</summary>
    private enum Kind
    {
        /// <summary>An element of a drawing or formula.</summary>
        Foreign = 0,

        /// <summary>An element of a drawing or formula whose content is HTML.</summary>
        Container = 1,

        /// <summary>An HTML element inside one of those.</summary>
        Html = 2,
    }

    /// <summary>Gets a value indicating whether the content here is read as part of a drawing or formula.</summary>
    internal bool IsForeign => _open.Count > 0 && _open[^1].Kind == Kind.Foreign;

    /// <summary>Follows a start or end tag.</summary>
    /// <param name="name">The tag name, in any case.</param>
    /// <param name="isEnd">Whether it is an end tag.</param>
    /// <param name="isEmpty">Whether the tag ends with a slash, which closes an element of a drawing or formula at once.</param>
    internal void Follow(ReadOnlySpan<char> name, bool isEnd, bool isEmpty)
    {
        var isRoot = name.Equals("svg", StringComparison.OrdinalIgnoreCase) || name.Equals("math", StringComparison.OrdinalIgnoreCase);
        if (_open.Count == 0 && !(isRoot && !isEnd))
        {
            return;
        }

        var element = name.ToString().ToLowerInvariant();
        if (isEnd)
        {
            Close(element);
            return;
        }

        if (IsForeign && Array.IndexOf(Breakouts, element) >= 0)
        {
            LeaveForeign();
        }

        Open(element, isRoot, isEmpty);
    }

    /// <summary>Opens the element of a start tag.</summary>
    /// <param name="name">The tag name in lower case.</param>
    /// <param name="isRoot">Whether it starts a drawing or formula.</param>
    /// <param name="isEmpty">Whether the tag ends with a slash.</param>
    private void Open(string name, bool isRoot, bool isEmpty)
    {
        if (isRoot || IsForeign)
        {
            if (!isEmpty)
            {
                _open.Add(new(name, Array.IndexOf(HtmlContainers, name) >= 0 ? Kind.Container : Kind.Foreign));
            }

            return;
        }

        // Nothing is open when a tag has just left the drawing.
        if (_open.Count == 0 || Array.IndexOf(VoidElements, name) >= 0)
        {
            return;
        }

        _open.Add(new(name, Kind.Html));
    }

    /// <summary>Closes elements until the open one is not part of a drawing or formula.</summary>
    private void LeaveForeign()
    {
        while (IsForeign)
        {
            _open.RemoveAt(_open.Count - 1);
        }
    }

    /// <summary>Closes the innermost element of a name, with those inside it. A tag that names no open element is ignored.</summary>
    /// <param name="name">The tag name in lower case.</param>
    private void Close(string name)
    {
        var index = _open.Count - 1;
        while (index >= 0 && _open[index].Name != name)
        {
            index--;
        }

        if (index < 0)
        {
            return;
        }

        _open.RemoveRange(index, _open.Count - index);
    }

    /// <summary>An element that is open inside a drawing or formula.</summary>
    /// <param name="Name">The tag name in lower case.</param>
    /// <param name="Kind">How it reads its content.</param>
    private readonly record struct OpenElement(string Name, Kind Kind);
}
