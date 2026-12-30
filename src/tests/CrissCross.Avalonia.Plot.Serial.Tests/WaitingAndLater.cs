// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>RefreshWhileTheUiThreadIsBusyQueuesOneRedraw</c> and the tests like it compare: waiting and later.</summary>
/// <param name="Waiting">The waiting.</param>
/// <param name="Later">The later.</param>
[System.Diagnostics.DebuggerDisplay("WaitingAndLater: {ToString(),nq}")]
internal readonly record struct WaitingAndLater(long Waiting, long Later);
