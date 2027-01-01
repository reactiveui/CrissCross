// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>Everything the automatic ticks of a number axis depend on.</summary>
/// <param name="Range">The range in view.</param>
/// <param name="Length">The length of the axis in pixels.</param>
/// <param name="Kind">The kind of label.</param>
/// <param name="Settings">The settings of the generator.</param>
internal readonly record struct NumericTickRequest(CoordinateRange Range, float Length, TickLabelKind Kind, NumericTickSettings Settings);
