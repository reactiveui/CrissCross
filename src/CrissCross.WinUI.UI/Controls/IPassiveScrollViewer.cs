// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A viewer that scrolls its content and can pass the wheel to its parent.</summary>
public interface IPassiveScrollViewer
{
    /// <summary>Gets or sets a value indicating whether the wheel scrolls the parent at the end of the content.</summary>
    bool IsScrollSpillEnabled { get; set; }

    /// <summary>Gets or sets when the vertical scroll bar is shown.</summary>
    ScrollBarVisibility VerticalScrollBarVisibility { get; set; }

    /// <summary>Gets or sets when the horizontal scroll bar is shown.</summary>
    ScrollBarVisibility HorizontalScrollBarVisibility { get; set; }

    /// <summary>Gets or sets how the content scrolls vertically.</summary>
    ScrollMode VerticalScrollMode { get; set; }

    /// <summary>Gets or sets how the content scrolls horizontally.</summary>
    ScrollMode HorizontalScrollMode { get; set; }

    /// <summary>Gets whether the vertical scroll bar is needed now.</summary>
    Visibility ComputedVerticalScrollBarVisibility { get; }

    /// <summary>Gets whether the horizontal scroll bar is needed now.</summary>
    Visibility ComputedHorizontalScrollBarVisibility { get; }

    /// <summary>Gets the vertical offset of the content.</summary>
    double VerticalOffset { get; }

    /// <summary>Gets the horizontal offset of the content.</summary>
    double HorizontalOffset { get; }

    /// <summary>Gets the scrollable height of the content.</summary>
    double ScrollableHeight { get; }

    /// <summary>Gets the scrollable width of the content.</summary>
    double ScrollableWidth { get; }

    /// <summary>Gets the viewport height of the content.</summary>
    double ViewportHeight { get; }

    /// <summary>Gets the viewport width of the content.</summary>
    double ViewportWidth { get; }

    /// <summary>Gets the extent height of the content.</summary>
    double ExtentHeight { get; }

    /// <summary>Gets the extent width of the content.</summary>
    double ExtentWidth { get; }

    /// <summary>Scrolls to a vertical offset.</summary>
    /// <param name="offset">The offset.</param>
    void ScrollToVerticalOffset(double offset);

    /// <summary>Scrolls to a horizontal offset.</summary>
    /// <param name="offset">The offset.</param>
    void ScrollToHorizontalOffset(double offset);

    /// <summary>Scrolls to the offsets.</summary>
    /// <param name="horizontalOffset">The horizontal offset, or null to keep it.</param>
    /// <param name="verticalOffset">The vertical offset, or null to keep it.</param>
    /// <param name="disableAnimation">Whether to move without an animation.</param>
    /// <returns>True when the view starts to change.</returns>
    bool ChangeView(double? horizontalOffset, double? verticalOffset, bool disableAnimation);

    /// <summary>Scrolls to the top.</summary>
    void ScrollToTop();

    /// <summary>Scrolls to the bottom.</summary>
    void ScrollToBottom();

    /// <summary>Scrolls to the left end.</summary>
    void ScrollToLeftEnd();

    /// <summary>Scrolls to the right end.</summary>
    void ScrollToRightEnd();

    /// <summary>Scrolls to the top left corner.</summary>
    void ScrollToHome();

    /// <summary>Scrolls to the bottom right corner.</summary>
    void ScrollToEnd();

    /// <summary>Scrolls up by one line.</summary>
    void LineUp();

    /// <summary>Scrolls down by one line.</summary>
    void LineDown();

    /// <summary>Scrolls left by one line.</summary>
    void LineLeft();

    /// <summary>Scrolls right by one line.</summary>
    void LineRight();

    /// <summary>Scrolls up by one viewport.</summary>
    void PageUp();

    /// <summary>Scrolls down by one viewport.</summary>
    void PageDown();

    /// <summary>Scrolls left by one viewport.</summary>
    void PageLeft();

    /// <summary>Scrolls right by one viewport.</summary>
    void PageRight();
}
