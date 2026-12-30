// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>LiveChartViewModelPropertyTests</c> and the tests like it compare: name and color.</summary>
/// <param name="Name">The name.</param>
/// <param name="Color">The color.</param>
[System.Diagnostics.DebuggerDisplay("NameAndColor: {ToString(),nq}")]
internal readonly record struct NameAndColor(string Name, string Color);
