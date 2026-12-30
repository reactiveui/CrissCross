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

/// <summary>Properties of <see cref="ColorToHexConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorToHexConverterPropertyTests
{
    /// <summary>Checks the text of a color reads back as it, and bad text gives transparent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AndBackKeepTheColor()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.UInt.Select(Color.FromUInt32).Sample(
            color => color.Equals(ColorToHexConverter.Instance.ConvertBack(
                ColorToHexConverter.Instance.Convert(color, typeof(string), null, culture),
                typeof(Color),
                null,
                culture)),
            threads: 1);

        await Assert.That(ColorToHexConverter.Instance.Convert(null, typeof(string), null, culture)).IsEqualTo("#00000000");
        await Assert.That(ColorToHexConverter.Instance.ConvertBack("not a color", typeof(Color), null, culture)).IsEqualTo(Colors.Transparent);
        await Assert.That(ColorToHexConverter.Instance.ConvertBack(null, typeof(Color), null, culture)).IsEqualTo(Colors.Transparent);
    }
}
