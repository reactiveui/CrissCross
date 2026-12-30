// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>A plot control and the redraw it queues for other threads.</summary>
/// <param name="Plot">The control.</param>
/// <param name="Redraw">The queued redraw of the control.</param>
internal readonly record struct RefreshTarget(IWpfPlot Plot, PendingRedraw Redraw);
