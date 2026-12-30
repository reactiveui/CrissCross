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

/// <summary>Checks the converter that inverts a boolean.</summary>
public sealed class BoolToInvertedBoolConverterTests
{
    /// <summary>Checks true becomes false, and a value that is not a boolean gives false.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_InvertsABoolean()
    {
        var converter = new BoolToInvertedBoolConverter();

        await Assert.That(converter.Convert(true, typeof(bool), null, CultureInfo.InvariantCulture) is false).IsTrue();
        await Assert.That(converter.Convert("invalid", typeof(bool), null, CultureInfo.InvariantCulture) is false).IsTrue();
    }
}
