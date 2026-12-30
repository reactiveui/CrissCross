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
using CrissCross.Reactive.WinUI.UI.Configuration;
using PropertyOperationData = CrissCross.Reactive.WinUI.UI.Configuration.PropertyOperationData;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration;
using PropertyOperationData = CrissCross.WinUI.UI.Configuration.PropertyOperationData;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="PropertyOperationData"/>.</summary>
public sealed class PropertyOperationDataPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new PropertyOperationData("text", null),
                SettingCheck.With<PropertyOperationData, string>(
                    nameof(PropertyOperationData.Property),
                    Gen.String,
                    static (owner, value) => owner with { Property = value },
                    static owner => owner.Property),
                SettingCheck.With<PropertyOperationData, object?>(
                    nameof(PropertyOperationData.Value),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner with { Value = value },
                    static owner => owner.Value),
                SettingCheck.With<PropertyOperationData, bool>(
                    nameof(PropertyOperationData.Cancel),
                    Gen.Bool,
                    static (owner, value) => owner with { Cancel = value },
                    static owner => owner.Cancel)) > 0)).IsTrue();

    /// <summary>Checks two values are equal exactly when all their parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_ComparesEveryPart() =>
        await Assert.That(static () => Gen.Select(
            Gen.String,
            Gen.String.Select(static text => (object)text).Null(),
            static (property, value) => new PropertyOperationData(property, value)).Equality()).ThrowsNothing();
}
