// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box structure tests share.</summary>
internal static class RichTextBoxStructureFixtures
{
    /// <summary>The page width value used by these tests.</summary>
    internal const double PageWidth = 400;

    /// <summary>The page height value used by these tests.</summary>
    internal const double PageHeight = 500;

    /// <summary>The page padding value used by these tests.</summary>
    internal const double PagePadding = 30;

    /// <summary>The available width value used by these tests.</summary>
    internal const double AvailableWidth = 800;

    /// <summary>The first page index value used by these tests.</summary>
    internal const int FirstPageIndex = 0;

    /// <summary>The first page count value used by these tests.</summary>
    internal const int FirstPageCount = 1;

    /// <summary>The two pages value used by these tests.</summary>
    internal const int TwoPages = 2;

    /// <summary>The header position value used by these tests.</summary>
    internal const int HeaderPosition = 100;

    /// <summary>The world start value used by these tests.</summary>
    internal const int WorldStart = 6;

    /// <summary>The world length value used by these tests.</summary>
    internal const int WorldLength = 5;

    /// <summary>The old text length value used by these tests.</summary>
    internal const int OldTextLength = 3;

    /// <summary>The review text length value used by these tests.</summary>
    internal const int ReviewTextLength = 6;

    /// <summary>The body text length value used by these tests.</summary>
    internal const int BodyTextLength = 4;

    /// <summary>The section page width value used by these tests.</summary>
    internal const double SectionPageWidth = 600;

    /// <summary>The section page height value used by these tests.</summary>
    internal const double SectionPageHeight = 300;

    /// <summary>The footnote page threshold value used by these tests.</summary>
    internal const double FootnotePageThreshold = 400;

    /// <summary>The edited footnote text value used by these tests.</summary>
    internal const string EditedFootnoteText = "Edited footnote";

    /// <summary>Creates a sheet presenter using the edited document.</summary>
    /// <param name="editor">The document owner.</param>
    /// <returns>The presenter.</returns>
    internal static PagedDocumentPresenter CreatePresenter(RichTextBox editor) => new() { Document = editor.Document, PageSize = new(PageWidth, PageHeight), PagePadding = new(PagePadding) };
}
