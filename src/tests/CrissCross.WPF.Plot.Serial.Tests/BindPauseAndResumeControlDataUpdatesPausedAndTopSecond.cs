// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>BindPauseAndResumeControlDataUpdates</c> and the tests like it compare: paused and top.</summary>
/// <param name="Paused">The paused.</param>
/// <param name="Top">The top.</param>
[System.Diagnostics.DebuggerDisplay("BindPauseAndResumeControlDataUpdatesPausedAndTopSecond: {ToString(),nq}")]
internal readonly record struct BindPauseAndResumeControlDataUpdatesPausedAndTopSecond(double Paused, double Top);
