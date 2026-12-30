// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
using RaisedBorder = CrissCross.Reactive.WinUI.UI.Controls.RaisedBorder;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using RaisedBorder = CrissCross.WinUI.UI.Controls.RaisedBorder;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="RaisedBorder"/>.</summary>
public sealed partial class RaisedBorderPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new RaisedBorder(),
                SettingCheck.Of<RaisedBorder, CornerRadius>(
                    nameof(RaisedBorder.CornerRadius1),
                    ValidValues.Length.Select(static side => new CornerRadius(side)),
                    static (owner, value) => owner.CornerRadius1 = value,
                    static owner => owner.CornerRadius1),
                SettingCheck.Of<RaisedBorder, CornerRadius>(
                    nameof(RaisedBorder.CornerRadius1),
                    ValidValues.Length.Select(static side => new CornerRadius(side)),
                    static (owner, value) => owner.SetValue(RaisedBorder.CornerRadius1Property, value),
                    static owner => owner.CornerRadius1),
                SettingCheck.Of<RaisedBorder, CornerRadius>(
                    nameof(RaisedBorder.CornerRadius2),
                    ValidValues.Length.Select(static side => new CornerRadius(side)),
                    static (owner, value) => owner.CornerRadius2 = value,
                    static owner => owner.CornerRadius2),
                SettingCheck.Of<RaisedBorder, CornerRadius>(
                    nameof(RaisedBorder.CornerRadius2),
                    ValidValues.Length.Select(static side => new CornerRadius(side)),
                    static (owner, value) => owner.SetValue(RaisedBorder.CornerRadius2Property, value),
                    static owner => owner.CornerRadius2),
                SettingCheck.Of<RaisedBorder, Brush>(
                    nameof(RaisedBorder.GlareBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.GlareBrush = value,
                    static owner => owner.GlareBrush),
                SettingCheck.Of<RaisedBorder, Brush>(
                    nameof(RaisedBorder.GlareBrush),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(RaisedBorder.GlareBrushProperty, value),
                    static owner => owner.GlareBrush),
                SettingCheck.Of<RaisedBorder, Brush>(
                    nameof(RaisedBorder.GlareOpacityMask),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.GlareOpacityMask = value,
                    static owner => owner.GlareOpacityMask),
                SettingCheck.Of<RaisedBorder, Brush>(
                    nameof(RaisedBorder.GlareOpacityMask),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(RaisedBorder.GlareOpacityMaskProperty, value),
                    static owner => owner.GlareOpacityMask)) > 0)).IsTrue();

    /// <summary>Checks the settings from MinorBorderBrush1 on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMinorBorderBrush1_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new RaisedBorder(),
                SettingCheck.Of<RaisedBorder, Brush>(
                    nameof(RaisedBorder.MinorBorderBrush1),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.MinorBorderBrush1 = value,
                    static owner => owner.MinorBorderBrush1),
                SettingCheck.Of<RaisedBorder, Brush>(
                    nameof(RaisedBorder.MinorBorderBrush1),
                    GeneratedColors.Brush,
                    static (owner, value) => owner.SetValue(RaisedBorder.MinorBorderBrush1Property, value),
                    static owner => owner.MinorBorderBrush1),
                SettingCheck.Of<RaisedBorder, Thickness>(
                    nameof(RaisedBorder.MinorBorderThickness1),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.MinorBorderThickness1 = value,
                    static owner => owner.MinorBorderThickness1),
                SettingCheck.Of<RaisedBorder, Thickness>(
                    nameof(RaisedBorder.MinorBorderThickness1),
                    ValidValues.Length.Select(static side => new Thickness(side)),
                    static (owner, value) => owner.SetValue(RaisedBorder.MinorBorderThickness1Property, value),
                    static owner => owner.MinorBorderThickness1)) > 0)).IsTrue();
}
