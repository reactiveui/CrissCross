// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>BindStaticDisplayWindowEditRedrawsImmediately</c> and the tests like it compare: left, right and restored left.</summary>
/// <param name="Left">The left.</param>
/// <param name="Right">The right.</param>
/// <param name="RestoredLeft">The restored left.</param>
[System.Diagnostics.DebuggerDisplay("BindStaticDisplayWindowEditRedrawsImmediatelyLeftRightAndRestoredLeftSecond: {ToString(),nq}")]
internal readonly record struct BindStaticDisplayWindowEditRedrawsImmediatelyLeftRightAndRestoredLeftSecond(double Left, double Right, double RestoredLeft);
