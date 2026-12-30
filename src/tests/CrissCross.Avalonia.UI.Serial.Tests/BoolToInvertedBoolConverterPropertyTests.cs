// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="BoolToInvertedBoolConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class BoolToInvertedBoolConverterPropertyTests
{
    /// <summary>Checks a boolean is inverted both ways, and anything else gives false.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_Inverts()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.Bool.Sample(
            value => (bool)BoolToInvertedBoolConverter.Instance.Convert(value, typeof(bool), null, culture)! != value
                && (bool)BoolToInvertedBoolConverter.Instance.ConvertBack(value, typeof(bool), null, culture)! != value,
            threads: 1);

        await Assert.That((bool)BoolToInvertedBoolConverter.Instance.Convert("x", typeof(bool), null, culture)!).IsFalse();
    }
}
