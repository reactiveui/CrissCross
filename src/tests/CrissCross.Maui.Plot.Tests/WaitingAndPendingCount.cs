// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>RefreshWhileTheUiThreadIsBusyQueuesOneRedraw</c> and the tests like it compare: waiting and pending count.</summary>
/// <param name="Waiting">The waiting.</param>
/// <param name="PendingCount">The pending count.</param>
[System.Diagnostics.DebuggerDisplay("WaitingAndPendingCount: {ToString(),nq}")]
internal readonly record struct WaitingAndPendingCount(int Waiting, int PendingCount);
