// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>PointerValuesAreSwitchedForSignals</c> and the tests like it compare: line and feeds.</summary>
/// <param name="Line">The line.</param>
/// <param name="Feeds">The feeds.</param>
[System.Diagnostics.DebuggerDisplay("LineAndFeeds: {ToString(),nq}")]
internal readonly record struct LineAndFeeds(bool Line, LineAndFeedsSignalShownAndLineShown Feeds);
