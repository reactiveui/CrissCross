// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>SignalUIPropertyTests</c> and the tests like it compare: offsets and paused.</summary>
/// <param name="Offsets">The offsets.</param>
/// <param name="Paused">The paused.</param>
[System.Diagnostics.DebuggerDisplay("OffsetsAndPaused: {ToString(),nq}")]
internal readonly record struct OffsetsAndPaused(int[] Offsets, bool Paused);
