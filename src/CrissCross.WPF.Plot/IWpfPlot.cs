// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Windows;
using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>An interactive WPF plot control.</summary>
public interface IWpfPlot : IPlotControl
{
    /// <summary>Gets the element that is the control itself, which menus open over and which takes keyboard focus.</summary>
    FrameworkElement Host { get; }

    /// <summary>Gets the element that owns the drawing surface.</summary>
    /// <exception cref="InvalidOperationException">The control has no drawing surface yet.</exception>
    FrameworkElement Surface { get; }

    /// <summary>Gets the mouse position relative to the plot drawing surface.</summary>
    /// <param name="e">The mouse event arguments.</param>
    /// <returns>The mouse position in plot pixels.</returns>
    Pixel GetPlotPixelPosition(MouseEventArgs e);

    /// <summary>Gets the current mouse position relative to the plot drawing surface.</summary>
    /// <returns>The mouse position in plot pixels.</returns>
    Pixel GetCurrentPlotPixelPosition();
}
