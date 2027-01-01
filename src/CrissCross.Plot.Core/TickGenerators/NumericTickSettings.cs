// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.TickGenerators;

/// <summary>The settings that decide which ticks a number axis gets.</summary>
/// <param name="TargetCount">The number of ticks asked for, or null to choose it.</param>
/// <param name="MostTicks">The most ticks allowed.</param>
/// <param name="IntegersOnly">Whether only integers are kept.</param>
/// <param name="LeastSpacing">The least room for each label in pixels.</param>
/// <param name="Density">How close together the labels are.</param>
/// <param name="MinorPerMajor">The number of minor spaces between two major ticks.</param>
internal readonly record struct NumericTickSettings(
    int? TargetCount,
    int MostTicks,
    bool IntegersOnly,
    float LeastSpacing,
    double Density,
    double MinorPerMajor);
