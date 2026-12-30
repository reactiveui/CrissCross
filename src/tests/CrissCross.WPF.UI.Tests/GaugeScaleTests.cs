// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>GaugeScale</c>.</summary>
public sealed class GaugeScaleTests
{
    /// <summary>Two major divisions with two minor ones give three major ticks and a minor tick between each pair.</summary>
    /// <param name="divisions">The divisions, major and minor.</param>
    /// <param name="sweep">The angle of the scale.</param>
    /// <param name="expected">The ticks in all.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(2D, 180D, 5)]
    public async Task Ticks_GivesMajorAndMinor(double divisions, double sweep, int expected)
    {
        const int Most = 100;
        var ticks = new List<GaugeTick>(GaugeScale.Ticks(new(0D, sweep, 0D, sweep, divisions, divisions, 0, Most)));

        await Assert.That(ticks.Count).IsEqualTo(expected);
    }
}
