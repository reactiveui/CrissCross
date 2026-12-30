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
using CrissCross.Reactive.WinUI.UI.Converters;
using ColorComponentToTextConverter = CrissCross.Reactive.WinUI.UI.Converters.ColorComponentToTextConverter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;
using ColorComponentToTextConverter = CrissCross.WinUI.UI.Converters.ColorComponentToTextConverter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ColorComponentToTextConverter"/>.</summary>
public sealed partial class ColorComponentToTextConverterPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ColorComponentToTextConverter(),
                SettingCheck.Of<ColorComponentToTextConverter, double>(
                    nameof(ColorComponentToTextConverter.Maximum),
                    ValidValues.Number,
                    static (owner, value) => owner.Maximum = value,
                    static owner => owner.Maximum),
                SettingCheck.Of<ColorComponentToTextConverter, string>(
                    nameof(ColorComponentToTextConverter.Format),
                    Gen.String,
                    static (owner, value) => owner.Format = value,
                    static owner => owner.Format)) > 0)).IsTrue();
}
