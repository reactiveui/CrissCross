// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using PlotFigure = CrissCross.Plot.Reporting.PlotFigure;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Calls accessors that source cannot name, bound when compiled: obsolete members, and setters for use while an object is made.</summary>
internal static class Deprecated
{
    /// <summary>Sets <c>Location.Unit</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Unit")]
    internal static extern void SetLocationUnit(Location target, LocationUnit value);

    /// <summary>Sets <c>PlotFigure.Description</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Description")]
    internal static extern void SetPlotFigureDescription(PlotFigure target, string value);

    /// <summary>Sets <c>PlotFigure.Title</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_Title")]
    internal static extern void SetPlotFigureTitle(PlotFigure target, string value);

    /// <summary>Sets <c>PlotResourceLimits.MaximumCachedTypefaces</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaximumCachedTypefaces")]
    internal static extern void SetPlotResourceLimitsMaximumCachedTypefaces(PlotResourceLimits target, int value);

    /// <summary>Sets <c>PlotResourceLimits.MaximumContourLevels</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaximumContourLevels")]
    internal static extern void SetPlotResourceLimitsMaximumContourLevels(PlotResourceLimits target, int value);

    /// <summary>Sets <c>PlotResourceLimits.MaximumHistogramBins</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaximumHistogramBins")]
    internal static extern void SetPlotResourceLimitsMaximumHistogramBins(PlotResourceLimits target, int value);

    /// <summary>Sets <c>PlotResourceLimits.MaximumImagePixels</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaximumImagePixels")]
    internal static extern void SetPlotResourceLimitsMaximumImagePixels(PlotResourceLimits target, int value);

    /// <summary>Sets <c>PlotResourceLimits.MaximumMinorTicks</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaximumMinorTicks")]
    internal static extern void SetPlotResourceLimitsMaximumMinorTicks(PlotResourceLimits target, int value);

    /// <summary>Sets <c>PlotResourceLimits.MaximumRangeValues</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <param name="value">The value.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "set_MaximumRangeValues")]
    internal static extern void SetPlotResourceLimitsMaximumRangeValues(PlotResourceLimits target, int value);
}
