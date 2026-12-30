// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the converter between a color and its hexadecimal text.</summary>
public sealed class ColorToHexConverterTests
{
    /// <summary>Checks a color and its text convert both ways, and bad text gives transparent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AndBack()
    {
        var converter = new ColorToHexConverter();

        await Assert.That(converter.Convert(Colors.CornflowerBlue, typeof(string), null, CultureInfo.InvariantCulture)).IsEqualTo(Colors.CornflowerBlue.ToString());
        await Assert.That(converter.ConvertBack("#FF6495ED", typeof(Color), null, CultureInfo.InvariantCulture)).IsEqualTo(Colors.CornflowerBlue);
        await Assert.That(converter.ConvertBack("invalid", typeof(Color), null, CultureInfo.InvariantCulture)).IsEqualTo(Colors.Transparent);
    }
}
