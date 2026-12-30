// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>WindowShowAndCloseReleasesSources</c> and the tests like it compare: active and remaining.</summary>
/// <param name="Active">The active.</param>
/// <param name="Remaining">The remaining.</param>
[System.Diagnostics.DebuggerDisplay("ActiveAndRemaining: {ToString(),nq}")]
internal readonly record struct ActiveAndRemaining(int Active, int Remaining);
