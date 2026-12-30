// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="BrushToColorConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class BrushToColorConverterPropertyTests
{
    /// <summary>Checks a brush gives its color and a color gives a brush of it, and nothing gives transparent or nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AndBackKeepTheColor()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.UInt.Select(Color.FromUInt32).Sample(
            color =>
            {
                var back = (SolidColorBrush)BrushToColorConverter.Instance.ConvertBack(color, typeof(IBrush), null, culture)!;
                return back.Color == color && color.Equals(BrushToColorConverter.Instance.Convert(back, typeof(Color), null, culture));
            },
            threads: 1);

        await Assert.That(BrushToColorConverter.Instance.Convert(null, typeof(Color), null, culture)).IsEqualTo(Colors.Red);
        await Assert.That(BrushToColorConverter.Instance.ConvertBack(null, typeof(IBrush), null, culture)).IsNull();
    }
}
