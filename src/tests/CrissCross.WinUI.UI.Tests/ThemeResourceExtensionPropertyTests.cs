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
using CrissCross.Reactive.WinUI.UI.Markup;
using ThemeResource = CrissCross.Reactive.WinUI.UI.Markup.ThemeResource;
using ThemeResourceExtension = CrissCross.Reactive.WinUI.UI.Markup.ThemeResourceExtension;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;
using ThemeResource = CrissCross.WinUI.UI.Markup.ThemeResource;
using ThemeResourceExtension = CrissCross.WinUI.UI.Markup.ThemeResourceExtension;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ThemeResourceExtension"/>.</summary>
public sealed partial class ThemeResourceExtensionPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ThemeResourceExtension(),
                SettingCheck.Of<ThemeResourceExtension, ThemeResource>(
                    nameof(ThemeResourceExtension.ResourceKey),
                    Gen.Enum<ThemeResource>(),
                    static (owner, value) => owner.ResourceKey = value,
                    static owner => owner.ResourceKey)) > 0)).IsTrue();
}
