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

/// <summary>Checks the converter that hides text.</summary>
public sealed class TextToAsteriskConverterTests
{
    /// <summary>The length of the hidden word.</summary>
    private const int Length = 6;

    /// <summary>Checks each character is hidden, and nothing gives empty text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_HidesEveryCharacter()
    {
        var converter = new TextToAsteriskConverter();

        await Assert.That((converter.Convert("secret", typeof(string), null, CultureInfo.InvariantCulture) as string)?.Length).IsEqualTo(Length);
        await Assert.That(converter.Convert(null, typeof(string), null, CultureInfo.InvariantCulture)).IsEqualTo(string.Empty);
    }
}
