// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.Reactive.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Box = System.Windows.Controls.Border;
using Size = System.Windows.Size;
using Ui = CrissCross.WPF.UI.Controls;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>CircularGauge</c>.</summary>
public sealed partial class CircularGaugePropertyTests
{
    /// <summary>Verifies the gauge keeps any value, with or without its template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CircularGauge_AcceptsAnyValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Ui.CircularGauge(),
            Gen.Double[-1000, 1000],
            static (gauge, value) =>
            {
                gauge.Value = value;
                gauge.OnValueChanged(new(Ui.CircularGauge.ValueProperty, 0D, value));
                gauge.RefreshDialRange();
                gauge.RefreshRangeIndicator();
                gauge.OnApplyTemplate();
                return DoubleComparison.AreClose(gauge.Value, value);
            })).IsTrue();

    /// <summary>Verifies the gauge reports an error when no value arrives in time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CircularGauge_ReportsAMissingValue()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var gauge = new Ui.CircularGauge { DetectionTimeOut = 0, ShowError = Visibility.Collapsed };
            var window = new Window { Content = gauge };
            try
            {
                gauge.DetectValueOrError = true;
                window.Show();
                return await UiWait.Until(gauge, () => gauge.ShowError == Visibility.Visible, Ui.CircularGauge.ShowErrorProperty);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
