// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ColorPicker</c>.</summary>
public sealed class ColorPickerPropertyTests
{
    /// <summary>Verifies the picker keeps a one-way binding on the color and on each channel when the other side moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OneWayBindings_SurviveThePickerWritingThem()
    {
        const byte Level = 40;
        const byte Moved = 90;
        var start = Color.FromArgb(Level, Level, Level, Level);
        var picker = new ColorPicker();
        var colorSource = new FrameworkElement { Tag = start };
        _ = picker.SetBinding(ColorPicker.SelectedColorProperty, new Binding(nameof(FrameworkElement.Tag)) { Source = colorSource, Mode = BindingMode.OneWay });
        picker.R = Moved;
        var composed = picker.SelectedColor.R == Moved && BindingOperations.IsDataBound(picker, ColorPicker.SelectedColorProperty);

        var channelSource = new FrameworkElement { Tag = (double)Level };
        foreach (var channel in (DependencyProperty[])[ColorPicker.AProperty, ColorPicker.RProperty, ColorPicker.GProperty, ColorPicker.BProperty])
        {
            var bound = new ColorPicker();
            _ = bound.SetBinding(channel, new Binding(nameof(FrameworkElement.Tag)) { Source = channelSource, Mode = BindingMode.OneWay });
            bound.SelectedColor = Color.FromArgb(Moved, Moved, Moved, Moved);
            composed &= BindingOperations.IsDataBound(bound, channel) && (int)(double)bound.GetValue(channel) == Moved;
        }

        await Assert.That(composed).IsTrue();
    }
}
