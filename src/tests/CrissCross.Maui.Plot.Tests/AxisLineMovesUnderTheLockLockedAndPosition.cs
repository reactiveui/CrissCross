// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>AxisLineMovesUnderTheLock</c> and the tests like it compare: locked and position.</summary>
/// <param name="Locked">The locked.</param>
/// <param name="Position">The position.</param>
[System.Diagnostics.DebuggerDisplay("AxisLineMovesUnderTheLockLockedAndPosition: {ToString(),nq}")]
internal readonly record struct AxisLineMovesUnderTheLockLockedAndPosition(bool Locked, double Position);
