// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>FollowForgetsARedrawThatIsDropped</c> and the tests like it compare: taken, is waiting and not is queued.</summary>
/// <param name="Taken">The taken.</param>
/// <param name="IsWaiting">The is waiting.</param>
/// <param name="NotIsQueued">The not is queued.</param>
[System.Diagnostics.DebuggerDisplay("FollowForgetsARedrawThatIsDroppedObservation: {ToString(),nq}")]
internal readonly record struct FollowForgetsARedrawThatIsDroppedObservation(bool Taken, bool IsWaiting, bool NotIsQueued);
