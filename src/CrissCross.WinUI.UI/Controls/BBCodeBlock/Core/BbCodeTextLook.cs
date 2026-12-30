// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.UI.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>The look that a block gives its own text. A missing value keeps the look of the content.</summary>
internal readonly record struct BbCodeTextLook
{
    /// <summary>Gets the font size.</summary>
    internal double? FontSize { get; init; }

    /// <summary>Gets the font weight.</summary>
    internal FontWeight? FontWeight { get; init; }

    /// <summary>Gets the text color.</summary>
    internal Brush? Foreground { get; init; }

    /// <summary>Gets the alignment of the text.</summary>
    internal TextAlignment? Alignment { get; init; }

    /// <summary>Gets a value indicating whether the text cannot be selected.</summary>
    internal bool IsSelectionOff { get; init; }
}
