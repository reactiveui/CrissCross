// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>RefreshPostsWhenNeeded</c> and the tests like it compare: direct and queued.</summary>
/// <param name="Direct">The direct.</param>
/// <param name="Queued">The queued.</param>
[System.Diagnostics.DebuggerDisplay("DirectAndQueued: {ToString(),nq}")]
internal readonly record struct DirectAndQueued(int Direct, int Queued);
