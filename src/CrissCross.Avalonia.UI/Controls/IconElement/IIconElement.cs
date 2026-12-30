// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A control that draws an icon. Implement it on a control to use it wherever an icon is accepted.</summary>
public interface IIconElement
{
    /// <summary>Gets or sets the brush used to draw the icon.</summary>
    IBrush? Foreground { get; set; }
}
