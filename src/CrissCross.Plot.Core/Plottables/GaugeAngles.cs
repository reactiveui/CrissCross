// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>The angles of a set of radial gauges.</summary>
/// <param name="StartAngles">Where each gauge starts.</param>
/// <param name="SweepAngles">How far each gauge sweeps.</param>
/// <param name="BackStartAngle">Where the backgrounds start.</param>
internal readonly record struct GaugeAngles(double[] StartAngles, double[] SweepAngles, double BackStartAngle);
