// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.TextInput;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using AvaloniaWindow = Avalonia.Controls.Window;
using Grid = Avalonia.Controls.Grid;
using ScrollViewer = Avalonia.Controls.ScrollViewer;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box input method tests share.</summary>
internal static class RichTextBoxInputMethodFixtures
{
    /// <summary>The nominal paper width used by the fixture.</summary>
    internal const double PaperWidth = 794;

    /// <summary>The viewport width used by the fixture.</summary>
    internal const double ViewportWidth = 800;

    /// <summary>The viewport height used by the fixture.</summary>
    internal const double ViewportHeight = 200;

    /// <summary>The vertical scroll offset and narrow composition sheet width.</summary>
    internal const double ScrollDistance = 100;

    /// <summary>The narrow composition sheet height.</summary>
    internal const double CompositionSheetHeight = 45;

    /// <summary>The composition sheet padding.</summary>
    internal const double CompositionPadding = 5;

    /// <summary>The repeated text count used to force wrapping and scrolling.</summary>
    internal const int RepeatedTextCount = 20;

    /// <summary>The pending character font size.</summary>
    internal const double CompositionFontSize = 30;

    /// <summary>The tolerance used when comparing the measured composition font size.</summary>
    internal const double FontSizeComparisonTolerance = 1E-10D;

    /// <summary>The rich document fixture used by composition tests.</summary>
    internal const string RichTextHtml = "<b>abc</b>";

    /// <summary>The insertion offset after both preedit characters.</summary>
    internal const int CompositionEndOffset = 2;

    /// <summary>The UTF-16 offset after the supplementary-plane character in the fixture text.</summary>
    internal const int EmojiSelectionStart = 3;

    /// <summary>Raises the same client request used by Avalonia's platform input manager.</summary>
    /// <param name="editor">The paper editor.</param>
    /// <returns>The completed request.</returns>
    internal static TextInputMethodClientRequestedEventArgs Request(RichTextBox editor)
    {
        var request = new TextInputMethodClientRequestedEventArgs { RoutedEvent = InputElement.TextInputMethodClientRequestedEvent };
        editor.RaiseEvent(request);
        return request;
    }

    /// <summary>Measures and arranges the transient paper document.</summary>
    /// <param name="surface">The paper surface.</param>
    internal static void Arrange(PagedDocumentPresenter surface)
    {
        surface.Measure(new(PaperWidth, double.PositiveInfinity));
        surface.Arrange(new(0, 0, PaperWidth, surface.DesiredSize.Height));
    }

    /// <summary>Checks whether a document contains the pending character at the selected font size.</summary>
    /// <param name="segments">The document segments.</param>
    /// <returns><see langword="true"/> when the pending character has the expected size.</returns>
    internal static bool HasCompositionSegment(IReadOnlyList<TextSegment> segments)
    {
        foreach (var segment in segments)
        {
            if (segment.FontSize.HasValue
                && Math.Abs(segment.FontSize.Value - CompositionFontSize) <= FontSizeComparisonTolerance
                && segment.Text.Contains("\u65E5", StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Checks whether the document contains a bold text segment.</summary>
    /// <param name="segments">The document segments.</param>
    /// <returns><see langword="true"/> when a bold segment exists.</returns>
    internal static bool HasBoldSegment(IReadOnlyList<TextSegment> segments)
    {
        foreach (var segment in segments)
        {
            if (segment.IsBold)
            {
                return true;
            }
        }

        return false;
    }
}
