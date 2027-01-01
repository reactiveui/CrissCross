// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What only a link, picture, table or list item has. Most segments are plain text, and have none of it.</summary>
/// <param name="HyperlinkNavigationUri">The navigation address of a hyperlink.</param>
/// <param name="HyperlinkTarget">The target frame of a hyperlink.</param>
/// <param name="Table">The table that occupies the segment.</param>
/// <param name="ListMarker">The generated list marker.</param>
/// <param name="ImageSource">The source of an image.</param>
/// <param name="ImageAlternativeText">The accessible description of an image.</param>
/// <param name="ImageWidth">The image width in device independent pixels.</param>
/// <param name="ImageHeight">The image height in device independent pixels.</param>
internal sealed record TextSegmentDetails(
    string? HyperlinkNavigationUri = null,
    string? HyperlinkTarget = null,
    RichTextTable? Table = null,
    string? ListMarker = null,
    string? ImageSource = null,
    string? ImageAlternativeText = null,
    double? ImageWidth = null,
    double? ImageHeight = null)
{
    /// <summary>Gets the details of a segment that has none.</summary>
    internal static TextSegmentDetails None { get; } = new();
}
