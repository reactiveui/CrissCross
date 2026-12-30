// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>AddWithAxis</c> and the tests like it compare: fast, slow and signal.</summary>
/// <param name="Fast">The fast.</param>
/// <param name="Slow">The slow.</param>
/// <param name="Signal">The signal.</param>
[System.Diagnostics.DebuggerDisplay("FastSlowAndSignal: {ToString(),nq}")]
internal readonly record struct FastSlowAndSignal(int Fast, int Slow, int Signal);
