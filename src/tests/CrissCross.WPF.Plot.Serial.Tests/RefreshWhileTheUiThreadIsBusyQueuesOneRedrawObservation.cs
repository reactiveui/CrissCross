// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>RefreshWhileTheUiThreadIsBusyQueuesOneRedraw</c> and the tests like it compare: waiting and read result.</summary>
/// <param name="Waiting">The waiting.</param>
/// <param name="ReadResult">The read result.</param>
[System.Diagnostics.DebuggerDisplay("RefreshWhileTheUiThreadIsBusyQueuesOneRedrawObservation: {ToString(),nq}")]
internal readonly record struct RefreshWhileTheUiThreadIsBusyQueuesOneRedrawObservation(int Waiting, int ReadResult);
