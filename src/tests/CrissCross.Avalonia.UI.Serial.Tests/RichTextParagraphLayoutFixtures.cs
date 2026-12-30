// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text paragraph layout tests share.</summary>
internal static class RichTextParagraphLayoutFixtures
{
    /// <summary>The available fixture paragraph width.</summary>
    internal const double ContentWidth = 240;

    /// <summary>The fixture page height.</summary>
    internal const double PageHeight = 90;

    /// <summary>The fixture page margin.</summary>
    internal const double PageMargin = 10;

    /// <summary>The fraction locating the middle of a caret.</summary>
    internal const double Half = 0.5;

    /// <summary>The repetition count producing a paragraph longer than one page.</summary>
    internal const int WordRepetitions = 20;

    /// <summary>Creates and arranges a rich presenter at the fixture width.</summary>
    /// <param name="html">The fixture document.</param>
    /// <returns>The measured presenter.</returns>
    internal static FormattedTextPresenter CreatePresenter(string html)
    {
        var document = new FlowDocument();
        document.SetText(html);
        var presenter = new FormattedTextPresenter { Document = document, TextWrapping = TextWrapping.Wrap };
        _ = presenter.MeasureDocument(ContentWidth);
        presenter.Arrange(new(presenter.DesiredSize));
        return presenter;
    }
}
