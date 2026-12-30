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
using TrackedPropertyInfo = CrissCross.Reactive.WinUI.UI.Configuration.TrackedPropertyInfo;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration;
using TrackedPropertyInfo = CrissCross.WinUI.UI.Configuration.TrackedPropertyInfo;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TrackedPropertyInfo"/>.</summary>
public sealed class TrackedPropertyInfoPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TrackedPropertyInfo(null, null, true, null),
                SettingCheck.With<TrackedPropertyInfo, bool>(
                    nameof(TrackedPropertyInfo.IsDefaultSpecified),
                    Gen.Bool,
                    static (owner, value) => owner with { IsDefaultSpecified = value },
                    static owner => owner.IsDefaultSpecified),
                SettingCheck.With<TrackedPropertyInfo, object?>(
                    nameof(TrackedPropertyInfo.DefaultValue),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner with { DefaultValue = value },
                    static owner => owner.DefaultValue)) > 0)).IsTrue();
}
