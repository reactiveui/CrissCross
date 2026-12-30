// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>The default property values that every framework's control starts with.</summary>
internal static class ControlDefaults
{
    /// <summary>The highest value of a gauge scale.</summary>
    internal const double GaugeMaximum = 1000D;

    /// <summary>The radius of a gauge. The other gauge lengths are measured on a dial of this radius.</summary>
    internal const double GaugeRadius = 150D;

    /// <summary>The number of decimal places of a gauge reading.</summary>
    internal const int GaugeDecimals = 2;

    /// <summary>The number of decimal places that gauge scale values are rounded to.</summary>
    internal const int GaugeScalePrecision = 5;

    /// <summary>The text on a gauge dial.</summary>
    internal const string GaugeDialText = "CrissCross";

    /// <summary>The start of the optimal range of a gauge.</summary>
    internal const double GaugeOptimalStart = 0.1D;

    /// <summary>The end of the optimal range of a gauge.</summary>
    internal const double GaugeOptimalEnd = 0.9D;

    /// <summary>The length of a gauge pointer.</summary>
    internal const double GaugePointerLength = 85D;

    /// <summary>The size of the cap at the pivot of a gauge pointer.</summary>
    internal const double GaugePointerCapRadius = 35D;

    /// <summary>The distance from the centre of a gauge to its ticks.</summary>
    internal const double GaugeScaleRadius = 110D;

    /// <summary>The distance from the centre of a gauge to its scale labels.</summary>
    internal const double GaugeScaleLabelRadius = 90D;

    /// <summary>Whether an alarm banner starts active.</summary>
    internal const bool AlarmIsActive = false;

    /// <summary>Whether a date picker marks today in its calendar.</summary>
    internal const bool IsTodayHighlighted = false;

    /// <summary>The left and right padding of the content of a card expander.</summary>
    internal const double CardExpanderPaddingX = 14D;

    /// <summary>The top and bottom padding of the content of a card expander.</summary>
    internal const double CardExpanderPaddingY = 16D;

    /// <summary>How long a disabled check box waits before it takes its disabled state, in milliseconds.</summary>
    internal const int CheckBoxDisabledDelayMilliseconds = 100;

    /// <summary>The corner radius of a color display.</summary>
    internal const double ColorDisplayCornerRadius = 0D;

    /// <summary>The width of a closed navigation pane.</summary>
    internal const double CompactPaneLength = 40D;

    /// <summary>The last date a date picker offers until another is set.</summary>
    internal static readonly DateTimeOffset DisplayDateEnd = DateTimeOffset.MaxValue;
}
