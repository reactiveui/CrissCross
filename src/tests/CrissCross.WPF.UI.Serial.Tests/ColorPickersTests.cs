// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the behavior the colour pickers share.</summary>
public sealed class ColorPickersTests
{
    /// <summary>A selected colour reaches the colour the parts edit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedColor_ReachesTheEditedColor()
    {
        ColorSliders picker = new() { SelectedColor = Colors.Red };
        await Assert.That(PickerColorCopy.ToColor(picker.Color) == Colors.Red).IsTrue();
    }

    /// <summary>A new selected color is reported once, with none of the colors between the old and the new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedColor_IsReportedOnce()
    {
        List<Color> reported = [];
        ColorSliders picker = new() { SelectedColor = Colors.Red };
        picker.ColorChanged += (_, args) => reported.Add(((ColorRoutedEventArgs)args).Color);

        picker.SelectedColor = Colors.White;

        await Assert.That(reported).IsEquivalentTo([Colors.White]);
    }

    /// <summary>A change of the edited colour is published to the property, unless the picker itself is writing it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Publish_WritesTheProperty_UnlessThePickerIsWritingTheColor()
    {
        ColorDisplay picker = new();
        ColorPickers.EnsureSecondaryColors(picker);
        var channel = ColorPickers.SecondaryChannel;
        channel.GuardNotifiable(picker, true);
        PickerColorCopy.Copy(Colors.Red, picker.SecondColor);
        var guarded = picker.SecondaryColor;
        channel.GuardNotifiable(picker, false);
        ColorPickers.Publish(channel, picker, DualPickerControlBase.SecondaryColorProperty, Colors.Red);
        await Assert.That(guarded == Colors.White && picker.SecondaryColor == Colors.Red).IsTrue();
    }

    /// <summary>A new property value reaches the edited colour, unless the picker itself wrote it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Take_CopiesTheValue_UnlessThePickerWroteIt()
    {
        ColorSliders picker = new();
        ColorPickers.EnsureColor(picker);
        var channel = ColorPickers.SelectedChannel;
        DependencyPropertyChangedEventArgs change = new(PickerControlBase.SelectedColorProperty, Colors.Black, Colors.Red);
        channel.GuardProperty(picker, true);
        ColorPickers.Take(channel, picker, change);
        var guarded = PickerColorCopy.ToColor(picker.Color);
        channel.GuardProperty(picker, false);
        ColorPickers.Take(channel, picker, change);
        await Assert.That(guarded == Colors.Black && PickerColorCopy.ToColor(picker.Color) == Colors.Red).IsTrue();
    }

    /// <summary>Swapping exchanges the main and the second colour.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SwapColors_ExchangesTheColors()
    {
        StandardColorPicker picker = new() { SelectedColor = Colors.Red, SecondaryColor = Colors.Blue };
        ColorPickers.SwapColors(picker);
        await Assert.That(picker.SelectedColor == Colors.Blue && picker.SecondaryColor == Colors.Red).IsTrue();
    }

    /// <summary>The secondary and hint colours are made once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsureSecondaryColors_MakesThemOnce()
    {
        ColorDisplay picker = new();
        ColorPickers.EnsureSecondaryColors(picker);
        var second = picker.SecondColor;
        var hint = picker.HintColorState;
        ColorPickers.EnsureSecondaryColors(picker);
        picker.HintColor = Colors.Green;
        await Assert.That(ReferenceEquals(second, picker.SecondColor) && !picker.HintColorState.Equals(hint)).IsTrue();
    }
}
