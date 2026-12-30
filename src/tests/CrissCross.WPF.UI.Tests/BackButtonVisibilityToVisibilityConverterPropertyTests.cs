// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks which back button settings show the button.</summary>
public sealed class BackButtonVisibilityToVisibilityConverterPropertyTests
{
    /// <summary>Verifies only a setting other than collapsed shows the button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ShowsOnlyForASettingThatIsNotCollapsed()
    {
        Gen.OneOf(Gen.Enum<NavigationViewBackButtonVisible>().Select(static x => (object)x), Gen.String.Select(static x => (object)x)).Sample(static value =>
        {
            var converter = new BackButtonVisibilityToVisibilityConverter();
            var expected = value is NavigationViewBackButtonVisible setting && setting != NavigationViewBackButtonVisible.Collapsed
                ? Visibility.Visible
                : Visibility.Collapsed;
            return (Visibility)converter.Convert(value, typeof(Visibility), null!, CultureInfo.InvariantCulture) == expected
                && converter.ConvertBack(expected, typeof(object), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }
}
