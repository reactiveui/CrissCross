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
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using PropertyGridLite = CrissCross.Reactive.WinUI.UI.Controls.PropertyGridLite;
using PropertyGridState = CrissCross.Reactive.PropertyGridState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using PropertyGridLite = CrissCross.WinUI.UI.Controls.PropertyGridLite;
using PropertyGridState = CrissCross.PropertyGridState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PropertyGridLite"/>.</summary>
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PropertyGridLite(),
                SettingCheck.Of<PropertyGridLite, PropertyGridState?>(
                    nameof(PropertyGridLite.InspectorState),
                    Gen.Const(static () => new PropertyGridState()).Null(),
                    static (owner, value) => owner.InspectorState = value,
                    static owner => owner.InspectorState),
                SettingCheck.Of<PropertyGridLite, PropertyGridState?>(
                    nameof(PropertyGridLite.InspectorState),
                    Gen.Const(static () => new PropertyGridState()).Null(),
                    static (owner, value) => owner.SetValue(PropertyGridLite.InspectorStateProperty, value),
                    static owner => owner.InspectorState),
                SettingCheck.Of<PropertyGridLite, string?>(
                    nameof(PropertyGridLite.SearchText),
                    Gen.String.Null(),
                    static (owner, value) => owner.SearchText = value,
                    static owner => owner.SearchText),
                SettingCheck.Of<PropertyGridLite, string?>(
                    nameof(PropertyGridLite.SearchText),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(PropertyGridLite.SearchTextProperty, value),
                    static owner => owner.SearchText),
                SettingCheck.Of<PropertyGridLite, ICommand?>(
                    nameof(PropertyGridLite.CommitChangesCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.CommitChangesCommand = value,
                    static owner => owner.CommitChangesCommand),
                SettingCheck.Of<PropertyGridLite, ICommand?>(
                    nameof(PropertyGridLite.CommitChangesCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(PropertyGridLite.CommitChangesCommandProperty, value),
                    static owner => owner.CommitChangesCommand),
                SettingCheck.Of<PropertyGridLite, ICommand?>(
                    nameof(PropertyGridLite.ResetChangesCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.ResetChangesCommand = value,
                    static owner => owner.ResetChangesCommand),
                SettingCheck.Of<PropertyGridLite, ICommand?>(
                    nameof(PropertyGridLite.ResetChangesCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(PropertyGridLite.ResetChangesCommandProperty, value),
                    static owner => owner.ResetChangesCommand)) > 0)).IsTrue();
}
