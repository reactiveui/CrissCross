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
using SimpleContentDialogCreateOptions = CrissCross.Reactive.WinUI.UI.SimpleContentDialogCreateOptions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using SimpleContentDialogCreateOptions = CrissCross.WinUI.UI.SimpleContentDialogCreateOptions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SimpleContentDialogCreateOptions"/>.</summary>
public sealed class SimpleContentDialogCreateOptionsPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SimpleContentDialogCreateOptions("text", "text", "text"),
                SettingCheck.With<SimpleContentDialogCreateOptions, string>(
                    nameof(SimpleContentDialogCreateOptions.Title),
                    Gen.String,
                    static (owner, value) => owner with { Title = value },
                    static owner => owner.Title),
                SettingCheck.With<SimpleContentDialogCreateOptions, object>(
                    nameof(SimpleContentDialogCreateOptions.Content),
                    Gen.String.Select(static text => (object)text),
                    static (owner, value) => owner with { Content = value },
                    static owner => owner.Content),
                SettingCheck.With<SimpleContentDialogCreateOptions, string>(
                    nameof(SimpleContentDialogCreateOptions.CloseButtonText),
                    Gen.String,
                    static (owner, value) => owner with { CloseButtonText = value },
                    static owner => owner.CloseButtonText),
                SettingCheck.With<SimpleContentDialogCreateOptions, string>(
                    nameof(SimpleContentDialogCreateOptions.PrimaryButtonText),
                    Gen.String,
                    static (owner, value) => owner with { PrimaryButtonText = value },
                    static owner => owner.PrimaryButtonText),
                SettingCheck.With<SimpleContentDialogCreateOptions, string>(
                    nameof(SimpleContentDialogCreateOptions.SecondaryButtonText),
                    Gen.String,
                    static (owner, value) => owner with { SecondaryButtonText = value },
                    static owner => owner.SecondaryButtonText)) > 0)).IsTrue();

    /// <summary>Checks two values are equal exactly when all their parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_ComparesEveryPart() =>
        await Assert.That(static () => Gen.Select(
            Gen.String,
            Gen.String.Select(static text => (object)text),
            Gen.String,
            static (title, content, closeButtonText) => new SimpleContentDialogCreateOptions(title, content, closeButtonText)).Equality()).ThrowsNothing();
}
