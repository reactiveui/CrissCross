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
using GroupBox = CrissCross.Reactive.WinUI.UI.Controls.GroupBox;
using TextContentTemplateSelector = CrissCross.Reactive.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GroupBox = CrissCross.WinUI.UI.Controls.GroupBox;
using TextContentTemplateSelector = CrissCross.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="GroupBox"/>.</summary>
public sealed partial class GroupBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new GroupBox(),
                SettingCheck.Of<GroupBox, object?>(
                    nameof(GroupBox.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<GroupBox, object?>(
                    nameof(GroupBox.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(GroupBox.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<GroupBox, DataTemplate?>(
                    nameof(GroupBox.HeaderTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.HeaderTemplate = value,
                    static owner => owner.HeaderTemplate),
                SettingCheck.Of<GroupBox, DataTemplate?>(
                    nameof(GroupBox.HeaderTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.SetValue(GroupBox.HeaderTemplateProperty, value),
                    static owner => owner.HeaderTemplate),
                SettingCheck.Of<GroupBox, DataTemplateSelector?>(
                    nameof(GroupBox.HeaderTemplateSelector),
                    Gen.Const(static () => (DataTemplateSelector)new TextContentTemplateSelector()).Null(),
                    static (owner, value) => owner.HeaderTemplateSelector = value,
                    static owner => owner.HeaderTemplateSelector),
                SettingCheck.Of<GroupBox, DataTemplateSelector?>(
                    nameof(GroupBox.HeaderTemplateSelector),
                    Gen.Const(static () => (DataTemplateSelector)new TextContentTemplateSelector()).Null(),
                    static (owner, value) => owner.SetValue(GroupBox.HeaderTemplateSelectorProperty, value),
                    static owner => owner.HeaderTemplateSelector)) > 0)).IsTrue();
}
