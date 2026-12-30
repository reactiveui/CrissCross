// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the converter that compares an enum value with its parameter.</summary>
public sealed class EnumToBoolConverterTests
{
    /// <summary>Checks the matching value gives true, and nothing gives false.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ComparesWithTheParameter()
    {
        var converter = new EnumToBoolConverter();

        await Assert.That(converter.Convert(ApplicationTheme.Dark, typeof(bool), ApplicationTheme.Dark, CultureInfo.InvariantCulture) is true).IsTrue();
        await Assert.That(converter.Convert(null, typeof(bool), ApplicationTheme.Dark, CultureInfo.InvariantCulture) is false).IsTrue();
    }
}
