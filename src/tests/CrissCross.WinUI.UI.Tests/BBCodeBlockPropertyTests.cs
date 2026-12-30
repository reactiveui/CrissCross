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
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using BBCodeBlock = CrissCross.Reactive.WinUI.UI.Controls.BBCodeBlock;
using ControlResourceLimits = CrissCross.Reactive.WinUI.UI.ControlResourceLimits;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using BBCodeBlock = CrissCross.WinUI.UI.Controls.BBCodeBlock;
using ControlResourceLimits = CrissCross.WinUI.UI.ControlResourceLimits;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="BBCodeBlock"/>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BBCodeBlock(),
                SettingCheck.Of<BBCodeBlock, string>(nameof(BBCodeBlock.BBCode), Gen.String, static (owner, value) => owner.BBCode = value, static owner => owner.BBCode),
                SettingCheck.Of<BBCodeBlock, string>(
                    nameof(BBCodeBlock.BBCode),
                    Gen.String,
                    static (owner, value) => owner.SetValue(BBCodeBlock.BBCodeProperty, value),
                    static owner => owner.BBCode),
                SettingCheck.Of<BBCodeBlock, ICommand?>(
                    nameof(BBCodeBlock.Command),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.Command = value,
                    static owner => owner.Command),
                SettingCheck.Of<BBCodeBlock, ICommand?>(
                    nameof(BBCodeBlock.Command),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(BBCodeBlock.CommandProperty, value),
                    static owner => owner.Command),
                SettingCheck.Of<BBCodeBlock, object?>(
                    nameof(BBCodeBlock.CommandParameter),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.CommandParameter = value,
                    static owner => owner.CommandParameter),
                SettingCheck.Of<BBCodeBlock, object?>(
                    nameof(BBCodeBlock.CommandParameter),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(BBCodeBlock.CommandParameterProperty, value),
                    static owner => owner.CommandParameter),
                SettingCheck.Of<BBCodeBlock, bool>(
                    nameof(BBCodeBlock.OpenExternalLinks),
                    Gen.Bool,
                    static (owner, value) => owner.OpenExternalLinks = value,
                    static owner => owner.OpenExternalLinks),
                SettingCheck.Of<BBCodeBlock, bool>(
                    nameof(BBCodeBlock.OpenExternalLinks),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(BBCodeBlock.OpenExternalLinksProperty, value),
                    static owner => owner.OpenExternalLinks),
                SettingCheck.Of<BBCodeBlock, Brush?>(
                    nameof(BBCodeBlock.LinkForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.LinkForeground = value,
                    static owner => owner.LinkForeground)) > 0)).IsTrue();

    /// <summary>Checks the settings from LinkForeground on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromLinkForeground_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BBCodeBlock(),
                SettingCheck.Of<BBCodeBlock, Brush?>(
                    nameof(BBCodeBlock.LinkForeground),
                    GeneratedColors.Brush.Null(),
                    static (owner, value) => owner.SetValue(BBCodeBlock.LinkForegroundProperty, value),
                    static owner => owner.LinkForeground),
                SettingCheck.Of<BBCodeBlock, bool>(
                    nameof(BBCodeBlock.AllowRemoteImages),
                    Gen.Bool,
                    static (owner, value) => owner.AllowRemoteImages = value,
                    static owner => owner.AllowRemoteImages),
                SettingCheck.Of<BBCodeBlock, bool>(
                    nameof(BBCodeBlock.AllowRemoteImages),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(BBCodeBlock.AllowRemoteImagesProperty, value),
                    static owner => owner.AllowRemoteImages),
                SettingCheck.Of<BBCodeBlock, ControlResourceLimits?>(
                    nameof(BBCodeBlock.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.ResourceLimits = value,
                    static owner => owner.ResourceLimits),
                SettingCheck.Of<BBCodeBlock, ControlResourceLimits?>(
                    nameof(BBCodeBlock.ResourceLimits),
                    Gen.Const(static () => new ControlResourceLimits()).Null(),
                    static (owner, value) => owner.SetValue(BBCodeBlock.ResourceLimitsProperty, value),
                    static owner => owner.ResourceLimits)) > 0)).IsTrue();
}
