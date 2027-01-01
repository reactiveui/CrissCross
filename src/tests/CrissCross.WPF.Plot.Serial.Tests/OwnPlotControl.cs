// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using SkiaSharp;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>A plot control as a user of the library writes one, which counts its redraws.</summary>
internal sealed class OwnPlotControl : WpfPlotBase
{
    /// <inheritdoc/>
    public override GRContext? GRContext => null;

    /// <summary>Gets the drawing element.</summary>
    internal Border Element { get; } = new();

    /// <summary>Gets the number of redraws.</summary>
    internal int Refreshes { get; private set; }

    /// <inheritdoc/>
    protected override FrameworkElement PlotFrameworkElement => Element;

    /// <inheritdoc/>
    public override void Refresh() => Refreshes++;
}
