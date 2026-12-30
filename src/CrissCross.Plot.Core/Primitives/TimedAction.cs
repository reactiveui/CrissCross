// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>A step of a render and how long it took.</summary>
/// <param name="ActionName">The name of the render action.</param>
/// <param name="Duration">The time the action took.</param>
[System.Diagnostics.DebuggerDisplay("TimedAction: {ActionName} {Duration}")]
public readonly record struct TimedAction(string ActionName, TimeSpan Duration);
