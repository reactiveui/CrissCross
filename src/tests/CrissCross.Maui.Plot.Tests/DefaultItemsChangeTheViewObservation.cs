// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>DefaultItemsChangeTheView</c> and the tests like it compare: start, in, out and reset.</summary>
/// <param name="Start">The start.</param>
/// <param name="In">The in.</param>
/// <param name="Out">The out.</param>
/// <param name="Reset">The reset.</param>
[System.Diagnostics.DebuggerDisplay("DefaultItemsChangeTheViewObservation: {ToString(),nq}")]
internal readonly record struct DefaultItemsChangeTheViewObservation(double Start, double In, double Out, double Reset);
