// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ResetReplacesThePlot</c> and the tests like it compare: is kept, is new, is owned and count.</summary>
/// <param name="IsKept">The is kept.</param>
/// <param name="IsNew">The is new.</param>
/// <param name="IsOwned">The is owned.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("ResetReplacesThePlotObservation: {ToString(),nq}")]
internal readonly record struct ResetReplacesThePlotObservation(bool IsKept, bool IsNew, bool IsOwned, int Count);
