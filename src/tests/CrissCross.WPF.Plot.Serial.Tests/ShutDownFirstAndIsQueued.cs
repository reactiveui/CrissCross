// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>RefreshWhenTheDispatcherShutsDownLeavesNothingWaiting</c> and the tests like it compare: shut down first and is queued.</summary>
/// <param name="ShutDownFirst">The shut down first.</param>
/// <param name="IsQueued">The is queued.</param>
[System.Diagnostics.DebuggerDisplay("ShutDownFirstAndIsQueued: {ToString(),nq}")]
internal readonly record struct ShutDownFirstAndIsQueued(bool ShutDownFirst, bool IsQueued);
