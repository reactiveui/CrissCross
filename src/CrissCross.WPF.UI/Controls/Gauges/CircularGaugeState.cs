// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="Arcradius1">The outer radius of the range segments.</param>
/// <param name="Arcradius2">The inner radius of the range segments.</param>
/// <param name="DetectionTimer">Checks the reading while the gauge is loaded with detection on, and is null otherwise.</param>
/// <param name="LightIndicator">The template light whose color shows the reading's range.</param>
/// <param name="OldcurrRealworldunit">The prior pointer angle offset from the scale start.</param>
/// <param name="Pointer">The template path that rotates to show the reading.</param>
/// <param name="PointerCap">The template cap drawn over the pointer pivot.</param>
/// <param name="RangeIndicator1">The path from the minimum to the start of the optimal range.</param>
/// <param name="RangeIndicator2">The path that spans the optimal range.</param>
/// <param name="RangeIndicator3">The path from the end of the optimal range to the maximum.</param>
/// <param name="RootGrid">The template grid that receives generated scale and range elements.</param>
/// <param name="UnchangedPolls">The checks since the reading last changed.</param>
/// <param name="NumberOfMinorpoints">The minor tick index within the current major division.</param>
/// <param name="NumberOfpoints">The index used to identify generated major ticks and labels.</param>
/// <param name="ValueChanged">Records whether a reading changed since the preceding detection check.</param>
internal readonly record struct CircularGaugeState(
    double Arcradius1,
    double Arcradius2,
    System.Windows.Threading.DispatcherTimer? DetectionTimer,
    Ellipse? LightIndicator,
    double OldcurrRealworldunit,
    Path? Pointer,
    Ellipse? PointerCap,
    Path? RangeIndicator1,
    Path? RangeIndicator2,
    Path? RangeIndicator3,
    System.Windows.Controls.Grid? RootGrid,
    int UnchangedPolls,
    int NumberOfMinorpoints,
    int NumberOfpoints,
    bool ValueChanged);
