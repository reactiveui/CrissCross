// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>WindowDetachAndReattachReplaysSources</c> and the tests like it compare: initial count, detached count and restored count.</summary>
/// <param name="InitialCount">The initial count.</param>
/// <param name="DetachedCount">The detached count.</param>
/// <param name="RestoredCount">The restored count.</param>
[System.Diagnostics.DebuggerDisplay("InitialCountDetachedCountAndRestoredCount: {ToString(),nq}")]
internal readonly record struct InitialCountDetachedCountAndRestoredCount(int InitialCount, int DetachedCount, int RestoredCount);
