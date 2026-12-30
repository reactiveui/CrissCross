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
using HyperlinkButton = CrissCross.Reactive.WinUI.UI.Controls.HyperlinkButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using HyperlinkButton = CrissCross.WinUI.UI.Controls.HyperlinkButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="HyperlinkButton"/>.</summary>
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new HyperlinkButton(),
                SettingCheck.Of<HyperlinkButton, string>(
                    nameof(HyperlinkButton.NavigateUri),
                    Gen.String,
                    static (owner, value) => owner.NavigateUri = value,
                    static owner => owner.NavigateUri),
                SettingCheck.Of<HyperlinkButton, string>(
                    nameof(HyperlinkButton.NavigateUri),
                    Gen.String,
                    static (owner, value) => owner.SetValue(HyperlinkButton.NavigateUriProperty, value),
                    static owner => owner.NavigateUri)) > 0)).IsTrue();
}
