// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>Choose</c> and the tests like it compare: start and end.</summary>
/// <param name="Start">The start.</param>
/// <param name="End">The end.</param>
[System.Diagnostics.DebuggerDisplay("StartAndEnd: {ToString(),nq}")]
internal readonly record struct StartAndEnd(int Start, int End);
