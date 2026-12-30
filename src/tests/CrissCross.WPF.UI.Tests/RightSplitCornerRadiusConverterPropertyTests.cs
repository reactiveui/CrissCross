// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Data;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the right half of a split control keeps only its outer sides.</summary>
public sealed class RightSplitCornerRadiusConverterPropertyTests
{
    /// <summary>Verifies the inner side is removed and the outer sides are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_KeepsOnlyTheOuterSides()
    {
        Gen.Select(Gen.Double[0, 100], Gen.Double[0, 100], Gen.Double[0, 100], Gen.Double[0, 100], Drawn.Of).Sample(static (a, b, c, d) =>
        {
            var converter = new RightSplitCornerRadiusConverter();
            var result = converter.Convert(new CornerRadius(a, b, c, d), typeof(CornerRadius), null!, CultureInfo.InvariantCulture);
            return (CornerRadius)result == new CornerRadius(0, b, c, 0)
                && converter.ConvertBack(result, typeof(CornerRadius), null!, CultureInfo.InvariantCulture) == Binding.DoNothing;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies other values are returned unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_WithAnotherValue_ReturnsIt()
    {
        Gen.String.Sample(static text => ReferenceEquals(new RightSplitCornerRadiusConverter().Convert(text, typeof(object), null!, CultureInfo.InvariantCulture), text));

        await Task.CompletedTask;
    }
}
