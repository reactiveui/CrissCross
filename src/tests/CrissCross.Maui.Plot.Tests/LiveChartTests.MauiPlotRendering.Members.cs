// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui.Plot;
#else
using CrissCross.Maui.Plot;
#endif

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Exercises actual CrissCross.Plot rendering through the public Maui binding surface.</summary>
public sealed partial class LiveChartTests
{
    /// <summary>The NextResetX test value.</summary>
    private const double NextResetX = 11D;

    /// <summary>The ResetX test value.</summary>
    private const double ResetX = 10D;

    /// <summary>The SecondValue test value.</summary>
    private const double SecondValueForMauiPlotRendering = 2D;

    /// <summary>The SixthValue test value.</summary>
    private const double SixthValue = 6D;

    /// <summary>The FifthValue test value.</summary>
    private const double FifthValue = 5D;

    /// <summary>The ClearSequence test value.</summary>
    private const int ClearSequence = 2;

    /// <summary>The ResetSequence test value.</summary>
    private const int ResetSequence = 3;
}
