// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using NativeStackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>
/// Stacks the content of a block that holds other blocks: stretches of text, and between them the blocks as panel children.
/// A block that is hosted inside the text of another block would make WinUI take twice as long to remove for each level.
/// </summary>
internal sealed class BbCodeFlow
{
    /// <summary>The tags with their own look that surround the current position, outermost first.</summary>
    private readonly List<Func<Span>> _formats = [];

    /// <summary>The inline collections of the current text: its paragraph, then one for each format applied so far.</summary>
    private readonly List<InlineCollection> _open = [];

    /// <summary>Creates an empty text element with one paragraph.</summary>
    private readonly Func<RichTextBlock> _createText;

    /// <summary>Initializes a new instance of the <see cref="BbCodeFlow"/> class.</summary>
    /// <param name="createText">Creates an empty text element with one paragraph.</param>
    internal BbCodeFlow(Func<RichTextBlock> createText) => _createText = createText;

    /// <summary>Gets the panel that holds the content.</summary>
    internal NativeStackPanel Panel { get; } = new();

    /// <summary>Gets where the next inline goes, starting a new stretch of text after a block.</summary>
    /// <returns>The inline collection.</returns>
    internal InlineCollection GetInlines()
    {
        if (_open.Count == 0)
        {
            var text = _createText();
            Panel.Children.Add(text);
            _open.Add(((Paragraph)text.Blocks[0]).Inlines);
        }

        while (_open.Count <= _formats.Count)
        {
            var span = _formats[_open.Count - 1]();
            _open[^1].Add(span);
            _open.Add(span.Inlines);
        }

        return _open[^1];
    }

    /// <summary>Adds a block below the text so far.</summary>
    /// <param name="block">The block.</param>
    internal void AddBlock(UIElement block)
    {
        Panel.Children.Add(block);
        _open.Clear();
    }

    /// <summary>Applies a look to the text that follows.</summary>
    /// <param name="createSpan">Creates a span with the look.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Push(Func<Span> createSpan) => _formats.Add(createSpan);

    /// <summary>Ends the look that was applied last.</summary>
    internal void Pop()
    {
        _formats.RemoveAt(_formats.Count - 1);
        if (_open.Count > _formats.Count + 1)
        {
            _open.RemoveAt(_open.Count - 1);
        }
    }
}
