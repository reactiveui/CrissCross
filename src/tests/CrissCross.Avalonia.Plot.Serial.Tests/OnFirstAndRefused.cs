// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>InitializeGenericPlotLinesChecksItsElements</c> and the tests like it compare: on first and refused.</summary>
/// <param name="OnFirst">The on first.</param>
/// <param name="Refused">The refused.</param>
[System.Diagnostics.DebuggerDisplay("OnFirstAndRefused: {ToString(),nq}")]
internal readonly record struct OnFirstAndRefused(bool OnFirst, bool Refused);
