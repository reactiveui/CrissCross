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
using RangeConstrainedDoubleToDoubleConverter = CrissCross.Reactive.WinUI.UI.Converters.RangeConstrainedDoubleToDoubleConverter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;
using RangeConstrainedDoubleToDoubleConverter = CrissCross.WinUI.UI.Converters.RangeConstrainedDoubleToDoubleConverter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="RangeConstrainedDoubleToDoubleConverter"/>.</summary>
public sealed partial class RangeConstrainedDoubleToDoubleConverterPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new RangeConstrainedDoubleToDoubleConverter(),
                SettingCheck.Of<RangeConstrainedDoubleToDoubleConverter, double>(
                    nameof(RangeConstrainedDoubleToDoubleConverter.Min),
                    ValidValues.Number,
                    static (owner, value) => owner.Min = value,
                    static owner => owner.Min),
                SettingCheck.Of<RangeConstrainedDoubleToDoubleConverter, double>(
                    nameof(RangeConstrainedDoubleToDoubleConverter.Max),
                    ValidValues.Number,
                    static (owner, value) => owner.Max = value,
                    static owner => owner.Max)) > 0)).IsTrue();
}
