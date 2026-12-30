// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ChartModel</c> and the tests like it compare: label and visible.</summary>
/// <param name="Label">The label.</param>
/// <param name="Visible">The visible.</param>
[System.Diagnostics.DebuggerDisplay("LabelAndVisible: {ToString(),nq}")]
internal readonly record struct LabelAndVisible(string Label, bool Visible);
