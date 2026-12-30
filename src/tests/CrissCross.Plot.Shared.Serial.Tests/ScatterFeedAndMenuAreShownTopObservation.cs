// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ScatterFeedAndMenuAreShown</c> and the tests like it compare: top, is on axis, is replaced and is disposed.</summary>
/// <param name="Top">The top.</param>
/// <param name="IsOnAxis">The is on axis.</param>
/// <param name="IsReplaced">The is replaced.</param>
/// <param name="IsDisposed">The is disposed.</param>
[System.Diagnostics.DebuggerDisplay("ScatterFeedAndMenuAreShownTopObservation: {ToString(),nq}")]
internal readonly record struct ScatterFeedAndMenuAreShownTopObservation(double Top, bool IsOnAxis, bool IsReplaced, bool IsDisposed);
