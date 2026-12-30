// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>TouchDragCrosshairChangesPositionAndReleasesLock</c> and the tests like it compare: handled, moved, position and locked.</summary>
/// <param name="Handled">The handled.</param>
/// <param name="Moved">The moved.</param>
/// <param name="Position">The position.</param>
/// <param name="Locked">The locked.</param>
[System.Diagnostics.DebuggerDisplay("TouchDragCrosshairChangesPositionAndReleasesLockObservation: {ToString(),nq}")]
internal readonly record struct TouchDragCrosshairChangesPositionAndReleasesLockObservation(bool Handled, bool Moved, double Position, bool Locked);
