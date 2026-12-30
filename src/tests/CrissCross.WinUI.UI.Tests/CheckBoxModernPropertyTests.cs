// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;
using CheckBoxModern = CrissCross.Reactive.WinUI.UI.Controls.CheckBoxModern;
using DisabledState = CrissCross.Reactive.WinUI.UI.Controls.DisabledState;
using Dock = CrissCross.Reactive.WinUI.UI.Controls.Dock;
using Icons = CrissCross.Reactive.WinUI.UI.Controls.Icons;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CheckBoxModern = CrissCross.WinUI.UI.Controls.CheckBoxModern;
using DisabledState = CrissCross.WinUI.UI.Controls.DisabledState;
using Dock = CrissCross.WinUI.UI.Controls.Dock;
using Icons = CrissCross.WinUI.UI.Controls.Icons;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CheckBoxModern"/>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>The size of the box of a new check box.</summary>
    private const double DefaultBoxSize = 40D;

    /// <summary>The share of the box that the automatic label size takes.</summary>
    private const double LabelShareOfBox = 0.6D;

    /// <summary>The smallest label size that automatic sizing sets.</summary>
    private const double SmallestFontSize = 0.001D;

    /// <summary>How far a font size may be from the expected one.</summary>
    private const double FontSizeTolerance = 0.001D;

    /// <summary>Checks automatic sizing makes the label six tenths of the box, and a box with no size leaves it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoTextFontSize_SizesTheLabelToTheBox() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Select(Gen.OneOf(Gen.Const(0D), Gen.Double[-500D, 500D]), Gen.Bool, Drawn.Of),
                static input =>
                {
                    var (box, boxFirst) = input;
                    using var checkBox = new CheckBoxModern();
                    var original = checkBox.FontSize;
                    if (boxFirst)
                    {
                        checkBox.BoxSize = box;
                        checkBox.AutoTextFontSize = true;
                    }
                    else
                    {
                        checkBox.AutoTextFontSize = true;
                        checkBox.BoxSize = box;
                    }

                    // Enabled first, the label has already taken the size of the default box.
                    var unchanged = boxFirst ? original : DefaultBoxSize * LabelShareOfBox;
                    var expected = box * LabelShareOfBox >= SmallestFontSize ? box * LabelShareOfBox : unchanged;
                    return Math.Abs(checkBox.FontSize - expected) < FontSizeTolerance;
                }) > 0)).IsTrue();

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CheckBoxModern(),
                SettingCheck.Of<CheckBoxModern, bool>(
                    nameof(CheckBoxModern.AutoTextFontSize),
                    Gen.Bool,
                    static (owner, value) => owner.AutoTextFontSize = value,
                    static owner => owner.AutoTextFontSize),
                SettingCheck.Of<CheckBoxModern, bool>(
                    nameof(CheckBoxModern.AutoTextFontSize),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CheckBoxModern.AutoTextFontSizeProperty, value),
                    static owner => owner.AutoTextFontSize),
                SettingCheck.Of<CheckBoxModern, double>(
                    nameof(CheckBoxModern.BoxSize),
                    ValidValues.Length,
                    static (owner, value) => owner.BoxSize = value,
                    static owner => owner.BoxSize),
                SettingCheck.Of<CheckBoxModern, double>(
                    nameof(CheckBoxModern.BoxSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CheckBoxModern.BoxSizeProperty, value),
                    static owner => owner.BoxSize),
                SettingCheck.Of<CheckBoxModern, Brush>(
                    nameof(CheckBoxModern.CheckBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.CheckBackground = value,
                    static owner => owner.CheckBackground),
                SettingCheck.Of<CheckBoxModern, Brush>(
                    nameof(CheckBoxModern.CheckBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CheckBoxModern.CheckBackgroundProperty, value),
                    static owner => owner.CheckBackground),
                SettingCheck.Of<CheckBoxModern, Brush>(
                    nameof(CheckBoxModern.IsCheckedBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.IsCheckedBackground = value,
                    static owner => owner.IsCheckedBackground),
                SettingCheck.Of<CheckBoxModern, Brush>(
                    nameof(CheckBoxModern.IsCheckedBackground),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CheckBoxModern.IsCheckedBackgroundProperty, value),
                    static owner => owner.IsCheckedBackground)) > 0)).IsTrue();

    /// <summary>Checks the settings from CheckBoxTickFontSize on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromCheckBoxTickFontSize_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CheckBoxModern(),
                SettingCheck.Of<CheckBoxModern, double>(
                    nameof(CheckBoxModern.CheckBoxTickFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.CheckBoxTickFontSize = value,
                    static owner => owner.CheckBoxTickFontSize),
                SettingCheck.Of<CheckBoxModern, double>(
                    nameof(CheckBoxModern.CheckBoxTickFontSize),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CheckBoxModern.CheckBoxTickFontSizeProperty, value),
                    static owner => owner.CheckBoxTickFontSize),
                SettingCheck.Of<CheckBoxModern, bool>(nameof(CheckBoxModern.Checked), Gen.Bool, static (owner, value) => owner.Checked = value, static owner => owner.Checked),
                SettingCheck.Of<CheckBoxModern, bool>(
                    nameof(CheckBoxModern.Checked),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CheckBoxModern.CheckedProperty, value),
                    static owner => owner.Checked),
                SettingCheck.Of<CheckBoxModern, Icons>(
                    nameof(CheckBoxModern.CheckedSymbol),
                    Gen.Enum<Icons>(),
                    static (owner, value) => owner.CheckedSymbol = value,
                    static owner => owner.CheckedSymbol),
                SettingCheck.Of<CheckBoxModern, Icons>(
                    nameof(CheckBoxModern.CheckedSymbol),
                    Gen.Enum<Icons>(),
                    static (owner, value) => owner.SetValue(CheckBoxModern.CheckedSymbolProperty, value),
                    static owner => owner.CheckedSymbol),
                SettingCheck.Of<CheckBoxModern, ICommand?>(
                    nameof(CheckBoxModern.Command),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.Command = value,
                    static owner => owner.Command),
                SettingCheck.Of<CheckBoxModern, ICommand?>(
                    nameof(CheckBoxModern.Command),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(CheckBoxModern.CommandProperty, value),
                    static owner => owner.Command),
                SettingCheck.Of<CheckBoxModern, object?>(
                    nameof(CheckBoxModern.CommandParameter),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.CommandParameter = value,
                    static owner => owner.CommandParameter)) > 0)).IsTrue();

    /// <summary>Checks the settings from CommandParameter on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromCommandParameter_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CheckBoxModern(),
                SettingCheck.Of<CheckBoxModern, object?>(
                    nameof(CheckBoxModern.CommandParameter),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(CheckBoxModern.CommandParameterProperty, value),
                    static owner => owner.CommandParameter),
                SettingCheck.Of<CheckBoxModern, DisabledState>(
                    nameof(CheckBoxModern.DisabledState),
                    Gen.Enum<DisabledState>(),
                    static (owner, value) => owner.DisabledState = value,
                    static owner => owner.DisabledState),
                SettingCheck.Of<CheckBoxModern, DisabledState>(
                    nameof(CheckBoxModern.DisabledState),
                    Gen.Enum<DisabledState>(),
                    static (owner, value) => owner.SetValue(CheckBoxModern.DisabledStateProperty, value),
                    static owner => owner.DisabledState),
                SettingCheck.Of<CheckBoxModern, Dock>(
                    nameof(CheckBoxModern.DockSide),
                    Gen.Enum<Dock>(),
                    static (owner, value) => owner.DockSide = value,
                    static owner => owner.DockSide),
                SettingCheck.Of<CheckBoxModern, Dock>(
                    nameof(CheckBoxModern.DockSide),
                    Gen.Enum<Dock>(),
                    static (owner, value) => owner.SetValue(CheckBoxModern.DockSideProperty, value),
                    static owner => owner.DockSide),
                SettingCheck.Of<CheckBoxModern, bool>(
                    nameof(CheckBoxModern.RadioButtonStyle),
                    Gen.Bool,
                    static (owner, value) => owner.RadioButtonStyle = value,
                    static owner => owner.RadioButtonStyle),
                SettingCheck.Of<CheckBoxModern, bool>(
                    nameof(CheckBoxModern.RadioButtonStyle),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CheckBoxModern.RadioButtonStyleProperty, value),
                    static owner => owner.RadioButtonStyle),
                SettingCheck.Of<CheckBoxModern, Brush>(
                    nameof(CheckBoxModern.Stroke),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.Stroke = value,
                    static owner => owner.Stroke)) > 0)).IsTrue();

    /// <summary>Checks the settings from Stroke on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromStroke_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CheckBoxModern(),
                SettingCheck.Of<CheckBoxModern, Brush>(
                    nameof(CheckBoxModern.Stroke),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(CheckBoxModern.StrokeProperty, value),
                    static owner => owner.Stroke),
                SettingCheck.Of<CheckBoxModern, double>(
                    nameof(CheckBoxModern.StrokeThickness),
                    ValidValues.Length,
                    static (owner, value) => owner.StrokeThickness = value,
                    static owner => owner.StrokeThickness),
                SettingCheck.Of<CheckBoxModern, double>(
                    nameof(CheckBoxModern.StrokeThickness),
                    ValidValues.Length,
                    static (owner, value) => owner.SetValue(CheckBoxModern.StrokeThicknessProperty, value),
                    static owner => owner.StrokeThickness),
                SettingCheck.Of<CheckBoxModern, string>(nameof(CheckBoxModern.Text), Gen.String, static (owner, value) => owner.Text = value, static owner => owner.Text),
                SettingCheck.Of<CheckBoxModern, string>(
                    nameof(CheckBoxModern.Text),
                    Gen.String,
                    static (owner, value) => owner.SetValue(CheckBoxModern.TextProperty, value),
                    static owner => owner.Text),
                SettingCheck.Of<CheckBoxModern, bool>(
                    nameof(CheckBoxModern.TriggerDisabled),
                    Gen.Bool,
                    static (owner, value) => owner.TriggerDisabled = value,
                    static owner => owner.TriggerDisabled),
                SettingCheck.Of<CheckBoxModern, Icons>(
                    nameof(CheckBoxModern.UncheckedSymbol),
                    Gen.Enum<Icons>(),
                    static (owner, value) => owner.UncheckedSymbol = value,
                    static owner => owner.UncheckedSymbol),
                SettingCheck.Of<CheckBoxModern, Icons>(
                    nameof(CheckBoxModern.UncheckedSymbol),
                    Gen.Enum<Icons>(),
                    static (owner, value) => owner.SetValue(CheckBoxModern.UncheckedSymbolProperty, value),
                    static owner => owner.UncheckedSymbol)) > 0)).IsTrue();
}
