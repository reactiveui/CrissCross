// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>PastTheLastDateThePointerStillWorks</c> and the tests like it compare: markers, has tip and moved.</summary>
/// <param name="Markers">The markers.</param>
/// <param name="HasTip">The has tip.</param>
/// <param name="Moved">The moved.</param>
[System.Diagnostics.DebuggerDisplay("MarkersHasTipAndMoved: {ToString(),nq}")]
internal readonly record struct MarkersHasTipAndMoved(int Markers, bool HasTip, double Moved);
