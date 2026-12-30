// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ControlSamples</c> and the tests like it compare: name, x and y.</summary>
/// <param name="Name">The name.</param>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
[System.Diagnostics.DebuggerDisplay("NameXAndY: {ToString(),nq}")]
internal readonly record struct NameXAndY(string? Name, double[]? X, double[]? Y);
