// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The lowest and highest of some values.</summary>
/// <param name="Low">The lowest value.</param>
/// <param name="High">The highest value.</param>
[System.Diagnostics.DebuggerDisplay("ValueLimits: {Low}")]
internal readonly record struct ValueLimits(double Low, double High);
