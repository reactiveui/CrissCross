// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Describes the scale of a gauge dial.</summary>
/// <param name="StartAngle">The angle of the minimum, in degrees.</param>
/// <param name="SweepAngle">The degrees from the minimum to the maximum.</param>
/// <param name="Minimum">The lowest reading.</param>
/// <param name="Maximum">The highest reading.</param>
/// <param name="MajorDivisions">The number of parts between major ticks.</param>
/// <param name="MinorDivisions">The number of parts each major part is cut into.</param>
/// <param name="Precision">The decimal places of the labels.</param>
/// <param name="MostTicks">The most ticks drawn.</param>
internal readonly record struct GaugeScaleSettings(
    double StartAngle,
    double SweepAngle,
    double Minimum,
    double Maximum,
    double MajorDivisions,
    double MinorDivisions,
    int Precision,
    int MostTicks);
