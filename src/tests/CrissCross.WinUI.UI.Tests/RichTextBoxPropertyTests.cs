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
using RichTextBox = CrissCross.Reactive.WinUI.UI.Controls.RichTextBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using RichTextBox = CrissCross.WinUI.UI.Controls.RichTextBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="RichTextBox"/>.</summary>
public sealed class RichTextBoxPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new RichTextBox(),
                SettingCheck.Of<RichTextBox, bool>(
                    nameof(RichTextBox.IsTextSelectionEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.IsTextSelectionEnabled = value,
                    static owner => owner.IsTextSelectionEnabled),
                SettingCheck.Of<RichTextBox, bool>(
                    nameof(RichTextBox.IsTextSelectionEnabled),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(RichTextBox.IsTextSelectionEnabledProperty, value),
                    static owner => owner.IsTextSelectionEnabled)) > 0)).IsTrue();
}
