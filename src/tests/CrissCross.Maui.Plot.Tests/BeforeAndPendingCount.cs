// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>RefreshFromAnotherThreadIsDispatched</c> and the tests like it compare: before and pending count.</summary>
/// <param name="Before">The before.</param>
/// <param name="PendingCount">The pending count.</param>
[System.Diagnostics.DebuggerDisplay("BeforeAndPendingCount: {ToString(),nq}")]
internal readonly record struct BeforeAndPendingCount(int Before, int PendingCount);
