// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables.Interactive.SubplotPreRenderActions;

/// <summary>Where the shared lines were after they were last matched.</summary>
/// <param name="Positions">The position of each line.</param>
internal readonly record struct SharedVerticalLineState(double[] Positions);
