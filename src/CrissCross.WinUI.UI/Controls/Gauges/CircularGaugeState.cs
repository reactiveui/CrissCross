// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
#if REACTIVELIST_REACTIVE
using DecimalConverter = CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters.DecimalConverter;
#else
using DecimalConverter = CrissCross.WinUI.UI.Controls.Gauges.Converters.DecimalConverter;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="CircularGauge"/> that change.</summary>
internal readonly record struct CircularGaugeState
{
    /// <summary>Gets the timer that checks whether the reading changes. It is null before the first use.</summary>
    internal DispatcherQueueTimer? DetectionTimer { get; init; }

    /// <summary>Gets the angle to which the pointer points or moves.</summary>
    internal double PointerAngle { get; init; }

    /// <summary>Gets the running pointer animation, or null if the pointer rests.</summary>
    internal Storyboard? PointerStoryboard { get; init; }

    /// <summary>Gets the template light whose color shows the reading's range.</summary>
    internal Ellipse? LightIndicator { get; init; }

    /// <summary>Gets the template grid that receives the scale and range elements.</summary>
    internal Microsoft.UI.Xaml.Controls.Grid? RootGrid { get; init; }

    /// <summary>Gets the number of checks in a row that found the same reading.</summary>
    internal int UnchangedChecks { get; init; }

    /// <summary>Gets a value indicating whether the reading changed since the last check.</summary>
    internal bool HasReadingChanged { get; init; }

    /// <summary>Gets a value indicating whether the gauge ever received a reading. The range light stays off until then.</summary>
    internal bool HasReading { get; init; }
}
