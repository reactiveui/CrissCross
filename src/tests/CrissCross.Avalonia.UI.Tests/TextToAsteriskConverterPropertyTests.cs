// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif
using static CrissCross.Avalonia.UI.Tests.ConverterContractPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextToAsteriskConverter</c>.</summary>
public sealed class TextToAsteriskConverterPropertyTests
{
    /// <summary>Checks a mask shows one asterisk for each character.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mask_IsOneAsteriskForEachCharacter()
    {
        Gen.String.Sample(static text =>
        {
            var converter = new TextToAsteriskConverter();
            return Every.One(
                Equals(Forward(converter, text), new string('*', text.Length)),
                Equals(converter.ConvertBack(text, typeof(string), null, CultureInfo.InvariantCulture), BindingOperations.DoNothing));
        });

        await Assert.That(TextToAsteriskConverter.Instance.Convert("ab", typeof(string), null, CultureInfo.InvariantCulture)).IsEqualTo("**");
    }
}
