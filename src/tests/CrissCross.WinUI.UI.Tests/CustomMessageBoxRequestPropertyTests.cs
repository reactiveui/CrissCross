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
using CrissCross.Reactive.WinUI.UI;
using CustomMessageBoxRequest = CrissCross.Reactive.WinUI.UI.CustomMessageBoxRequest;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CustomMessageBoxRequest = CrissCross.WinUI.UI.CustomMessageBoxRequest;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CustomMessageBoxRequest"/>.</summary>
public sealed class CustomMessageBoxRequestPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CustomMessageBoxRequest(),
                SettingCheck.Of<CustomMessageBoxRequest, string>(
                    nameof(CustomMessageBoxRequest.BBCode),
                    Gen.String,
                    static (owner, value) => owner.BBCode = value,
                    static owner => owner.BBCode),
                SettingCheck.Of<CustomMessageBoxRequest, string>(
                    nameof(CustomMessageBoxRequest.Title),
                    Gen.String,
                    static (owner, value) => owner.Title = value,
                    static owner => owner.Title),
                SettingCheck.Of<CustomMessageBoxRequest, IReadOnlyList<string>>(
                    nameof(CustomMessageBoxRequest.Buttons),
                    Gen.String.Array[0, 8].Select(static items => (IReadOnlyList<string>)items),
                    static (owner, value) => owner.Buttons = value,
                    static owner => owner.Buttons)) > 0)).IsTrue();
}
