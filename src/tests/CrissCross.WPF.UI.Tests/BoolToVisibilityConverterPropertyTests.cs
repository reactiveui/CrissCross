// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Gauges.Converters;
#else
using CrissCross.WPF.UI.Controls.Gauges.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks true shows and false hides.</summary>
public sealed class BoolToVisibilityConverterPropertyTests
{
    /// <summary>Verifies only true is visible.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ShowsOnlyForTrue()
    {
        Gen.Bool.Sample(static value =>
        {
            var converter = new BoolToVisibilityConverter();
            return (Visibility)converter.Convert(value, typeof(Visibility), null!, CultureInfo.InvariantCulture) == (value ? Visibility.Visible : Visibility.Collapsed)
                && (bool)converter.ConvertBack(value, typeof(bool), null!, CultureInfo.InvariantCulture) == value;
        });

        await Task.CompletedTask;
    }
}
