// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the converter that takes the smaller of a value and its parameter.</summary>
public sealed class MinConverterTests
{
    /// <summary>The value to limit.</summary>
    private const double Input = 4D;

    /// <summary>A limit given as a number.</summary>
    private const double Limit = 2D;

    /// <summary>A limit given as text.</summary>
    private const double ParsedLimit = 3D;

    /// <summary>Checks a number or text limit is used, and a value that is not a number is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_TakesTheSmaller()
    {
        var converter = new MinConverter();

        await Assert.That(converter.Convert(Input, typeof(double), Limit, CultureInfo.InvariantCulture)).IsEqualTo(Limit);
        await Assert.That(converter.Convert(Input, typeof(double), "3", CultureInfo.InvariantCulture)).IsEqualTo(ParsedLimit);
        await Assert.That(converter.Convert("fallback", typeof(string), null, CultureInfo.InvariantCulture)).IsEqualTo("fallback");
    }
}
