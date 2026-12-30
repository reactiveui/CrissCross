// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui process value indicator tests share.</summary>
internal static class MauiProcessValueIndicatorFixtures
{
    /// <summary>The process label used by layout and theme tests.</summary>
    internal const string LevelLabel = "Level";

    /// <summary>The status child position in the composed readout.</summary>
    internal const int StatusIndex = 3;

    /// <summary>The range child position in the composed readout.</summary>
    internal const int RangeIndex = 2;

    /// <summary>The allowed rounding error for percentage projection.</summary>
    internal const double PercentageTolerance = 1e-10;

    /// <summary>Defines the HighTemperature test value.</summary>
    internal const double HighTemperature = 126.8;

    /// <summary>Defines the NormalFraction test value.</summary>
    internal const double NormalFraction = 0.55;

    /// <summary>Defines the SpeedMaximum test value.</summary>
    internal const int SpeedMaximum = 500;

    /// <summary>Defines the TemperatureMaximum test value.</summary>
    internal const int TemperatureMaximum = 140;

    /// <summary>Defines the TemperatureAlarm test value.</summary>
    internal const int TemperatureAlarm = 120;

    /// <summary>Defines the RangeMaximum test value.</summary>
    internal const int RangeMaximum = 100;

    /// <summary>Defines the HighLimit test value.</summary>
    internal const int HighLimit = 90;

    /// <summary>Defines the NormalReading test value.</summary>
    internal const int NormalReading = 55;

    /// <summary>Defines the LowLimit test value.</summary>
    internal const int LowLimit = 10;
}
