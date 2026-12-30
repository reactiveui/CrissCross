// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls.Documents;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Grid = CrissCross.Reactive.Avalonia.UI.Controls.Grid;
#else
using CrissCross.Avalonia.UI.Controls;
using Grid = CrissCross.Avalonia.UI.Controls.Grid;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box document rendering tests share.</summary>
internal static class RichTextBoxDocumentRenderingFixtures
{
    /// <summary>Finds the fixture segment without allocating an enumeration pipeline.</summary>
    /// <param name="document">The document fixture.</param>
    /// <param name="predicate">The matching condition.</param>
    /// <returns>The matching segment.</returns>
    /// <exception cref="InvalidOperationException">No parsed segment matches the predicate.</exception>
    internal static TextSegment FindSegment(FlowDocument document, Func<TextSegment, bool> predicate)
    {
        foreach (var segment in document.Segments)
        {
            if (predicate(segment))
            {
                return segment;
            }
        }

        throw new InvalidOperationException("The fixture segment was not parsed.");
    }

    /// <summary>Finds the inline object used by a fixture.</summary>
    /// <param name="presenter">The fixture presenter.</param>
    /// <returns>The inline container.</returns>
    /// <exception cref="InvalidOperationException">The presenter rendered no inline object.</exception>
    internal static InlineUIContainer FindInlineContainer(FormattedTextPresenter presenter)
    {
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is InlineUIContainer container)
            {
                return container;
            }
        }

        throw new InvalidOperationException("The inline object was not rendered.");
    }

    /// <summary>Counts inline controls in a fixture.</summary>
    /// <param name="presenter">The fixture presenter.</param>
    /// <returns>The number of inline controls.</returns>
    internal static int CountInlineContainers(FormattedTextPresenter presenter)
    {
        var count = 0;
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is InlineUIContainer)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Collects generated markers from a list fixture.</summary>
    /// <param name="document">The document fixture.</param>
    /// <returns>The generated marker segments.</returns>
    internal static List<TextSegment> FindListMarkers(FlowDocument document)
    {
        var markers = new List<TextSegment>();
        foreach (var segment in document.Segments)
        {
            if (segment.ListMarker is not null)
            {
                markers.Add(segment);
            }
        }

        return markers;
    }
}
