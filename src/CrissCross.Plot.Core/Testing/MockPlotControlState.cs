// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Testing;

/// <summary>What a mock control holds and has been asked to do.</summary>
/// <param name="Plot">The plot shown.</param>
/// <param name="RefreshCount">The number of refreshes.</param>
/// <param name="ContextMenuLaunchCount">The number of times the menu was shown.</param>
internal readonly record struct MockPlotControlState(Plot Plot, int RefreshCount, int ContextMenuLaunchCount);
