// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DisplayScaleFollowsTheParent</c> and the tests like it compare: alone, inside and scale factor.</summary>
/// <param name="Alone">The alone.</param>
/// <param name="Inside">The inside.</param>
/// <param name="ScaleFactor">The scale factor.</param>
[System.Diagnostics.DebuggerDisplay("AloneInsideAndScaleFactor: {ToString(),nq}")]
internal readonly record struct AloneInsideAndScaleFactor(float Alone, float Inside, double ScaleFactor);
