// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI.Controls;
#endif
using Control = System.Windows.Controls.Control;
using ControlTemplate = System.Windows.Controls.ControlTemplate;
using Grid = System.Windows.Controls.Grid;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>How far apart two readings may be and still be the same.</summary>
    private const double Tolerance = 1E-9;

    /// <summary>The top of the gauge's scale.</summary>
    private const double Highest = 100;

    /// <summary>The gauge's reading.</summary>
    private const double Reading = 50;

    /// <summary>Verifies the gauge takes values without its dial.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CircularGauge_CarriesOnWithoutParts()
    {
        CircularGauge gauge = new();
        ApplyBare(gauge);
        gauge.MaxValue = Highest;
        gauge.Value = Reading;
        await Assert.That(Math.Abs(gauge.Value - Reading) < Tolerance).IsTrue();
    }

    /// <summary>Gives a control a template with no named parts.</summary>
    /// <param name="control">The control.</param>
    private static void ApplyBare(Control control)
    {
        control.Template = new(control.GetType()) { VisualTree = new(typeof(Grid)) };
        _ = control.ApplyTemplate();
        control.OnApplyTemplate();
    }
}
