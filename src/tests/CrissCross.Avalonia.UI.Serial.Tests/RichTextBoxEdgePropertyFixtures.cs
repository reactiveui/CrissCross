// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Input.TextInput;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using MenuItem = Avalonia.Controls.MenuItem;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box edge tests share.</summary>
internal static class RichTextBoxEdgePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 500;

    /// <summary>The largest colour channel.</summary>
    internal const int Full = 255;

    /// <summary>A percentage which is all of a channel.</summary>
    internal const int WholePercent = 100;

    /// <summary>A height, a width or a count which is more than none.</summary>
    internal const int Some = 10;

    /// <summary>The dots per inch of a screen.</summary>
    internal const int Dpi = 96;

    /// <summary>An edit mode which has no name.</summary>
    internal const int UnknownMode = 99;

    /// <summary>The page variant of a first page.</summary>
    internal const string FirstPage = "first";

    /// <summary>A link with text on both sides of it.</summary>
    internal const string Linked = "<p>a <a href='https://example.com/'>link</a> b</p>";

    /// <summary>Gets the headers of the context menu, and no header.</summary>
    internal static IReadOnlyList<string?> Headers =>
    [
        null, "Bold", "Italic", "Underline", "Strikethrough", "Superscript", "Subscript", "Clear Formatting", "Font", "Font Size", "Text Color",
        "Highlight", "Align", "Bulleted List", "Numbered List", "Increase Indent", "Decrease Indent", "Undo", "Redo", "Cut", "Copy", "Paste",
        "Paste as Plain Text", "Delete", "Select All", "Insert Image", "Link", "Hyperlink", "Insert Table", "Paragraph",
    ];

    /// <summary>Gets the letters of a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The characters that are not space.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static string Words(string text) =>string.Concat(text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Gets the names and nesting of the elements of a document, without its spans.</summary>
    /// <param name="html">The document.</param>
    /// <returns>The elements in order, each with its depth.</returns>
    internal static string Shape(string html)
    {
        var shape = new System.Text.StringBuilder();
        foreach (var element in HtmlDocumentParser.Parse(html).Body!.QuerySelectorAll(":not(span)"))
        {
            var depth = 0;
            for (var parent = element.ParentElement; parent is not null; parent = parent.ParentElement)
            {
                depth += parent.LocalName == "span" ? 0 : 1;
            }

            _ = shape.Append(element.LocalName).Append(depth).Append(';');
        }

        return shape.ToString();
    }

    /// <summary>Removes the hyperlink at the selection start, if there is one.</summary>
    /// <param name="editor">The editor.</param>
    /// <returns><see langword="true"/> when the editor took the request.</returns>
    internal static bool TryRemoveHyperlink(RichTextBox editor)
    {
        try
        {
            editor.RemoveHyperlink();
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    /// <summary>Gets whether the character at an offset belongs to a link.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="offset">The offset.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool IsLinked(RichTextBox editor, int offset)
    {
        foreach (var segment in editor.Document.Segments)
        {
            if (offset >= segment.StartIndex && offset < segment.EndIndex && segment.HyperlinkNavigationUri is not null)
            {
                return true;
            }
        }

        return false;
    }
}
