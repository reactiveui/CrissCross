// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>WpfPlotGLWithAnEmptyTemplateHasNoContext</c> and the tests like it compare: refused result and grcontext matches.</summary>
/// <param name="RefusedResult">The refused result.</param>
/// <param name="GRContextMatches">The grcontext matches.</param>
[System.Diagnostics.DebuggerDisplay("WpfPlotGLWithAnEmptyTemplateHasNoContextObservation: {ToString(),nq}")]
internal readonly record struct WpfPlotGLWithAnEmptyTemplateHasNoContextObservation(bool RefusedResult, bool GRContextMatches);
