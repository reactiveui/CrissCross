// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>HiddenReplacedAndShown</c> and the tests like it compare: is visible and fill color.</summary>
/// <param name="IsVisible">The is visible.</param>
/// <param name="FillColor">The fill color.</param>
[System.Diagnostics.DebuggerDisplay("HiddenReplacedAndShownIsVisibleAndFillColor: {ToString(),nq}")]
internal readonly record struct HiddenReplacedAndShownIsVisibleAndFillColor(bool IsVisible, Color FillColor);
