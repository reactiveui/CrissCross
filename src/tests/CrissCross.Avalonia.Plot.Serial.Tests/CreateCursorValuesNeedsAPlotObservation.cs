// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>
/// What <c>CreateCursorValuesNeedsAPlot</c> and the tests like it compare: first reference equals result, second reference equals result and is disposed.
/// </summary>
/// <param name="FirstReferenceEqualsResult">The first reference equals result.</param>
/// <param name="SecondReferenceEqualsResult">The second reference equals result.</param>
/// <param name="IsDisposed">The is disposed.</param>
[System.Diagnostics.DebuggerDisplay("CreateCursorValuesNeedsAPlotObservation: {ToString(),nq}")]
internal readonly record struct CreateCursorValuesNeedsAPlotObservation(bool FirstReferenceEqualsResult, bool SecondReferenceEqualsResult, bool IsDisposed);
