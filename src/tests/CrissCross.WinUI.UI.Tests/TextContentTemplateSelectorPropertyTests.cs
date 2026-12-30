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
using TextContentTemplateSelector = CrissCross.Reactive.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using TextContentTemplateSelector = CrissCross.WinUI.UI.Controls.TextContentTemplateSelector;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="TextContentTemplateSelector"/>.</summary>
public sealed partial class TextContentTemplateSelectorPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new TextContentTemplateSelector(),
                SettingCheck.Of<TextContentTemplateSelector, DataTemplate?>(
                    nameof(TextContentTemplateSelector.TextTemplate),
                    Gen.Const(static () => new DataTemplate()).Null(),
                    static (owner, value) => owner.TextTemplate = value,
                    static owner => owner.TextTemplate)) > 0)).IsTrue();
}
