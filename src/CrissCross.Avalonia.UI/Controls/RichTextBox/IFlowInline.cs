// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A piece of the content of a paragraph in a flow document.</summary>
public interface IFlowInline
{
    /// <summary>Gets or sets the font weight.</summary>
    FontWeight FontWeight { get; set; }

    /// <summary>Gets or sets the font style.</summary>
    FontStyle FontStyle { get; set; }

    /// <summary>Gets the text decorations.</summary>
    TextDecorationCollection TextDecorations { get; }

    /// <summary>Gets or sets the foreground brush.</summary>
    IBrush? Foreground { get; set; }

    /// <summary>Gets or sets the background brush.</summary>
    IBrush? Background { get; set; }

    /// <summary>Gets or sets the font family.</summary>
    FontFamily? FontFamily { get; set; }

    /// <summary>Gets or sets the font size.</summary>
    double? FontSize { get; set; }
}
